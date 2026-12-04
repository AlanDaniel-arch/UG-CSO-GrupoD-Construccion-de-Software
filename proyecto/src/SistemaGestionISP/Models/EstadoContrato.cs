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
}
