// Archivo:   Data/AyudanteSql.cs
// Propósito: Utilidades compartidas por los repositorios: comandos parametrizados y lectura de columnas NULL.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System;
using MySql.Data.MySqlClient;

namespace SistemaGestionISP.Data
{
    /// <summary>
    /// Utilidades comunes de los repositorios. Evita repetir en cada consulta la creación del
    /// comando con parámetros y la lectura de columnas que admiten NULL (código duplicado).
    /// </summary>
    internal static class AyudanteSql
    {
        /// <summary>
        /// Crea un comando con parámetros. Todos los valores viajan como parámetros (nunca
        /// concatenados al texto SQL), lo que previene la inyección SQL.
        /// </summary>
        /// <param name="conexion">Conexión ya abierta.</param>
        /// <param name="transaccion">Transacción en curso o null.</param>
        /// <param name="sql">Sentencia con parámetros @nombre.</param>
        /// <param name="parametros">Pares (nombre, valor); un valor null se envía como NULL.</param>
        public static MySqlCommand Crear(MySqlConnection conexion, MySqlTransaction? transaccion, string sql,
            params (string Nombre, object? Valor)[] parametros)
        {
            var comando = new MySqlCommand(sql, conexion, transaccion);
            foreach (var (nombre, valor) in parametros)
            {
                comando.Parameters.AddWithValue(nombre, valor ?? DBNull.Value);
            }
            return comando;
        }

        /// <summary>
        /// Deshace la transacción después de un error (recuperación hacia atrás: la base vuelve al
        /// estado anterior a la operación). Si el propio rollback falla, por ejemplo porque se cayó
        /// la conexión, MySQL descarta igualmente lo no confirmado; ese segundo error se adjunta a
        /// la excepción original en lugar de ocultarla.
        /// </summary>
        /// <param name="transaccion">Transacción abierta que no llegó a confirmarse.</param>
        /// <param name="causa">Excepción que provocó el rollback.</param>
        public static void Deshacer(MySqlTransaction transaccion, Exception causa)
        {
            try
            {
                transaccion.Rollback();
            }
            catch (Exception errorRollback) when (errorRollback is MySqlException or InvalidOperationException)
            {
                causa.Data["ErrorRollback"] = errorRollback.Message;
            }
        }

        /// <summary>Código temporal único para insertar un registro antes de conocer su identificador.</summary>
        /// <param name="largo">Caracteres del sufijo aleatorio (según el tamaño de la columna).</param>
        /// <returns>Texto «TMP-» seguido de caracteres hexadecimales.</returns>
        public static string CodigoTemporal(int largo = 16) => "TMP-" + Guid.NewGuid().ToString("N")[..largo];

        /// <summary>
        /// Reemplaza el código temporal por el definitivo (PREFIJO-[AAAA-]NNN), derivado del identificador
        /// AUTO_INCREMENT: nunca se repite, a diferencia de «length + 1» (olor V2-7). GREATEST evita que
        /// LPAD trunque los identificadores de 4 o más cifras. Devuelve el código asignado.
        /// </summary>
        /// <param name="conexion">Conexión abierta.</param>
        /// <param name="transaccion">Transacción del alta.</param>
        /// <param name="formato">Tabla, columnas y prefijo del código.</param>
        /// <param name="id">Identificador del registro recién insertado.</param>
        /// <returns>El código definitivo.</returns>
        public static string AsignarCodigo(MySqlConnection conexion, MySqlTransaction transaccion, FormatoCodigo formato, long id)
        {
            string anio = formato.ColumnaFecha is null ? string.Empty : $"YEAR({formato.ColumnaFecha}), '-', ";
            string numero = $"LPAD({formato.ColumnaId}, GREATEST(3, CHAR_LENGTH({formato.ColumnaId})), '0')";
            using (var actualizar = Crear(conexion, transaccion,
                $"UPDATE {formato.Tabla} SET {formato.ColumnaCodigo} = CONCAT('{formato.Prefijo}-', {anio}{numero}) WHERE {formato.ColumnaId} = @id",
                ("@id", id)))
            {
                actualizar.ExecuteNonQuery();
            }
            using var leer = Crear(conexion, transaccion,
                $"SELECT {formato.ColumnaCodigo} FROM {formato.Tabla} WHERE {formato.ColumnaId} = @id", ("@id", id));
            return Convert.ToString(leer.ExecuteScalar()) ?? string.Empty;
        }

        /// <summary>Lee una columna de texto por nombre; si es NULL devuelve el valor por defecto.</summary>
        public static string LeerTexto(this MySqlDataReader lector, string columna, string porDefecto = "")
        {
            int posicion = lector.GetOrdinal(columna);
            return lector.IsDBNull(posicion) ? porDefecto : lector.GetString(posicion);
        }
    }
}
