// Archivo:   Models/EstadoPlan.cs
// Propósito: Estados posibles de un plan de Internet (olor V2-3).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Models
{
    /// <summary>Estado comercial de un plan (tabla <c>planes</c>, columna <c>estado</c>).</summary>
    public enum EstadoPlan
    {
        /// <summary>Vigente / operativo.</summary>
        Activo,
        /// <summary>Retirado del catálogo; no se ofrece a clientes nuevos.</summary>
        Inactivo
    }
}
