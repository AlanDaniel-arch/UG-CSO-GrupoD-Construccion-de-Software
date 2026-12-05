// Archivo:   Excepciones/RegistroDuplicadoException.cs
// Propósito: Valor que debe ser único y ya existe (por ejemplo, el número de serie de un equipo, RN-03).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Excepciones
{
    /// <summary>
    /// Se lanza al registrar un valor único repetido distinto de la identificación del cliente
    /// (que tiene su propia <see cref="ClienteDuplicadoException"/>). Traduce el error 1062 de MySQL.
    /// </summary>
    public class RegistroDuplicadoException : IspException
    {
        /// <summary>Campo repetido (por ejemplo, «número de serie»).</summary>
        public string Campo { get; } = string.Empty;

        /// <summary>Crea la excepción con un mensaje genérico.</summary>
        public RegistroDuplicadoException()
            : base("Ya existe un registro con ese valor.")
        {
        }

        /// <summary>Crea la excepción con un mensaje libre.</summary>
        /// <param name="mensaje">Descripción del duplicado.</param>
        public RegistroDuplicadoException(string mensaje)
            : base(mensaje)
        {
        }

        /// <summary>Crea la excepción conservando la causa original.</summary>
        /// <param name="mensaje">Descripción del duplicado.</param>
        /// <param name="interna">Error original de MySQL.</param>
        public RegistroDuplicadoException(string mensaje, Exception? interna)
            : base(mensaje, interna)
        {
        }

        /// <summary>Crea la excepción para un campo y un valor concretos.</summary>
        /// <param name="campo">Campo único.</param>
        /// <param name="valor">Valor repetido.</param>
        /// <param name="interna">Error original de MySQL.</param>
        public RegistroDuplicadoException(string campo, string valor, Exception? interna)
            : base($"Ya existe un registro con {campo} «{valor}».", interna)
        {
            Campo = campo;
        }
    }
}
