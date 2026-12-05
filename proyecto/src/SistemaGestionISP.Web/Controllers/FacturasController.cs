// Archivo:   Controllers/FacturasController.cs
// Propósito: Módulo 3 · Facturación y Pagos: consultar, emitir, pagar, historial y exportar a PDF (RF-13 a RF-18).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using Microsoft.AspNetCore.Mvc;
using SistemaGestionISP.Models;
using SistemaGestionISP.Servicios;
using SistemaGestionISP.Web.Infraestructura;
using SistemaGestionISP.Web.Models;
using SistemaGestionISP.Web.Reportes;

namespace SistemaGestionISP.Web.Controllers
{
    /// <summary>
    /// Controlador del Módulo 3. Consultan el Administrador, el Gerente y el Cajero; emiten y cobran el
    /// Administrador y el Cajero (V2 Tabla 10). Las reglas RN-04 (vencidas) y RN-05 (pago único por el total) las
    /// aplica <see cref="FacturaService"/>.
    /// </summary>
    [Permiso(Modulo.Facturacion)]
    public class FacturasController : ControladorBase
    {
        private readonly FacturaService facturas;
        private readonly ClienteService clientes;

        /// <summary>Recibe los servicios por constructor (inyección de dependencias).</summary>
        /// <param name="facturas">Servicio de facturación.</param>
        /// <param name="clientes">Servicio de clientes (contratos y clientes para los filtros).</param>
        public FacturasController(FacturaService facturas, ClienteService clientes)
        {
            this.facturas = facturas;
            this.clientes = clientes;
        }

        /// <summary>RF-14: facturas por estado y por cliente (antes se marcan las vencidas, RN-04).</summary>
        /// <param name="estado">Estado filtrado (opcional).</param>
        /// <param name="idCliente">Cliente filtrado (opcional).</param>
        /// <returns>La lista con los filtros.</returns>
        [HttpGet]
        public IActionResult Index(EstadoFactura? estado, int? idCliente) => View(new FacturasViewModel
        {
            Facturas = facturas.Listar(estado, idCliente),
            Estado = estado,
            IdCliente = idCliente,
            Clientes = Opciones.DeClientes(clientes.Listar(), idCliente)
        });

        /// <summary>Formulario de emisión (RF-13).</summary>
        /// <returns>El formulario.</returns>
        [HttpGet]
        [Permiso(Modulo.Facturacion, Editar = true)]
        public IActionResult Emitir() => View(ConContratos(new EmitirFacturaViewModel()));

        /// <summary>RF-13: emite una factura Pendiente para el contrato.</summary>
        /// <param name="modelo">Datos del formulario.</param>
        /// <returns>Redirección a la lista o el formulario con los errores.</returns>
        [HttpPost]
        [Permiso(Modulo.Facturacion, Editar = true)]
        public IActionResult Emitir(EmitirFacturaViewModel modelo)
        {
            string codigo = string.Empty;
            if (ModelState.IsValid && Ejecutar(() => codigo = facturas.Emitir(modelo.IdContrato, modelo.Valor, modelo.FechaEmision, modelo.FechaVencimiento),
                    EmitirFacturaViewModel.Campos))
            {
                Confirmar($"Factura {codigo} emitida por {Opciones.Moneda(modelo.Valor)} (Pendiente).");
                return RedirectToAction(nameof(Index));
            }
            return View(ConContratos(modelo));
        }

        /// <summary>Formulario de pago (RF-15).</summary>
        /// <param name="id">Factura.</param>
        /// <returns>El formulario o, si ya está pagada, la lista con el aviso (RN-05).</returns>
        [HttpGet]
        [Permiso(Modulo.Facturacion, Editar = true)]
        public IActionResult Pagar(int id)
        {
            var factura = facturas.Obtener(id);
            if (factura.Estado == EstadoFactura.Pagada)
            {
                TempData["Aviso"] = $"La factura {factura.CodigoFactura} ya está pagada (RN-05).";
                return RedirectToAction(nameof(Index));
            }
            return View(PagoViewModel.Desde(factura));
        }

        /// <summary>RF-15 y RF-16: registra el pago por el total y la factura queda Pagada (una transacción).</summary>
        /// <param name="id">Factura.</param>
        /// <param name="modelo">Fecha y método.</param>
        /// <returns>Redirección al historial o el formulario con los errores.</returns>
        [HttpPost]
        [Permiso(Modulo.Facturacion, Editar = true)]
        public IActionResult Pagar(int id, PagoViewModel modelo)
        {
            var factura = facturas.Obtener(id);
            string codigo = string.Empty;
            if (ModelState.IsValid && Ejecutar(() => codigo = facturas.RegistrarPago(id, modelo.FechaPago!.Value, modelo.Metodo), PagoViewModel.Campos))
            {
                Confirmar($"Pago {codigo} registrado: la factura {factura.CodigoFactura} quedó Pagada.");
                return RedirectToAction(nameof(Pagos));
            }
            var vista = PagoViewModel.Desde(factura);
            vista.FechaPago = modelo.FechaPago;
            vista.Metodo = modelo.Metodo;
            return View(vista);
        }

        /// <summary>RF-17: historial de pagos.</summary>
        /// <returns>La lista de pagos.</returns>
        [HttpGet]
        public IActionResult Pagos() => View(facturas.HistorialPagos());

        /// <summary>RF-18: exporta la facturación (con el mismo filtro de la lista) y el historial de pagos a PDF.</summary>
        /// <param name="estado">Estado filtrado (opcional).</param>
        /// <param name="idCliente">Cliente filtrado (opcional).</param>
        /// <returns>El archivo PDF.</returns>
        [HttpGet]
        public IActionResult ExportarPdf(EstadoFactura? estado, int? idCliente)
        {
            var lista = facturas.Listar(estado, idCliente);
            string filtro = (estado?.ATexto() ?? "todos los estados")
                + (idCliente is null ? ", todos los clientes" : ", cliente " + (lista.FirstOrDefault()?.NombreCliente ?? idCliente.ToString()));
            byte[] pdf = ReporteFacturacionPdf.Generar(lista, facturas.HistorialPagos(), filtro, User.NombreParaMostrar(), DateTime.Now);
            return File(pdf, "application/pdf", $"facturacion_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
        }

        private EmitirFacturaViewModel ConContratos(EmitirFacturaViewModel modelo)
        {
            modelo.Contratos = Opciones.DeContratos(clientes.ListarContratos(), modelo.IdContrato);
            return modelo;
        }
    }
}
