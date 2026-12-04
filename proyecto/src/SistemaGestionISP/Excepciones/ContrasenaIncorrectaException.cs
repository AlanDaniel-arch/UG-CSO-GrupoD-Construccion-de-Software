// Archivo:   Excepciones/ContrasenaIncorrectaException.cs
// Propósito: Contraseña que no coincide con el hash almacenado (V2 §9.3).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Excepciones
{
    /// <summary>
    /// Se lanza cuando la contraseña no coincide y la cuenta todavía no llegó al límite de intentos.
    /// Informa cuántos intentos quedan antes del bloqueo (RNF-05).
    /// </summary>
    public sealed class ContrasenaIncorrectaException : AutenticacionException
    {
        /// <summary>Intentos que quedan antes de bloquear la cuenta.</summary>
        public int IntentosRestantes { get; }

        /// <summary>Crea la excepción con un mensaje genérico.</summary>
        public ContrasenaIncorrectaException()
            : base("Contraseña incorrecta.")
        {
        }

        /// <summary>Crea la excepción indicando los intentos restantes (constructor del V2 §9.3).</summary>
        /// <param name="restantes">Intentos que quedan antes del bloqueo.</param>
        public ContrasenaIncorrectaException(int restantes)
            : base($"Contraseña incorrecta. Intentos restantes: {restantes}.")
        {
            IntentosRestantes = restantes;
        }

        /// <summary>Crea la excepción con un mensaje libre.</summary>
        /// <param name="mensaje">Descripción del error.</param>
        public ContrasenaIncorrectaException(string mensaje)
            : base(mensaje)
        {
        }

        /// <summary>Crea la excepción conservando la causa original.</summary>
        /// <param name="mensaje">Descripción del error.</param>
        /// <param name="interna">Excepción que originó el problema.</param>
        public ContrasenaIncorrectaException(string mensaje, Exception? interna)
            : base(mensaje, interna)
        {
        }
    }
}
