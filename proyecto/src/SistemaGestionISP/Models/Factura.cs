// Archivo:   Models/Factura.cs
// Propósito: Entidad Factura (tabla facturas) del Módulo 3.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Models
{
    /// <summary>Factura mensual de un contrato (tabla <c>facturas</c>, RF-13, RF-14).</summary>
    public class Factura
    {
        /// <summary>Identificador autoincremental (facturas.id_factura).</summary>
        public int IdFactura { get; set; }
        /// <summary>Código visible (FAC-AAAA-NNN).</summary>
        public string CodigoFactura { get; set; } = string.Empty;
        /// <summary>Cliente facturado; se deriva del contrato (coherencia con RN-02).</summary>
        public int IdCliente { get; set; }
        /// <summary>Nombre del cliente (solo lectura, para listados).</summary>
        public string NombreCliente { get; set; } = string.Empty;
        /// <summary>Contrato facturado.</summary>
        public int IdContrato { get; set; }
        /// <summary>Código del contrato (solo lectura, para listados).</summary>
        public string CodigoContrato { get; set; } = string.Empty;
        /// <summary>Fecha de emisión.</summary>
        public DateTime FechaEmision { get; set; } = DateTime.Today;
        /// <summary>Fecha límite de pago.</summary>
        public DateTime FechaVencimiento { get; set; } = DateTime.Today.AddDays(15);
        /// <summary>Valor total en USD.</summary>
        public decimal ValorTotal { get; set; }
        /// <summary>Estado (RN-04).</summary>
        public EstadoFactura Estado { get; set; } = EstadoFactura.Pendiente;
    }
}
