// Archivo:   Excepciones/ReglaNegocioException.cs
// Propósito: Operación válida en forma pero prohibida por una regla de negocio del V2 (RN-01 a RN-09).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Excepciones
{
    /// <summary>
    /// Se lanza cuando una operación viola una regla de negocio; por ejemplo, pagar una factura ya pagada
    /// (RN-05) o avanzar una solicitud ya resuelta (RN-06). Indica qué regla se aplicó.
    /// </summary>
    public class ReglaNegocioException : IspException
    {
        /// <summary>Identificador de la regla (por ejemplo «RN-05»).</summary>
        public string Regla { get; } = string.Empty;

        /// <summary>Crea la excepción con un mensaje genérico.</summary>
        public ReglaNegocioException()
            : base("La operación no está permitida por las reglas del negocio.")
        {
        }

        /// <summary>Crea la excepción con un mensaje libre.</summary>
        /// <param name="mensaje">Descripción de la regla incumplida.</param>
        public ReglaNegocioException(string mensaje)
            : base(mensaje)
        {
        }

        /// <summary>Crea la excepción conservando la causa original.</summary>
        /// <param name="mensaje">Descripción de la regla incumplida.</param>
        /// <param name="interna">Excepción que originó el problema.</param>
        public ReglaNegocioException(string mensaje, Exception? interna)
            : base(mensaje, interna)
        {
        }

        /// <summary>Crea la excepción indicando la regla del V2.</summary>
        /// <param name="regla">Identificador de la regla (RN-NN).</param>
        /// <param name="mensaje">Qué no está permitido.</param>
        /// <param name="interna">Causa original, si la hay.</param>
        public ReglaNegocioException(string regla, string mensaje, Exception? interna = null)
            : base($"{regla}: {mensaje}", interna)
        {
            Regla = regla;
        }
    }
}
