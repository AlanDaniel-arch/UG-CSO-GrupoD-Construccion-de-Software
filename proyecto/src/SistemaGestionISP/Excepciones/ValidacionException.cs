// Archivo:   Excepciones/ValidacionException.cs
// Propósito: Dato de entrada que no cumple una regla (prevención de fallos, RNF-02).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
// Autoría:   Jefferson Olvera (rama jefferson/u1-s6-tolerancia-fallos); se agrega la propiedad Campo.

namespace SistemaGestionISP.Excepciones
{
    /// <summary>
    /// Se lanza cuando un dato de entrada no cumple las reglas: cédula inválida, campo obligatorio
    /// vacío, estado no permitido, etc. Se detecta antes de tocar la base de datos.
    /// </summary>
    public class ValidacionException : IspException
    {
        /// <summary>Nombre del campo que falló (por ejemplo, «Cédula o RUC»).</summary>
        public string Campo { get; } = string.Empty;

        /// <summary>Crea la excepción con un mensaje genérico.</summary>
        public ValidacionException()
            : base("Uno de los datos ingresados no es válido.")
        {
        }

        /// <summary>Crea la excepción con un mensaje libre.</summary>
        /// <param name="mensaje">Descripción del problema.</param>
        public ValidacionException(string mensaje)
            : base(mensaje)
        {
        }

        /// <summary>Crea la excepción conservando la causa original.</summary>
        /// <param name="mensaje">Descripción del problema.</param>
        /// <param name="interna">Excepción que originó el problema.</param>
        public ValidacionException(string mensaje, Exception? interna)
            : base(mensaje, interna)
        {
        }

        /// <summary>Crea la excepción indicando qué campo corregir.</summary>
        /// <param name="campo">Campo que falló.</param>
        /// <param name="mensaje">Qué debe corregir el usuario.</param>
        /// <param name="interna">Excepción que originó el problema, si la hay.</param>
        public ValidacionException(string campo, string mensaje, Exception? interna = null)
            : base($"[{campo}] {mensaje}", interna)
        {
            Campo = campo;
        }
    }
}
