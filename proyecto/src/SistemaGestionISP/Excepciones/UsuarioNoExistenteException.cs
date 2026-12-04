// Archivo:   Excepciones/UsuarioNoExistenteException.cs
// Propósito: Inicio de sesión con un usuario que no está registrado (V2 §9.3).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Excepciones
{
    /// <summary>
    /// Se lanza cuando el nombre de usuario no existe en la tabla <c>usuarios</c>. Por seguridad,
    /// la interfaz no muestra este mensaje literal: muestra «Usuario o contraseña incorrectos» para
    /// no revelar qué cuentas existen (decisión de seguridad del V2 §9.3).
    /// </summary>
    public sealed class UsuarioNoExistenteException : AutenticacionException
    {
        /// <summary>Usuario que se intentó usar.</summary>
        public string Usuario { get; } = string.Empty;

        /// <summary>Crea la excepción con un mensaje genérico.</summary>
        public UsuarioNoExistenteException()
            : base("El usuario no está registrado.")
        {
        }

        /// <summary>Crea la excepción para el usuario indicado.</summary>
        /// <param name="usuario">Nombre de usuario escrito.</param>
        public UsuarioNoExistenteException(string usuario)
            : this(usuario, null)
        {
        }

        /// <summary>Crea la excepción conservando la causa original.</summary>
        /// <param name="usuario">Nombre de usuario escrito.</param>
        /// <param name="interna">Excepción que originó el problema.</param>
        public UsuarioNoExistenteException(string usuario, Exception? interna)
            : base($"El usuario '{usuario}' no está registrado.", interna)
        {
            Usuario = usuario;
        }
    }
}
