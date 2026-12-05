// Archivo:   Models/EstadoFactura.cs
// Propósito: Estados de una factura (RN-04); reemplaza cadenas mágicas (olor V2-3).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Models
{
    /// <summary>Estado de una factura (facturas.estado_factura, RN-04). Cierra el olor V2-3 en M3.</summary>
    public enum EstadoFactura
    {
        /// <summary>Emitida y sin pago (estado inicial).</summary>
        Pendiente,
        /// <summary>Pagada por su valor total (RN-05).</summary>
        Pagada,
        /// <summary>Superó su fecha de vencimiento sin pago.</summary>
        Vencida
    }
}
