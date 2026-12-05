// Archivo:   Repositories/IRegistroFacturas.cs
// Propósito: Operaciones de escritura de facturación (emisión, pago y vencimiento), separadas de la consulta.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>Escritura de facturas y pagos (RF-13, RF-15, RF-16, RN-04, RN-05). La usa el Cajero.</summary>
    public interface IRegistroFacturas
    {
        /// <summary>
        /// RF-13: emite una factura Pendiente para un contrato. El cliente se toma del propio contrato
        /// para que factura y contrato nunca apunten a clientes distintos.
        /// </summary>
        /// <param name="factura">Datos de la factura (contrato, fechas y valor).</param>
        /// <returns>Código de la factura creada (FAC-AAAA-NNN).</returns>
        /// <exception cref="Excepciones.RegistroNoEncontradoException">El contrato no existe.</exception>
        string EmitirFactura(Factura factura);

        /// <summary>
        /// RF-15 y RF-16: registra el pago por el valor total y marca la factura como Pagada, en una
        /// sola transacción.
        /// </summary>
        /// <param name="idFactura">Factura a pagar.</param>
        /// <param name="fechaPago">Fecha del pago.</param>
        /// <param name="metodo">Medio de pago.</param>
        /// <returns>Código del pago creado (PAG-AAAA-NNN).</returns>
        /// <exception cref="Excepciones.RegistroNoEncontradoException">La factura no existe.</exception>
        /// <exception cref="Excepciones.ReglaNegocioException">La factura ya estaba pagada (RN-05).</exception>
        string RegistrarPago(int idFactura, DateTime fechaPago, MetodoPago metodo);

        /// <summary>RN-04: marca como Vencidas las facturas Pendientes cuya fecha de vencimiento ya pasó.</summary>
        /// <param name="hoy">Fecha de referencia.</param>
        /// <returns>Número de facturas actualizadas.</returns>
        int MarcarVencidas(DateTime hoy);
    }
}
