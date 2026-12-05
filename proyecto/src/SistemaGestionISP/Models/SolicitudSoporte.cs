// Archivo:   Models/SolicitudSoporte.cs
// Propósito: Entidad SolicitudSoporte (tabla soporte_tecnico) del Módulo 4.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Models
{
    /// <summary>Solicitud de soporte técnico (tabla <c>soporte_tecnico</c>, RF-21, RF-22).</summary>
    public class SolicitudSoporte
    {
        /// <summary>Identificador autoincremental (soporte_tecnico.id_soporte).</summary>
        public int IdSoporte { get; set; }
        /// <summary>Código visible (SOP-NNN).</summary>
        public string CodigoSolicitud { get; set; } = string.Empty;
        /// <summary>Cliente que reporta.</summary>
        public int IdCliente { get; set; }
        /// <summary>Nombre del cliente (solo lectura).</summary>
        public string NombreCliente { get; set; } = string.Empty;
        /// <summary>Descripción del problema.</summary>
        public string Descripcion { get; set; } = string.Empty;
        /// <summary>Fecha de registro.</summary>
        public DateTime FechaRegistro { get; set; } = DateTime.Today;
        /// <summary>Estado de atención (RN-06).</summary>
        public EstadoTicket Estado { get; set; } = EstadoTicket.Abierto;
        /// <summary>Técnico asignado (usuarios.id_usuario); opcional.</summary>
        public int? IdTecnicoAsignado { get; set; }
    }
}
