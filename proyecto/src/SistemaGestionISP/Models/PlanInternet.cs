// Archivo:   Models/PlanInternet.cs
// Propósito: Entidad PlanInternet (tabla planes) del módulo M2.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Models
{
    /// <summary>Plan comercial de Internet (tabla <c>planes</c>, Módulo 2).</summary>
    public class PlanInternet
    {
        /// <summary>Identificador del plan (planes.id_plan).</summary>
        public int IdPlan { get; set; }
        /// <summary>Código visible del plan (PLN-NN).</summary>
        public string CodigoPlan { get; set; } = string.Empty;
        /// <summary>Nombre comercial del plan.</summary>
        public string NombrePlan { get; set; } = string.Empty;

        /// <summary>Velocidad como texto, tal como la guarda la base (por ejemplo «100 Mbps»).</summary>
        public string Velocidad { get; set; } = string.Empty;

        /// <summary>Precio mensual en USD.</summary>
        public decimal PrecioMensual { get; set; }
        /// <summary>Descripción comercial del plan (opcional).</summary>
        public string Descripcion { get; set; } = string.Empty;
        /// <summary>Estado del plan en el catálogo.</summary>
        public EstadoPlan Estado { get; set; } = EstadoPlan.Activo;
    }
}
