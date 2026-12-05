// Archivo:   Models/EstadoContrato.cs
// Propósito: Estados posibles de un contrato (reemplaza cadenas mágicas, olor V2-3).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Models
{
    /// <summary>Estado de un contrato (tabla <c>contratos</c>, columna <c>estado_contrato</c>).</summary>
    public enum EstadoContrato
    {
        /// <summary>Vigente / operativo.</summary>
        Activo,
        /// <summary>Suspendido temporalmente (por ejemplo, por falta de pago).</summary>
        Suspendido,
        /// <summary>Terminado definitivamente.</summary>
        Cancelado
    }

    /// <summary>Reglas de negocio que dependen del estado del contrato.</summary>
    public static class EstadoContratoExtensiones
    {
        /// <summary>
        /// RN-07 en sentido inverso (al editar el contrato, RF-07): contrato Activo → servicio Activo;
        /// Suspendido o Cancelado → servicio Suspendido. Es el mismo comportamiento del prototipo
        /// (<c>forms.js</c>, edición de cliente y contrato).
        /// </summary>
        /// <param name="estado">Nuevo estado del contrato.</param>
        /// <returns>Estado que debe tener su servicio.</returns>
        public static EstadoServicio AEstadoServicio(this EstadoContrato estado)
        {
            return estado == EstadoContrato.Activo ? EstadoServicio.Activo : EstadoServicio.Suspendido;
        }
    }
}
