// Archivo:   Excepciones/CuentaBloqueadaException.cs
// Propósito: Cuenta bloqueada tras tres intentos fallidos consecutivos (V2 §9.3, RNF-05).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Excepciones
{
    /// <summary>
    /// Se lanza en el tercer intento fallido (cuando se bloquea la cuenta) y en cualquier intento
    /// posterior mientras siga bloqueada, aunque la contraseña sea correcta. Este caso sí se informa
    /// de forma explícita: el usuario debe pedir el desbloqueo al Administrador.
    /// </summary>
    public sealed class CuentaBloqueadaException : AutenticacionException
    {
        /// <summary>Cuenta bloqueada.</summary>
        public string Usuario { get; } = string.Empty;

        /// <summary>Crea la excepción con un mensaje genérico.</summary>
        public CuentaBloqueadaException()
            : base("La cuenta está bloqueada por tres intentos fallidos.")
        {
        }

        /// <summary>Crea la excepción para la cuenta indicada (constructor del V2 §9.3).</summary>
        /// <param name="usuario">Cuenta bloqueada.</param>
        public CuentaBloqueadaException(string usuario)
            : this(usuario, null)
        {
        }

        /// <summary>Crea la excepción conservando la causa original.</summary>
        /// <param name="usuario">Cuenta bloqueada.</param>
        /// <param name="interna">Excepción que originó el problema.</param>
        public CuentaBloqueadaException(string usuario, Exception? interna)
            : base($"La cuenta '{usuario}' está bloqueada por tres intentos fallidos.", interna)
        {
            Usuario = usuario;
        }
    }
}
