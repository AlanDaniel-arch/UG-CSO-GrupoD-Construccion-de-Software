// Archivo:   Unitarias/ConexionBDTests.cs
// Propósito: Pruebas de la configuración de la conexión y de los reintentos contra un puerto cerrado (sin MySQL).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Data;
using SistemaGestionISP.Excepciones;

namespace SistemaGestionISP.Tests.Unitarias
{
    /// <summary>Pruebas de <see cref="ConexionBD"/> que no necesitan un servidor MySQL.</summary>
    public class ConexionBDTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_SinCadenaDeConexion_LanzaConexionBDExceptionConInstrucciones(string? cadena)
        {
            var ex = Assert.Throws<ConexionBDException>(() => new ConexionBD(cadena));

            Assert.Contains(ConexionBD.VariableEntorno, ex.Message);
        }

        [Fact]
        public void Constructor_CadenaMalFormada_LanzaConexionBDException()
        {
            Assert.Throws<ConexionBDException>(() => new ConexionBD("esto no es una cadena de conexión"));
        }

        [Fact]
        public void ObtenerConexion_SinTimeoutEnLaCadena_AplicaElTiempoLimitePorDefecto()
        {
            using var conexion = new ConexionBD("Server=127.0.0.1;Database=x;Uid=u;Pwd=p;").ObtenerConexion();

            Assert.Equal(ConexionBD.TiempoLimiteSegundos, conexion.ConnectionTimeout);
        }

        [Fact]
        public void ObtenerConexion_ConTimeoutEnLaCadena_RespetaElValorIndicado()
        {
            using var conexion = new ConexionBD("Server=127.0.0.1;Database=x;Uid=u;Pwd=p;Connection Timeout=7;").ObtenerConexion();

            Assert.Equal(7, conexion.ConnectionTimeout);
        }

        [Fact]
        public void AbrirConexion_ServidorInalcanzable_ReintentaYLanzaConexionBDException()
        {
            // Puerto 1 de localhost: nadie escucha, la conexión se rechaza de inmediato.
            var intentos = new List<int>();
            var politica = new PoliticaReintentos(3, 0, ConexionBD.EsErrorDeConexion, _ => { }, (i, _) => intentos.Add(i));
            var conexion = new ConexionBD("Server=127.0.0.1;Port=1;Database=x;Uid=u;Pwd=p;Connection Timeout=2;", politica: politica);

            var ex = Assert.Throws<ConexionBDException>(() => conexion.AbrirConexion());

            Assert.Equal(3, ex.Intentos);
            Assert.Equal(new[] { 1, 2, 3 }, intentos);
            Assert.NotNull(ex.InnerException);
        }
    }
}
