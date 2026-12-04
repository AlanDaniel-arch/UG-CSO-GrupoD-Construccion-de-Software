// Archivo:   Excepciones/AutenticacionException.cs
// Propósito: Clase base abstracta de los errores de inicio de sesión (V2 §9.3, foro de la semana 6).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Excepciones
{
    /// <summary>
    /// Clase base de las excepciones de inicio de sesión. Permite capturar con un solo
    /// <c>catch</c> todos los errores de ingreso (usuario inexistente, contraseña incorrecta,
    /// cuenta bloqueada) y, a la vez, distinguirlos cuando hace falta.
    /// </summary>
    public abstract class AutenticacionException : IspException
    {
        /// <summary>Crea la excepción con un mensaje genérico.</summary>
        protected AutenticacionException()
            : base("No se pudo iniciar sesión.")
        {
        }

        /// <summary>Crea la excepción con el mensaje indicado.</summary>
        /// <param name="mensaje">Descripción del error de ingreso.</param>
        protected AutenticacionException(string mensaje)
            : base(mensaje)
        {
        }

        /// <summary>Crea la excepción conservando la causa original.</summary>
        /// <param name="mensaje">Descripción del error de ingreso.</param>
        /// <param name="interna">Excepción que originó el problema.</param>
        protected AutenticacionException(string mensaje, Exception? interna)
            : base(mensaje, interna)
        {
        }
    }
}
