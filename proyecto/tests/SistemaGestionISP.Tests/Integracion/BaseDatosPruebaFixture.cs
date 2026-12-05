// Archivo:   Integracion/BaseDatosPruebaFixture.cs
// Propósito: Crea una base de datos de PRUEBA (isp_gestion_test) con el script oficial, para no tocar la de desarrollo.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using MySql.Data.MySqlClient;
using SistemaGestionISP.Data;

namespace SistemaGestionISP.Tests.Integracion
{
    /// <summary>
    /// Prepara <c>isp_gestion_test</c> una sola vez para todas las pruebas de integración. Toma el
    /// servidor y las credenciales de la variable de entorno <see cref="VariableEntorno"/> y ejecuta
    /// <c>base_datos_isp.sql</c> cambiando el nombre de la base, de modo que la base de desarrollo
    /// (<c>isp_gestion_db</c>) nunca se borra.
    /// </summary>
    public sealed class BaseDatosPruebaFixture
    {
        /// <summary>Variable con la cadena de conexión del servidor de pruebas.</summary>
        public const string VariableEntorno = "ISP_DB_CONNECTION_PRUEBAS";

        /// <summary>Nombre de la base de datos que se crea para las pruebas.</summary>
        public const string NombreBase = "isp_gestion_test";

        /// <summary>Conexión a la base de prueba, con la misma política de reintentos que la aplicación.</summary>
        public IConexionBD Conexion { get; }

        /// <summary>Cadena de conexión a la base de prueba.</summary>
        public string Cadena { get; }

        /// <summary>Crea la base de prueba desde el script oficial.</summary>
        public BaseDatosPruebaFixture()
        {
            string origen = Environment.GetEnvironmentVariable(VariableEntorno)
                ?? throw new InvalidOperationException($"Defina {VariableEntorno} para ejecutar las pruebas de integración.");

            var servidor = new MySqlConnectionStringBuilder(origen) { Database = string.Empty, AllowUserVariables = true };
            string script = File.ReadAllText(RutasRepositorio.ScriptBaseDatos()).Replace("isp_gestion_db", NombreBase);
            using (var conexion = new MySqlConnection(servidor.ConnectionString))
            {
                conexion.Open();
                new MySqlScript(conexion, script).Execute();
            }

            Cadena = new MySqlConnectionStringBuilder(origen) { Database = NombreBase }.ConnectionString;
            Conexion = new ConexionBD(Cadena);
        }

        /// <summary>Ejecuta una consulta escalar sobre la base de prueba (para comprobar resultados).</summary>
        public object? Escalar(string sql, params (string Nombre, object Valor)[] parametros)
        {
            using var conexion = new MySqlConnection(Cadena);
            conexion.Open();
            using var comando = new MySqlCommand(sql, conexion);
            foreach (var (nombre, valor) in parametros) comando.Parameters.AddWithValue(nombre, valor);
            return comando.ExecuteScalar();
        }
    }

    /// <summary>Agrupa las pruebas que comparten la base de prueba (se ejecutan en serie).</summary>
    [CollectionDefinition(Nombre)]
    public class ColeccionBaseDatos : ICollectionFixture<BaseDatosPruebaFixture>
    {
        /// <summary>Nombre de la colección.</summary>
        public const string Nombre = "Base de datos MySQL de prueba";
    }

    /// <summary>
    /// [Fact] que se omite (y se informa como «omitida», no como aprobada) si no está definida
    /// <see cref="BaseDatosPruebaFixture.VariableEntorno"/>; así <c>dotnet test</c> funciona sin MySQL.
    /// </summary>
    public sealed class HechoIntegracionAttribute : FactAttribute
    {
        /// <summary>Configura la omisión según el entorno.</summary>
        public HechoIntegracionAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(BaseDatosPruebaFixture.VariableEntorno)))
            {
                Skip = $"Prueba de integración omitida: defina {BaseDatosPruebaFixture.VariableEntorno} con un servidor MySQL de pruebas.";
            }
        }
    }
}
