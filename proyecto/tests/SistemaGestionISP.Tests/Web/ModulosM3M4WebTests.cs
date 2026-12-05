// Archivo:   Web/ModulosM3M4WebTests.cs
// Propósito: Pruebas web de M3 (facturación, pagos, PDF), M4 (servicio y soporte), contacto con QR y panel general.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Net;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Tests.Web
{
    /// <summary>Módulos 3 y 4, RF-23 y RF-24 en la aplicación web real con repositorios en memoria.</summary>
    public class ModulosM3M4WebTests : IDisposable
    {
        private readonly FabricaWeb fabrica = new();
        private readonly SesionWeb sesion;

        /// <summary>Crea la aplicación y un navegador de prueba.</summary>
        public ModulosM3M4WebTests() => sesion = new SesionWeb(fabrica);

        /// <inheritdoc />
        public void Dispose()
        {
            sesion.Dispose();
            fabrica.Dispose();
        }

        private static string Hoy => DateTime.Today.ToString("yyyy-MM-dd");

        private Task<HttpResponseMessage> Emitir(string valor, string vencimiento) =>
            sesion.Enviar("/Facturas/Emitir", "/Facturas/Emitir", new Dictionary<string, string>
            {
                ["IdContrato"] = "1", ["Valor"] = valor, ["FechaEmision"] = Hoy, ["FechaVencimiento"] = vencimiento
            });

        [Fact]
        public async Task M3_Cajero_EmitePagaYConsultaElHistorial()
        {
            await sesion.Ingresar("cajero");

            var emision = await Emitir("35.50", DateTime.Today.AddDays(15).ToString("yyyy-MM-dd"));        // RF-13
            Assert.Equal(HttpStatusCode.Redirect, emision.StatusCode);
            var factura = fabrica.Facturas.Facturas.Single();
            Assert.Equal(35.50m, factura.ValorTotal);
            Assert.Equal(EstadoFactura.Pendiente, factura.Estado);
            Assert.Contains("FAC-2026-001", await sesion.Html("/Facturas?estado=Pendiente"));             // RF-14

            var pago = await sesion.Enviar("/Facturas/Pagar/1", "/Facturas/Pagar/1",
                new Dictionary<string, string> { ["FechaPago"] = Hoy, ["Metodo"] = nameof(MetodoPago.Transferencia) }); // RF-15
            Assert.Equal(HttpStatusCode.Redirect, pago.StatusCode);
            Assert.Equal(EstadoFactura.Pagada, factura.Estado);                                           // RF-16
            string historial = await sesion.Html("/Facturas/Pagos");                                      // RF-17
            Assert.Contains("PAG-2026-001", historial);
            Assert.Contains("Transferencia", historial);
            Assert.DoesNotContain("FAC-2026-001", await sesion.Html("/Facturas?estado=Pendiente"));
        }

        [Fact]
        public async Task M3_FacturaPagada_NoAdmiteOtroPago_Rn05()
        {
            fabrica.Facturas.Facturas.Add(new Factura { IdFactura = 1, CodigoFactura = "FAC-2026-001", IdContrato = 1, ValorTotal = 20m, Estado = EstadoFactura.Pagada, FechaVencimiento = DateTime.Today });
            await sesion.Ingresar("admin");

            var formulario = await sesion.Get("/Facturas/Pagar/1");
            Assert.Equal(HttpStatusCode.Redirect, formulario.StatusCode);
            Assert.Contains("ya está pagada", await sesion.Html("/Facturas"));          // aviso en lugar del formulario

            var envio = await sesion.Enviar("/Facturas", "/Facturas/Pagar/1",            // envío forzado: lo rechaza el servicio
                new Dictionary<string, string> { ["FechaPago"] = Hoy, ["Metodo"] = nameof(MetodoPago.Efectivo) });
            Assert.Contains("RN-05", await envio.Content.ReadAsStringAsync());
            Assert.Empty(fabrica.Facturas.Pagos);
        }

        [Fact]
        public async Task M3_ValidacionesDelServicio_VuelvenAlFormulario()
        {
            await sesion.Ingresar("cajero");

            var vencimientoAnterior = await Emitir("10", DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd"));
            Assert.Contains("[Vencimiento] No puede ser anterior", await vencimientoAnterior.Content.ReadAsStringAsync());

            fabrica.Facturas.Facturas.Add(new Factura { IdFactura = 1, CodigoFactura = "FAC-2026-001", IdContrato = 1, ValorTotal = 20m, FechaVencimiento = DateTime.Today.AddDays(5) });
            var pagoFuturo = await sesion.Enviar("/Facturas/Pagar/1", "/Facturas/Pagar/1", new Dictionary<string, string>
            {
                ["FechaPago"] = DateTime.Today.AddDays(3).ToString("yyyy-MM-dd"), ["Metodo"] = nameof(MetodoPago.Deposito)
            });
            Assert.Contains("[Fecha de pago] No puede ser una fecha futura.", await pagoFuturo.Content.ReadAsStringAsync());
            Assert.Empty(fabrica.Facturas.Pagos);
        }

        [Fact]
        public async Task M3_ExportarPdf_DevuelveUnPdfConLasFacturas()
        {
            fabrica.Facturas.Facturas.Add(new Factura { IdFactura = 1, CodigoFactura = "FAC-2026-001", NombreCliente = "Cliente PDF", IdContrato = 1, ValorTotal = 25m, FechaVencimiento = DateTime.Today.AddDays(5) });
            await sesion.Ingresar("gerente");                                                            // el Gerente consulta

            var respuesta = await sesion.Get("/Facturas/ExportarPdf");                                    // RF-18
            byte[] pdf = await respuesta.Content.ReadAsByteArrayAsync();

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Equal("application/pdf", respuesta.Content.Headers.ContentType!.MediaType);
            Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(pdf, 0, 4));
            Assert.True(pdf.Length > 1000);
            Assert.StartsWith("facturacion_", respuesta.Content.Headers.ContentDisposition!.FileName!.Trim('"'));
        }

        [Fact]
        public async Task M3_Gerente_NoEmite_YElTecnicoNoEntra()
        {
            await sesion.Ingresar("gerente");
            var emitir = await sesion.Get("/Facturas/Emitir");
            Assert.StartsWith("/Cuenta/AccesoDenegado", emitir.Headers.Location!.PathAndQuery);
            Assert.DoesNotContain("btn-emitir", await sesion.Html("/Facturas"));

            using var tecnico = new SesionWeb(fabrica);
            await tecnico.Ingresar("tecnico");
            var lista = await tecnico.Get("/Facturas");
            Assert.StartsWith("/Cuenta/AccesoDenegado", lista.Headers.Location!.PathAndQuery);
        }

        [Fact]
        public async Task M4_Tecnico_CambiaElServicio_RegistraYAvanzaUnaSolicitud()
        {
            fabrica.Clientes.RegistrarConContrato(new Cliente { Identificacion = "0912345675", NombresApellidos = "Cliente Soporte" }, 1);
            await sesion.Ingresar("tecnico");

            await sesion.Enviar("/Servicios", "/Servicios/CambiarEstado/1",
                new Dictionary<string, string> { ["estado"] = nameof(EstadoServicio.Suspendido) });          // RF-20
            Assert.Equal(EstadoServicio.Suspendido, fabrica.Catalogo.Servicios.Single().EstadoServicio);
            Assert.Contains("RN-07", await sesion.Html("/Servicios"));                                     // RF-19

            var alta = await sesion.Enviar("/Soporte/Crear", "/Soporte/Crear",
                new Dictionary<string, string> { ["IdCliente"] = "1", ["Descripcion"] = "Sin conexión desde ayer" }); // RF-21
            Assert.Equal(HttpStatusCode.Redirect, alta.StatusCode);
            var solicitud = fabrica.Soporte.Solicitudes.Single();
            Assert.Equal(EstadoTicket.Abierto, solicitud.Estado);

            for (int i = 0; i < 3; i++)
                await sesion.Enviar("/Soporte", "/Soporte/Avanzar/1", new Dictionary<string, string>());       // RF-22
            Assert.Equal(EstadoTicket.Resuelto, solicitud.Estado);
            Assert.Contains("RN-06", await sesion.Html("/Soporte"));                                       // el tercer avance se rechaza
        }

        [Fact]
        public async Task M4_SolicitudSinDescripcion_SeValida()
        {
            await sesion.Ingresar("secretario");

            var respuesta = await sesion.Enviar("/Soporte/Crear", "/Soporte/Crear",
                new Dictionary<string, string> { ["IdCliente"] = "0", ["Descripcion"] = "" });

            string html = await respuesta.Content.ReadAsStringAsync();
            Assert.Contains("Seleccione un cliente.", html);
            Assert.Contains("Describa el problema.", html);
            Assert.Empty(fabrica.Soporte.Solicitudes);
        }

        [Fact]
        public async Task M4_Cajero_NoVeSoporte_YElGerenteNoCambiaElServicio()
        {
            await sesion.Ingresar("cajero");
            Assert.StartsWith("/Cuenta/AccesoDenegado", (await sesion.Get("/Soporte")).Headers.Location!.PathAndQuery);

            using var gerente = new SesionWeb(fabrica);
            await gerente.Ingresar("gerente");
            var cambio = await gerente.Enviar("/Servicios", "/Servicios/CambiarEstado/1",
                new Dictionary<string, string> { ["estado"] = nameof(EstadoServicio.Suspendido) });
            Assert.StartsWith("/Cuenta/AccesoDenegado", cambio.Headers.Location!.PathAndQuery);
            Assert.Equal(EstadoServicio.Activo, fabrica.Catalogo.Servicios.Single().EstadoServicio);
        }

        [Theory]
        [InlineData("cajero")]
        [InlineData("tecnico")]
        public async Task Rf23_Contacto_MuestraElQrParaTodosLosRoles(string usuario)
        {
            await sesion.Ingresar(usuario);

            string html = await sesion.Html("/Contacto");

            Assert.Contains("src=\"data:image/png;base64,", html);
            Assert.Contains("https://wa.me/593990000000?text=", html);
            Assert.Contains("soporte@ispmanager.ec", html);
        }

        [Fact]
        public async Task Rf24_Panel_MuestraLosIndicadores()
        {
            fabrica.Panel.Indicadores = new IndicadoresNegocio
            {
                ClientesRegistrados = 10, ClientesActivos = 7, Recaudacion = 1234.5m, ValoresPorCobrar = 99m, SoporteAbierto = 4
            };
            await sesion.Ingresar("gerente");

            string html = await sesion.Html("/");

            Assert.Contains("7 de 10", html);
            Assert.Contains("$ 1,234.50", html);
            Assert.Contains("$ 99.00", html);
            Assert.Equal(DateTime.Today, fabrica.Facturas.UltimoMarcado);                                  // RN-04 antes de calcular
        }
    }
}
