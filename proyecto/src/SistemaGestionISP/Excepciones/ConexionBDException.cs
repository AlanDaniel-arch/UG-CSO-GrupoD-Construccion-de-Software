// Archivo:   Excepciones/ConexionBDException.cs
// Propósito: La base de datos no está disponible o mal configurada (fallo del entorno).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
// Autoría:   Jefferson Olvera (BaseDatosNoDisponibleException, rama jefferson/u1-s6-tolerancia-fallos);
//            renombrada ConexionBDException y ampliada a la configuración ausente.

namespace SistemaGestionISP.Excepciones
{
    /// <summary>
    /// Se lanza cuando MySQL no responde después de agotar los reintentos de
    /// <see cref="Data.PoliticaReintentos"/>, o cuando falta la cadena de conexión
    /// (variable de entorno ISP_DB_CONNECTION). La aplicación sigue abierta (degradación aceptable).
    /// </summary>
    public class ConexionBDException : IspException
    {
        /// <summary>Intentos realizados antes de rendirse (0 si el fallo es de configuración).</summary>
        public int Intentos { get; }

        /// <summary>Crea la excepción con un mensaje genérico.</summary>
        public ConexionBDException()
            : base("La base de datos no está disponible. Verifique que MySQL esté en ejecución.")
        {
        }

        /// <summary>Crea la excepción con un mensaje libre (por ejemplo, configuración ausente).</summary>
        /// <param name="mensaje">Descripción del problema.</param>
        public ConexionBDException(string mensaje)
            : base(mensaje)
        {
        }

        /// <summary>Crea la excepción conservando la causa original.</summary>
        /// <param name="mensaje">Descripción del problema.</param>
        /// <param name="interna">Excepción que originó el problema.</param>
        public ConexionBDException(string mensaje, Exception? interna)
            : base(mensaje, interna)
        {
        }

        /// <summary>Crea la excepción tras agotar los reintentos.</summary>
        /// <param name="intentos">Intentos realizados.</param>
        /// <param name="interna">Último error de conexión.</param>
        public ConexionBDException(int intentos, Exception? interna)
            : base($"La base de datos no está disponible (se realizaron {intentos} intentos). Verifique que MySQL esté en ejecución.", interna)
        {
            Intentos = intentos;
        }
    }
}
