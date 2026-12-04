// Archivo:   Infraestructura/IRegistroErrores.cs
// Propósito: Abstracción del registro (log) de eventos y errores; ningún error se silencia (V2 §7.1).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Infraestructura
{
    /// <summary>
    /// Registro de eventos y errores. La capa de presentación muestra al usuario un mensaje amigable
    /// y deja aquí el detalle técnico (tipo de excepción, mensaje y pila) para el diagnóstico.
    /// </summary>
    public interface IRegistroErrores
    {
        /// <summary>Registra un evento normal (por ejemplo, un ingreso correcto).</summary>
        /// <param name="mensaje">Descripción del evento.</param>
        void Informacion(string mensaje);

        /// <summary>Registra una situación anómala que el sistema controló.</summary>
        /// <param name="mensaje">Descripción del evento.</param>
        /// <param name="excepcion">Excepción asociada, si la hay.</param>
        void Advertencia(string mensaje, Exception? excepcion = null);

        /// <summary>Registra un error que impidió completar una operación.</summary>
        /// <param name="mensaje">Descripción del evento.</param>
        /// <param name="excepcion">Excepción asociada, si la hay.</param>
        void Error(string mensaje, Exception? excepcion = null);
    }
}
