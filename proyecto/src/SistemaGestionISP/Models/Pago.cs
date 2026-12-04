// Archivo:   Models/Pago.cs
// Propósito: Entidad Pago (tabla pagos) del Módulo 3.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Models
{
    /// <summary>Pago aplicado a una factura (tabla <c>pagos</c>, RF-15, RF-17).</summary>
    public class Pago
    {
        /// <summary>Identificador autoincremental (pagos.id_pago).</summary>
        public int IdPago { get; set; }
        /// <summary>Código visible (PAG-AAAA-NNN).</summary>
        public string CodigoPago { get; set; } = string.Empty;
        /// <summary>Factura pagada.</summary>
        public int IdFactura { get; set; }
        /// <summary>Código de la factura pagada (solo lectura).</summary>
        public string CodigoFactura { get; set; } = string.Empty;
        /// <summary>Nombre del cliente (solo lectura).</summary>
        public string NombreCliente { get; set; } = string.Empty;
        /// <summary>Fecha del pago.</summary>
        public DateTime FechaPago { get; set; } = DateTime.Today;
        /// <summary>Valor pagado; siempre el total de la factura (RN-05).</summary>
        public decimal ValorPagado { get; set; }
        /// <summary>Medio de pago.</summary>
        public MetodoPago Metodo { get; set; }
    }
}
