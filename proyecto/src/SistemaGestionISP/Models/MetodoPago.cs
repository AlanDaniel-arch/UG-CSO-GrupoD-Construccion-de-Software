// Archivo:   Models/MetodoPago.cs
// Propósito: Medios de pago aceptados (pagos.metodo_pago).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.ComponentModel;

namespace SistemaGestionISP.Models
{
    /// <summary>Medio de pago (pagos.metodo_pago).</summary>
    public enum MetodoPago
    {
        /// <summary>Pago en efectivo en caja.</summary>
        Efectivo,
        /// <summary>Transferencia bancaria.</summary>
        Transferencia,
        /// <summary>Tarjeta de débito o crédito.</summary>
        Tarjeta,
        /// <summary>Depósito bancario.</summary>
        [Description("Depósito")] Deposito
    }
}
