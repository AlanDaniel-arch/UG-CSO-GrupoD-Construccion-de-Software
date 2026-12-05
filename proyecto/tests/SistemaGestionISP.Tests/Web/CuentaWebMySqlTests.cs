// Archivo:   Web/CuentaWebMySqlTests.cs
// Propósito: Acceso web de punta a punta contra MySQL: ingreso con los hashes del script, bloqueo y desbloqueo.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Net;
using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Tests.Integracion;
using SistemaGestionISP.Web.Controllers;

namespace SistemaGestionISP.Tests.Web
{
    /// <summary>Inicio de sesión web contra la base de prueba (usuarios y hashes PBKDF2 del script).</summary>
    [Collection(ColeccionBaseDatos.Nombre)]
    [Trait("Categoria", "Integracion")]
    public class CuentaWebMySqlTests
    {
        private readonly BaseDatosPruebaFixture bd;

        /// <summary>Recibe la base de prueba compartida.</summary>
        public CuentaWebMySqlTests(BaseDatosPruebaFixture bd) => this.bd = bd;

        [HechoIntegracion]
        public async Task Web_IngresoBloqueoYDesbloqueo_QuedanEnLaBase()
        {
            using var fabrica = new FabricaWebMySql(bd);
            using var tecnico = new SesionWeb(fabrica);

            for (int i = 0; i < 3; i++) await tecnico.IniciarSesion("tecnico", "clave-equivocada");
            var bloqueado = await tecnico.IniciarSesion("tecnico", "tecnico123");

            Assert.Contains(CuentaController.MensajeBloqueo, await bloqueado.Content.ReadAsStringAsync());
            Assert.True(Convert.ToBoolean(bd.Escalar("SELECT bloqueada FROM usuarios WHERE usuario = 'tecnico'")));
            Assert.True(fabrica.Registro.Contiene<ContrasenaIncorrectaException>());
            Assert.True(fabrica.Registro.Contiene<CuentaBloqueadaException>());

            using var admin = new SesionWeb(fabrica);
            Assert.Equal(HttpStatusCode.Redirect, (await admin.IniciarSesion("admin", "admin123")).StatusCode);
            await admin.Enviar("/Cuenta/Desbloquear", "/Cuenta/Desbloquear", new Dictionary<string, string> { ["Usuario"] = "tecnico" });

            Assert.False(Convert.ToBoolean(bd.Escalar("SELECT bloqueada FROM usuarios WHERE usuario = 'tecnico'")));
            Assert.Equal(0, Convert.ToInt32(bd.Escalar("SELECT intentos_fallidos FROM usuarios WHERE usuario = 'tecnico'")));
            Assert.Equal(HttpStatusCode.Redirect, (await tecnico.IniciarSesion("tecnico", "tecnico123")).StatusCode);
        }
    }
}
