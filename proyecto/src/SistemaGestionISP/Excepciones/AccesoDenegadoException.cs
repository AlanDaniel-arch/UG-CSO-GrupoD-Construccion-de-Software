// Archivo:   Excepciones/AccesoDenegadoException.cs
// Propósito: Operación no permitida para el rol del usuario (RF-02, RNF-04, RN-09).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Excepciones
{
    /// <summary>
    /// Se lanza cuando un usuario intenta una operación que su rol no autoriza; por ejemplo, desbloquear
    /// una cuenta sin ser Administrador. La autorización se comprueba en el servidor (RNF-04), no solo
    /// ocultando opciones en la interfaz.
    /// </summary>
    public class AccesoDenegadoException : IspException
    {
        /// <summary>Crea la excepción con un mensaje genérico.</summary>
        public AccesoDenegadoException()
            : base("Acceso denegado: su rol no permite esta operación.")
        {
        }

        /// <summary>Crea la excepción con el mensaje indicado.</summary>
        /// <param name="mensaje">Descripción de la operación denegada.</param>
        public AccesoDenegadoException(string mensaje)
            : base(mensaje)
        {
        }

        /// <summary>Crea la excepción conservando la causa original.</summary>
        /// <param name="mensaje">Descripción de la operación denegada.</param>
        /// <param name="interna">Excepción que originó el problema.</param>
        public AccesoDenegadoException(string mensaje, Exception? interna)
            : base(mensaje, interna)
        {
        }
    }
}
