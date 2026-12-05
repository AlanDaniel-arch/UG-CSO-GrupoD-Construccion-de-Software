// Archivo:   Servicios/FacturaService.cs
// Propósito: Reglas de negocio del Módulo 3 (facturación y pagos: RN-04, RN-05), separadas del acceso a datos.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Repositories;

namespace SistemaGestionISP.Servicios
{
    /// <summary>
    /// Servicio de facturación (V2 §7.2: «FacturaService solo contiene reglas de facturación»). Depende de
    /// dos interfaces segregadas: <see cref="IConsultaFacturas"/> (lectura) e <see cref="IRegistroFacturas"/>
    /// (escritura). La fecha actual se inyecta para poder probar las reglas de vencimiento.
    /// </summary>
    public class FacturaService
    {
        private const decimal ValorMaximo = 99_999_999.99m; // facturas.valor_total DECIMAL(10,2)

        private readonly IConsultaFacturas consulta;
        private readonly IRegistroFacturas registro;
        private readonly Func<DateTime> hoy;

        /// <summary>Recibe sus dependencias por constructor (inyección de dependencias).</summary>
        /// <param name="consulta">Lectura de facturas y pagos.</param>
        /// <param name="registro">Escritura de facturas y pagos.</param>
        /// <param name="hoy">Reloj; por defecto <see cref="DateTime.Today"/>.</param>
        public FacturaService(IConsultaFacturas consulta, IRegistroFacturas registro, Func<DateTime>? hoy = null)
        {
            this.consulta = consulta ?? throw new ArgumentNullException(nameof(consulta));
            this.registro = registro ?? throw new ArgumentNullException(nameof(registro));
            this.hoy = hoy ?? (() => DateTime.Today);
        }

        /// <summary>
        /// RF-14: lista las facturas por estado y cliente. Antes aplica RN-04, para que las Pendientes
        /// cuyo vencimiento ya pasó aparezcan como Vencidas.
        /// </summary>
        /// <param name="estado">Estado buscado o <c>null</c>.</param>
        /// <param name="idCliente">Cliente buscado o <c>null</c>.</param>
        /// <returns>Facturas con el estado al día.</returns>
        public List<Factura> Listar(EstadoFactura? estado = null, int? idCliente = null)
        {
            registro.MarcarVencidas(hoy());
            return consulta.ListarFacturas(estado, idCliente);
        }

        /// <summary>RF-13: valida y emite una factura Pendiente para el contrato indicado.</summary>
        /// <param name="idContrato">Contrato facturado.</param>
        /// <param name="valor">Valor total en USD.</param>
        /// <param name="emision">Fecha de emisión.</param>
        /// <param name="vencimiento">Fecha de vencimiento.</param>
        /// <returns>Código de la factura (FAC-AAAA-NNN).</returns>
        /// <exception cref="ValidacionException">Valor o fechas no válidos.</exception>
        public string Emitir(int idContrato, decimal valor, DateTime emision, DateTime vencimiento)
        {
            if (idContrato <= 0) throw new ValidacionException("Contrato", "Seleccione un contrato.");
            if (valor <= 0 || valor > ValorMaximo) throw new ValidacionException("Valor", "Debe ser mayor que 0 y menor que 100 000 000.");
            if (decimal.Round(valor, 2) != valor) throw new ValidacionException("Valor", "Admite como máximo dos decimales.");
            if (vencimiento.Date < emision.Date) throw new ValidacionException("Vencimiento", "No puede ser anterior a la fecha de emisión.");

            return registro.EmitirFactura(new Factura
            {
                IdContrato = idContrato,
                ValorTotal = valor,
                FechaEmision = emision.Date,
                FechaVencimiento = vencimiento.Date,
                Estado = EstadoFactura.Pendiente // RN-04: toda factura nace Pendiente
            });
        }

        /// <summary>
        /// RF-15 y RF-16: registra el pago por el valor total y marca la factura como Pagada. RN-05: una
        /// factura pagada no admite un nuevo pago (se comprueba aquí y, de nuevo, dentro de la transacción).
        /// </summary>
        /// <param name="idFactura">Factura a pagar.</param>
        /// <param name="fechaPago">Fecha del pago; no puede ser futura.</param>
        /// <param name="metodo">Medio de pago.</param>
        /// <returns>Código del pago (PAG-AAAA-NNN).</returns>
        /// <exception cref="ValidacionException">Fecha futura o medio de pago no válido.</exception>
        /// <exception cref="RegistroNoEncontradoException">La factura no existe.</exception>
        /// <exception cref="ReglaNegocioException">La factura ya está pagada (RN-05).</exception>
        public string RegistrarPago(int idFactura, DateTime fechaPago, MetodoPago metodo)
        {
            if (fechaPago.Date > hoy()) throw new ValidacionException("Fecha de pago", "No puede ser una fecha futura.");
            if (!Enum.IsDefined(metodo)) throw new ValidacionException("Método de pago", "Elija efectivo, transferencia, tarjeta o depósito.");

            var factura = consulta.ObtenerFactura(idFactura)
                          ?? throw new RegistroNoEncontradoException("la factura", idFactura);
            if (factura.Estado == EstadoFactura.Pagada)
            {
                throw new ReglaNegocioException("RN-05", $"la factura {factura.CodigoFactura} ya está pagada y no admite un nuevo pago.");
            }
            return registro.RegistrarPago(idFactura, fechaPago.Date, metodo);
        }

        /// <summary>Obtiene una factura (por ejemplo, para el formulario de pago).</summary>
        /// <param name="idFactura">Identificador de la factura.</param>
        /// <returns>La factura.</returns>
        /// <exception cref="RegistroNoEncontradoException">La factura no existe.</exception>
        public Factura Obtener(int idFactura) =>
            consulta.ObtenerFactura(idFactura) ?? throw new RegistroNoEncontradoException("la factura", idFactura);

        /// <summary>RF-17: historial de pagos.</summary>
        /// <returns>Pagos del más reciente al más antiguo.</returns>
        public List<Pago> HistorialPagos() => consulta.HistorialPagos();
    }
}
