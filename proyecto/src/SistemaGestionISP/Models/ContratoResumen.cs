// Archivo:   Models/ContratoResumen.cs
// Propósito: Fila de la consulta de contratos de un cliente (RF-08) con su plan y estados.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Models
{
    /// <summary>
    /// Contrato con los datos que se muestran al consultarlo (RF-07, RF-08): cliente, plan, estado del
    /// contrato y estado de su servicio. Es una vista de lectura de <c>contratos</c>, <c>clientes</c>,
    /// <c>planes</c> y <c>servicios</c>.
    /// </summary>
    public class ContratoResumen
    {
        /// <summary>Identificador del contrato (contratos.id_contrato).</summary>
        public int IdContrato { get; set; }
        /// <summary>Código visible (CTR-AAAA-NNN).</summary>
        public string CodigoContrato { get; set; } = string.Empty;
        /// <summary>Cliente titular.</summary>
        public int IdCliente { get; set; }
        /// <summary>Nombres y apellidos del titular.</summary>
        public string NombreCliente { get; set; } = string.Empty;
        /// <summary>Plan contratado.</summary>
        public int IdPlan { get; set; }
        /// <summary>Nombre comercial del plan.</summary>
        public string NombrePlan { get; set; } = string.Empty;
        /// <summary>Precio mensual del plan en USD.</summary>
        public decimal PrecioMensual { get; set; }
        /// <summary>Fecha de inicio del contrato.</summary>
        public DateTime FechaInicio { get; set; }
        /// <summary>Estado del contrato.</summary>
        public EstadoContrato EstadoContrato { get; set; }
        /// <summary>Estado del servicio asociado (relación 1:1, RN-02); <c>null</c> si aún no tiene servicio.</summary>
        public EstadoServicio? EstadoServicio { get; set; }
    }
}
