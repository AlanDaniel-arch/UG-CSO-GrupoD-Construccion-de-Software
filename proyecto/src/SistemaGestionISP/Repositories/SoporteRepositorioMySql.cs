// Archivo:   Repositories/SoporteRepositorioMySql.cs
// Propósito: Implementación MySQL de las solicitudes de soporte técnico (tabla soporte_tecnico).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using MySql.Data.MySqlClient;
using SistemaGestionISP.Data;
using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>Implementación MySQL de <see cref="ISoporteRepositorio"/>.</summary>
    public class SoporteRepositorioMySql : ISoporteRepositorio
    {
        private const int ErrorClaveForanea = 1452;
        private const string Select =
            @"SELECT s.id_soporte, s.codigo_solicitud, s.id_cliente, c.nombres_apellidos, s.descripcion_inconveniente,
                     s.fecha_registro, s.estado_solicitud, s.id_tecnico_asignado
              FROM soporte_tecnico s JOIN clientes c ON c.id_cliente = s.id_cliente";

        private readonly IConexionBD db;

        /// <summary>Recibe el proveedor de conexiones por constructor (inyección de dependencias).</summary>
        /// <param name="db">Proveedor de conexiones a la base de datos.</param>
        public SoporteRepositorioMySql(IConexionBD db)
        {
            this.db = db;
        }

        /// <inheritdoc />
        public List<SolicitudSoporte> Listar()
        {
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)
            using var cmd = AyudanteSql.Crear(conn, null, Select + " ORDER BY s.fecha_registro, s.id_soporte");
            return Leer(cmd);
        }

        /// <inheritdoc />
        public SolicitudSoporte? Obtener(int idSoporte)
        {
            using var conn = db.AbrirConexion();
            using var cmd = AyudanteSql.Crear(conn, null, Select + " WHERE s.id_soporte = @id", ("@id", idSoporte));
            return Leer(cmd).FirstOrDefault();
        }

        /// <inheritdoc />
        public string Registrar(SolicitudSoporte solicitud)
        {
            using var conn = db.AbrirConexion();
            using var tx = conn.BeginTransaction();
            try
            {
                long id;
                using (var cmd = AyudanteSql.Crear(conn, tx,
                    @"INSERT INTO soporte_tecnico (codigo_solicitud, id_cliente, descripcion_inconveniente, fecha_registro, estado_solicitud, id_tecnico_asignado)
                      VALUES (@codigo, @cliente, @descripcion, @fecha, 'Abierto', @tecnico)",
                    ("@codigo", AyudanteSql.CodigoTemporal()), ("@cliente", solicitud.IdCliente),
                    ("@descripcion", solicitud.Descripcion), ("@fecha", solicitud.FechaRegistro.Date),
                    ("@tecnico", solicitud.IdTecnicoAsignado)))
                {
                    cmd.ExecuteNonQuery();
                    id = cmd.LastInsertedId;
                }
                string codigo = AyudanteSql.AsignarCodigo(conn, tx, FormatoCodigo.Solicitud, id);
                tx.Commit();
                return codigo;
            }
            catch (MySqlException ex) when (ex.Number == ErrorClaveForanea)
            {
                AyudanteSql.Deshacer(tx, ex);
                throw new RegistroNoEncontradoException("el cliente o el técnico de la solicitud", solicitud.IdCliente, ex);
            }
            catch (Exception ex)
            {
                AyudanteSql.Deshacer(tx, ex);
                throw;
            }
        }

        /// <inheritdoc />
        public void ActualizarEstado(int idSoporte, EstadoTicket estado)
        {
            using var conn = db.AbrirConexion();
            using var cmd = AyudanteSql.Crear(conn, null,
                "UPDATE soporte_tecnico SET estado_solicitud = @estado WHERE id_soporte = @id",
                ("@estado", estado.ATexto()), ("@id", idSoporte));
            cmd.ExecuteNonQuery();
        }

        private static List<SolicitudSoporte> Leer(MySqlCommand cmd)
        {
            var lista = new List<SolicitudSoporte>();
            using var lector = cmd.ExecuteReader();
            while (lector.Read())
            {
                int posTecnico = lector.GetOrdinal("id_tecnico_asignado");
                lista.Add(new SolicitudSoporte
                {
                    IdSoporte = lector.GetInt32("id_soporte"),
                    CodigoSolicitud = lector.LeerTexto("codigo_solicitud"),
                    IdCliente = lector.GetInt32("id_cliente"),
                    NombreCliente = lector.LeerTexto("nombres_apellidos"),
                    Descripcion = lector.LeerTexto("descripcion_inconveniente"),
                    FechaRegistro = lector.GetDateTime("fecha_registro"),
                    Estado = TextoBaseDatos.Desde<EstadoTicket>(lector.GetString("estado_solicitud")),
                    IdTecnicoAsignado = lector.IsDBNull(posTecnico) ? null : lector.GetInt32(posTecnico)
                });
            }
            return lista;
        }
    }
}
