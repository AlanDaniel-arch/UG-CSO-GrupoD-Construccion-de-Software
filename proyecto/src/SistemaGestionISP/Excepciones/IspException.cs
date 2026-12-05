// Archivo:   Excepciones/IspException.cs
// Propósito: Raíz de la jerarquía de excepciones propias de ISP Manager (V2 §9).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
// Autoría:   idea original de Jefferson Olvera (ISPException, rama jefferson/u1-s6-tolerancia-fallos);
//            adaptada a la estructura del V2 (una clase por archivo, constructores estándar).

namespace SistemaGestionISP.Excepciones
{
    /// <summary>
    /// Excepción base de la aplicación. Todas las excepciones del dominio heredan de ella, así la
    /// capa de presentación puede capturarlas en un solo bloque (captura por niveles) y distinguirlas
    /// de los fallos no previstos del entorno (<see cref="Exception"/> genérica).
    /// </summary>
    public class IspException : Exception
    {
        /// <summary>Crea la excepción con un mensaje genérico.</summary>
        public IspException()
            : base("Ocurrió un error en ISP Manager.")
        {
        }

        /// <summary>Crea la excepción con un mensaje que puede mostrarse al usuario.</summary>
        /// <param name="mensaje">Descripción clara del problema, en español.</param>
        public IspException(string mensaje)
            : base(mensaje)
        {
        }

        /// <summary>Crea la excepción conservando la causa original (para el registro de errores).</summary>
        /// <param name="mensaje">Descripción clara del problema, en español.</param>
        /// <param name="interna">Excepción que originó el problema.</param>
        public IspException(string mensaje, Exception? interna)
            : base(mensaje, interna)
        {
        }
    }
}
