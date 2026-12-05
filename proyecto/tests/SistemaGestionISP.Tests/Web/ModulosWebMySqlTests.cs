// Archivo:   Web/ModulosWebMySqlTests.cs
// Propósito: Un flujo completo por módulo en la web contra MySQL (vista → controlador → servicio → base de prueba).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Net;
using SistemaGestionISP.Tests.Integracion;

namespace SistemaGestionISP.Tests.Web
{
    /// <summary>
    /// Flujos de punta a punta con las cuentas y los hashes del script (usuario/usuario123). Cada flujo crea sus
    /// propios datos y comprueba el resultado directamente en las tablas.
    /// </summary>
    [Collection(ColeccionBaseDatos.Nombre)]
    [Trait("Categoria", "Integracion")]
    public partial class ModulosWebMySqlTests
    {
        private readonly BaseDatosPruebaFixture bd;

        /// <summary>Recibe la base de prueba compartida.</summary>
        public ModulosWebMySqlTests(BaseDatosPruebaFixture bd) => this.bd = bd;

        private static async Task<SesionWeb> Ingresar(FabricaWebMySql fabrica, string usuario)
        {
            var sesion = new SesionWeb(fabrica);
            Assert.Equal(HttpStatusCode.Redirect, (await sesion.IniciarSesion(usuario, usuario + "123")).StatusCode);
            return sesion;
        }

        [HechoIntegracion]
        public async Task M1_Web_RegistrarClienteYSuspenderSuContrato()
        {
            using var fabrica = new FabricaWebMySql(bd);
            using var sesion = await Ingresar(fabrica, "secretario");
            string cedula = DatosUnicos.Cedula();

            var alta = await sesion.Enviar("/Clientes/Crear", "/Clientes/Crear", new Dictionary<string, string>
            {
                ["Identificacion"] = cedula, ["NombresApellidos"] = "Cliente Web MySQL", ["Direccion"] = "Av. Integración 9",
                ["Telefono"] = "0990000000", ["Correo"] = "web.mysql@ejemplo.ec", ["IdPlan"] = "2"
            });
            Assert.Equal(HttpStatusCode.Redirect, alta.StatusCode);

            int idCliente = Convert.ToInt32(bd.Escalar("SELECT id_cliente FROM clientes WHERE identificacion = @i", ("@i", cedula)));
            int idContrato = Convert.ToInt32(bd.Escalar("SELECT id_contrato FROM contratos WHERE id_cliente = @c", ("@c", idCliente)));
            Assert.Equal("Activo", bd.Escalar("SELECT estado_servicio FROM servicios WHERE id_contrato = @c", ("@c", idContrato)));
            Assert.Contains("Cliente Web MySQL", await sesion.Html("/Clientes?q=" + cedula));

            var suspension = await sesion.Enviar($"/Clientes/EditarContrato/{idContrato}", $"/Clientes/EditarContrato/{idContrato}",
                new Dictionary<string, string> { ["IdPlan"] = "2", ["Estado"] = "Suspendido" });
            Assert.Equal(HttpStatusCode.Redirect, suspension.StatusCode);
            Assert.Equal("Suspendido", bd.Escalar("SELECT estado_contrato FROM contratos WHERE id_contrato = @c", ("@c", idContrato)));
            Assert.Equal("Suspendido", bd.Escalar("SELECT estado_servicio FROM servicios WHERE id_contrato = @c", ("@c", idContrato)));
        }

        [HechoIntegracion]
        public async Task M2_Web_RegistrarPlanYEquipo()
        {
            using var fabrica = new FabricaWebMySql(bd);
            using var sesion = await Ingresar(fabrica, "tecnico");
            int n = DatosUnicos.Siguiente();
            string codigo = $"PLN-{800 + n % 99}";
            string serie = $"SN-WEB-{n}";

            var plan = await sesion.Enviar("/Planes/Crear", "/Planes/Crear", new Dictionary<string, string>
            {
                ["CodigoPlan"] = codigo, ["NombrePlan"] = "Plan Web MySQL", ["Velocidad"] = "700 Mbps", ["PrecioMensual"] = "61.25"
            });
            Assert.Equal(HttpStatusCode.Redirect, plan.StatusCode);
            Assert.Equal(61.25m, Convert.ToDecimal(bd.Escalar("SELECT precio_mensual FROM planes WHERE codigo_plan = @c", ("@c", codigo))));

            var equipo = await sesion.Enviar("/Equipos/Crear", "/Equipos/Crear", new Dictionary<string, string>
            {
                ["TipoEquipo"] = "Router", ["MarcaModelo"] = "TP-Link Archer", ["NumeroSerie"] = serie, ["IdContrato"] = "1", ["Estado"] = "Asignado"
            });
            Assert.Equal(HttpStatusCode.Redirect, equipo.StatusCode);
            Assert.Equal("Asignado", bd.Escalar("SELECT estado_equipo FROM equipos WHERE numero_serie = @s", ("@s", serie)));
        }
    }
}
