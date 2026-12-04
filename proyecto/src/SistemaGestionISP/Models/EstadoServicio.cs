// Archivo:   Models/EstadoServicio.cs
// Propósito: Estados del servicio y regla RN-07 de sincronización con el estado del contrato.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Models
{
    /// <summary>
    /// Estado operativo del servicio de un contrato (tabla <c>servicios</c>, columna
    /// <c>estado_servicio</c>). Los nombres coinciden con el ENUM de la base de datos.
    /// </summary>
    public enum EstadoServicio
    {
        /// <summary>Vigente / operativo.</summary>
        Activo,
        /// <summary>Suspendido temporalmente (por ejemplo, por falta de pago).</summary>
        Suspendido,
        /// <summary>Pendiente de instalación o activación.</summary>
        Pendiente
    }

    /// <summary>Reglas de negocio que dependen del estado del servicio.</summary>
    public static class EstadoServicioExtensiones
    {
        /// <summary>
        /// RN-07: al cambiar el estado del servicio, el contrato se actualiza en consecuencia.
        /// Servicio Activo → contrato Activo; cualquier otro estado → contrato Suspendido
        /// (mismo comportamiento que el prototipo web, <c>forms.js</c>).
        /// </summary>
        public static EstadoContrato AEstadoContrato(this EstadoServicio estado)
        {
            return estado == EstadoServicio.Activo ? EstadoContrato.Activo : EstadoContrato.Suspendido;
        }
    }
}
