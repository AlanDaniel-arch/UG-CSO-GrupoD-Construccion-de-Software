// Archivo:   Models/EstadoTicket.cs
// Propósito: Estados de una solicitud de soporte y su transición sin retroceso (RN-06).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.ComponentModel;

namespace SistemaGestionISP.Models
{
    /// <summary>Estado de una solicitud de soporte (soporte_tecnico.estado_solicitud). Cierra el olor V2-3 en M4.</summary>
    public enum EstadoTicket
    {
        /// <summary>Registrada, sin atender.</summary>
        Abierto,
        /// <summary>Un técnico la está atendiendo.</summary>
        [Description("En proceso")] EnProceso,
        /// <summary>Atendida y cerrada.</summary>
        Resuelto
    }

    /// <summary>Regla de transición de las solicitudes de soporte.</summary>
    public static class EstadoTicketExtensiones
    {
        /// <summary>
        /// RN-06: una solicitud avanza en orden Abierto → En proceso → Resuelto y no retrocede.
        /// </summary>
        /// <param name="estado">Estado actual.</param>
        /// <returns>El estado siguiente, o <c>null</c> si ya está Resuelto.</returns>
        public static EstadoTicket? Siguiente(this EstadoTicket estado) => estado switch
        {
            EstadoTicket.Abierto => EstadoTicket.EnProceso,
            EstadoTicket.EnProceso => EstadoTicket.Resuelto,
            _ => null
        };
    }
}
