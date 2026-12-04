// Archivo:   Unitarias/VerificadorClavePbkdf2Tests.cs
// Propósito: Pruebas del hash de contraseñas (RNF-03) y de los hashes de los datos iniciales del script SQL.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Text.RegularExpressions;
using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Servicios;

namespace SistemaGestionISP.Tests.Unitarias
{
    /// <summary>Pruebas de <see cref="VerificadorClavePbkdf2"/>.</summary>
    public class VerificadorClavePbkdf2Tests
    {
        private readonly VerificadorClavePbkdf2 hasher = new(iteraciones: 1_000);

        [Fact]
        public void GenerarHash_LuegoVerificar_AceptaSoloLaClaveCorrecta()
        {
            string hash = hasher.GenerarHash("clave-secreta");

            Assert.True(hasher.Verificar("clave-secreta", hash));
            Assert.False(hasher.Verificar("Clave-secreta", hash));
            Assert.False(hasher.Verificar("", hash));
        }

        [Fact]
        public void GenerarHash_UsaSalAleatoria_YNoContieneLaClave()
        {
            string a = hasher.GenerarHash("admin123");
            string b = hasher.GenerarHash("admin123");

            Assert.NotEqual(a, b);                       // misma clave, distinta sal
            Assert.DoesNotContain("admin123", a);
            Assert.StartsWith("pbkdf2-sha256$1000$", a);
        }

        [Theory]
        [InlineData("")]
        [InlineData("e10adc3949ba59abbe56e057f20f883e")] // SHA2/MD5 heredado: formato no válido
        [InlineData("pbkdf2-sha256$0$abc$def")]
        [InlineData("pbkdf2-sha256$1000$no-es-base64$@@@")]
        public void Verificar_HashConFormatoInvalido_LanzaIspException(string hashAlmacenado)
        {
            Assert.Throws<IspException>(() => hasher.Verificar("x", hashAlmacenado));
        }

        [Fact]
        public void DatosIniciales_DelScriptSql_VerificanLasClavesDeDemostracion()
        {
            // Lee base_datos_isp.sql y comprueba que cada hash corresponde a <usuario>123 (V2 Tabla 27).
            string script = File.ReadAllText(RutasRepositorio.ScriptBaseDatos());
            var filas = Regex.Matches(script, @"\('(\w+)',\s+'[^']*',\s+'[^']*',\s+'(pbkdf2-sha256\$[^']+)'");
            var real = new VerificadorClavePbkdf2();

            Assert.Equal(5, filas.Count);
            foreach (Match fila in filas)
            {
                string usuario = fila.Groups[1].Value;
                Assert.True(real.Verificar(usuario + "123", fila.Groups[2].Value), $"El hash de '{usuario}' no corresponde a su clave de demostración.");
            }
            Assert.DoesNotContain("SHA2(", script);
        }
    }
}
