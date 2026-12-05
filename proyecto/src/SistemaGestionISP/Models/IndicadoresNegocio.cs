// Archivo:   Models/IndicadoresNegocio.cs
// Propósito: Indicadores del panel general (RF-24): clientes, recaudación, cartera y soporte.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Models
{
    /// <summary>
    /// Indicadores del panel general (RF-24; V2 §4.1: «clientes activos, recaudación, valores por cobrar y
    /// soporte abierto»). Es de solo lectura para todos los roles.
    /// </summary>
    public class IndicadoresNegocio
    {
        /// <summary>Clientes registrados.</summary>
        public int ClientesRegistrados { get; set; }
        /// <summary>Clientes con al menos un contrato Activo.</summary>
        public int ClientesActivos { get; set; }
        /// <summary>Contratos cuyo servicio está Suspendido.</summary>
        public int ServiciosSuspendidos { get; set; }
        /// <summary>Suma de los pagos registrados (USD).</summary>
        public decimal Recaudacion { get; set; }
        /// <summary>Suma de las facturas Pendientes y Vencidas (USD).</summary>
        public decimal ValoresPorCobrar { get; set; }
        /// <summary>Facturas Vencidas (RN-04).</summary>
        public int FacturasVencidas { get; set; }
        /// <summary>Solicitudes de soporte que no están Resueltas (Abierto o En proceso).</summary>
        public int SoporteAbierto { get; set; }
        /// <summary>Planes Activos en el catálogo.</summary>
        public int PlanesActivos { get; set; }
    }
}
