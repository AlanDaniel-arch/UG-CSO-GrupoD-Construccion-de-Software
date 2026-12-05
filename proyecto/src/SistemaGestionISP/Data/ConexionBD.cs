// Archivo:   Data/ConexionBD.cs
// Propósito: Fábrica de conexiones MySQL; toma la cadena de ISP_DB_CONNECTION y abre con reintentos y timeout.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
// Autoría:   AbrirConexion, EsErrorDeConexion y los parámetros de tolerancia son de Jefferson Olvera
//            (rama jefferson/u1-s6-tolerancia-fallos), integrados a la interfaz IConexionBD.

using System.Net.Sockets;
using MySql.Data.MySqlClient;
using SistemaGestionISP.Excepciones;

namespace SistemaGestionISP.Data
{
    /// <summary>
    /// Administra la conexión con la base de datos MySQL <c>isp_gestion_db</c>. Aplica dos técnicas
    /// de tolerancia a fallos al abrir la conexión: un tiempo límite (para no quedar colgado si el
    /// servidor no responde) y reintentos con espera exponencial (<see cref="PoliticaReintentos"/>).
    /// </summary>
    public class ConexionBD : IConexionBD
    {
        /// <summary>
        /// Variable de entorno con la cadena de conexión. Es obligatoria: la contraseña nunca se
        /// escribe en el código ni en el repositorio.
        /// </summary>
        public const string VariableEntorno = "ISP_DB_CONNECTION";

        // Ajustes de la tolerancia a fallos. Peor caso de espera ≈ intentos × tiempo límite +
        // esperas entre intentos (3 × 3 s + 0,5 s + 1 s ≈ 10,5 s).
        /// <summary>Intentos para abrir la conexión.</summary>
        public const int MaxIntentos = 3;
        /// <summary>Espera base entre intentos, en milisegundos.</summary>
        public const int EsperaBaseMs = 500;
        /// <summary>Tiempo límite de cada intento de conexión, en segundos (si la cadena no indica otro).</summary>
        public const int TiempoLimiteSegundos = 3;

        private readonly string cadenaConexion;
        private readonly PoliticaReintentos politica;

        /// <summary>Usa la cadena de la variable de entorno <see cref="VariableEntorno"/>.</summary>
        /// <param name="alReintentar">Opcional: se avisa de cada intento fallido (para el log).</param>
        /// <exception cref="ConexionBDException">Si la variable no está definida.</exception>
        public ConexionBD(Action<int, Exception>? alReintentar = null)
            : this(Environment.GetEnvironmentVariable(VariableEntorno), alReintentar)
        {
        }

        /// <summary>Permite indicar la cadena de conexión directamente (pruebas de integración).</summary>
        /// <param name="cadenaConexion">Cadena de conexión de MySQL.</param>
        /// <param name="alReintentar">Opcional: se avisa de cada intento fallido (para el log).</param>
        /// <param name="politica">Opcional: política de reintentos distinta de la estándar.</param>
        /// <exception cref="ConexionBDException">Si la cadena está vacía o mal formada.</exception>
        public ConexionBD(string? cadenaConexion, Action<int, Exception>? alReintentar = null,
            PoliticaReintentos? politica = null)
        {
            if (string.IsNullOrWhiteSpace(cadenaConexion))
            {
                // Detección temprana de un fallo de configuración, con instrucciones para corregirlo.
                throw new ConexionBDException(
                    $"No está definida la variable de entorno {VariableEntorno} con la cadena de conexión a MySQL. " +
                    "Ejemplo (PowerShell): $env:ISP_DB_CONNECTION = \"Server=localhost;Database=isp_gestion_db;Uid=USUARIO;Pwd=CLAVE;\"");
            }

            this.cadenaConexion = AplicarTiempoLimite(cadenaConexion);
            this.politica = politica ?? new PoliticaReintentos(MaxIntentos, EsperaBaseMs, EsErrorDeConexion,
                alReintentar: alReintentar);
        }

        /// <inheritdoc />
        public MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(cadenaConexion);
        }

        /// <inheritdoc />
        public MySqlConnection AbrirConexion()
        {
            return politica.Ejecutar(() =>
            {
                var conexion = ObtenerConexion();
                try
                {
                    conexion.Open();
                    return conexion;
                }
                catch (Exception)
                {
                    // No se pierde el error: se libera el recurso y la excepción sigue hacia la política.
                    conexion.Dispose();
                    throw;
                }
            });
        }

        /// <summary>
        /// Indica si la excepción es un fallo de conexión (transitorio) que merece reintento.
        /// Números de MySQL: 0 no se pudo conectar, 1040 demasiadas conexiones, 1042 host
        /// inalcanzable, 1043 handshake inválido. El 1045 (acceso denegado) NO se reintenta:
        /// repetir una contraseña incorrecta no la corrige.
        /// </summary>
        /// <param name="ex">Excepción ocurrida al abrir la conexión.</param>
        /// <returns><c>true</c> si conviene reintentar.</returns>
        public static bool EsErrorDeConexion(Exception ex)
        {
            return (ex is MySqlException m && (m.Number == 0 || m.Number == 1040 || m.Number == 1042 || m.Number == 1043))
                   || ex is TimeoutException
                   || ex is SocketException;
        }

        /// <summary>Agrega «Connection Timeout» si la cadena no lo define.</summary>
        private static string AplicarTiempoLimite(string cadena)
        {
            try
            {
                var constructor = new MySqlConnectionStringBuilder(cadena);
                if (!cadena.Contains("timeout", StringComparison.OrdinalIgnoreCase))
                {
                    constructor.ConnectionTimeout = TiempoLimiteSegundos;
                }
                return constructor.ConnectionString;
            }
            catch (ArgumentException ex)
            {
                throw new ConexionBDException($"La cadena de conexión de {VariableEntorno} no tiene un formato válido.", ex);
            }
        }
    }
}
