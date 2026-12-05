// Archivo:   Models/EstadoEquipo.cs
// Propósito: Estados de un equipo CPE/ONT (RN-03).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.ComponentModel;

namespace SistemaGestionISP.Models
{
    /// <summary>Estado de un equipo CPE/ONT (equipos.estado_equipo, RN-03).</summary>
    public enum EstadoEquipo
    {
        /// <summary>Instalado en un contrato.</summary>
        Asignado,
        /// <summary>En bodega, sin contrato.</summary>
        Disponible,
        /// <summary>En revisión técnica.</summary>
        [Description("En mantenimiento")] EnMantenimiento
    }
}
