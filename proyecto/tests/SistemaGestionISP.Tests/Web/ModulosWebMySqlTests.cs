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
    public class ModulosWebMySqlTests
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

        [HechoIntegracion]
        public async Task M3_Web_EmitirPagarYExportarPdf()
        {
            using var fabrica = new FabricaWebMySql(bd);
            using var sesion = await Ingresar(fabrica, "cajero");
            string hoy = DateTime.Today.ToString("yyyy-MM-dd");

            var emision = await sesion.Enviar("/Facturas/Emitir", "/Facturas/Emitir", new Dictionary<string, string>
            {
                ["IdContrato"] = "3", ["Valor"] = "58.75", ["FechaEmision"] = hoy, ["FechaVencimiento"] = DateTime.Today.AddDays(10).ToString("yyyy-MM-dd")
            });
            Assert.Equal(HttpStatusCode.Redirect, emision.StatusCode);
            int idFactura = Convert.ToInt32(bd.Escalar("SELECT MAX(id_factura) FROM facturas WHERE id_contrato = 3 AND valor_total = 58.75"));
            Assert.Equal("Pendiente", bd.Escalar("SELECT estado_factura FROM facturas WHERE id_factura = @f", ("@f", idFactura)));

            var pago = await sesion.Enviar($"/Facturas/Pagar/{idFactura}", $"/Facturas/Pagar/{idFactura}",
                new Dictionary<string, string> { ["FechaPago"] = hoy, ["Metodo"] = "Deposito" });
            Assert.Equal(HttpStatusCode.Redirect, pago.StatusCode);
            Assert.Equal("Pagada", bd.Escalar("SELECT estado_factura FROM facturas WHERE id_factura = @f", ("@f", idFactura)));
            Assert.Equal("Depósito", bd.Escalar("SELECT metodo_pago FROM pagos WHERE id_factura = @f", ("@f", idFactura)));

            var pdf = await sesion.Get("/Facturas/ExportarPdf");
            Assert.Equal("application/pdf", pdf.Content.Headers.ContentType!.MediaType);
            Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString((await pdf.Content.ReadAsByteArrayAsync())[..4]));
        }

        [HechoIntegracion]
        public async Task M4_Web_SuspenderServicioYAtenderUnaSolicitud()
        {
            using var fabrica = new FabricaWebMySql(bd);
            using var sesion = await Ingresar(fabrica, "tecnico");
            int idServicio = Convert.ToInt32(bd.Escalar("SELECT MIN(id_servicio) FROM servicios"));
            int idContrato = Convert.ToInt32(bd.Escalar("SELECT id_contrato FROM servicios WHERE id_servicio = @s", ("@s", idServicio)));

            await sesion.Enviar("/Servicios", $"/Servicios/CambiarEstado/{idServicio}", new Dictionary<string, string> { ["estado"] = "Pendiente" });
            Assert.Equal("Pendiente", bd.Escalar("SELECT estado_servicio FROM servicios WHERE id_servicio = @s", ("@s", idServicio)));
            Assert.Equal("Suspendido", bd.Escalar("SELECT estado_contrato FROM contratos WHERE id_contrato = @c", ("@c", idContrato))); // RN-07
            await sesion.Enviar("/Servicios", $"/Servicios/CambiarEstado/{idServicio}", new Dictionary<string, string> { ["estado"] = "Activo" });

            string descripcion = $"Solicitud web {DatosUnicos.Siguiente()}";
            var alta = await sesion.Enviar("/Soporte/Crear", "/Soporte/Crear", new Dictionary<string, string> { ["IdCliente"] = "1", ["Descripcion"] = descripcion });
            Assert.Equal(HttpStatusCode.Redirect, alta.StatusCode);
            int idSoporte = Convert.ToInt32(bd.Escalar("SELECT id_soporte FROM soporte_tecnico WHERE descripcion_inconveniente = @d", ("@d", descripcion)));
            await sesion.Enviar("/Soporte", $"/Soporte/Avanzar/{idSoporte}", new Dictionary<string, string>());
            Assert.Equal("En proceso", bd.Escalar("SELECT estado_solicitud FROM soporte_tecnico WHERE id_soporte = @s", ("@s", idSoporte)));
        }

        [HechoIntegracion]
        public async Task Rf23Rf24_Web_PanelYContactoConDatosReales()
        {
            using var fabrica = new FabricaWebMySql(bd);
            using var sesion = await Ingresar(fabrica, "gerente");

            string panel = await sesion.Html("/");
            string contacto = await sesion.Html("/Contacto");

            int clientes = Convert.ToInt32(bd.Escalar("SELECT COUNT(*) FROM clientes"));
            Assert.Contains($" de {clientes}<", panel);
            Assert.Contains("src=\"data:image/png;base64,", contacto);
            Assert.Matches(@"https://wa\.me/\d{8,15}\?text=", contacto);
        }
    }
}
