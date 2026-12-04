// Archivo:   Repositories/EquipoRepositorioMySql.cs
// Propósito: Implementación MySQL del inventario de equipos (tabla equipos).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using MySql.Data.MySqlClient;
using SistemaGestionISP.Data;
using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>Implementación MySQL de <see cref="IEquipoRepositorio"/>.</summary>
    public class EquipoRepositorioMySql : IEquipoRepositorio
    {
        private const int ErrorClaveDuplicada = 1062;
        private const int ErrorClaveForanea = 1452;

        private readonly IConexionBD db;

        /// <summary>Recibe el proveedor de conexiones por constructor (inyección de dependencias).</summary>
        /// <param name="db">Proveedor de conexiones a la base de datos.</param>
        public EquipoRepositorioMySql(IConexionBD db)
        {
            this.db = db;
        }

        /// <inheritdoc />
        public List<Equipo> Listar()
        {
            var equipos = new List<Equipo>();
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)
            using var cmd = AyudanteSql.Crear(conn, null,
                @"SELECT e.id_equipo, e.codigo_equipo, e.tipo_equipo, e.marca_modelo, e.numero_serie,
                         e.id_contrato, ct.codigo_contrato, e.estado_equipo
                  FROM equipos e LEFT JOIN contratos ct ON ct.id_contrato = e.id_contrato
                  ORDER BY e.id_equipo");
            using var lector = cmd.ExecuteReader();
            while (lector.Read())
            {
                int posContrato = lector.GetOrdinal("id_contrato");
                equipos.Add(new Equipo
                {
                    IdEquipo = lector.GetInt32("id_equipo"),
                    CodigoEquipo = lector.LeerTexto("codigo_equipo"),
                    TipoEquipo = lector.LeerTexto("tipo_equipo"),
                    MarcaModelo = lector.LeerTexto("marca_modelo"),
                    NumeroSerie = lector.LeerTexto("numero_serie"),
                    IdContrato = lector.IsDBNull(posContrato) ? null : lector.GetInt32(posContrato),
                    CodigoContrato = lector.LeerTexto("codigo_contrato", "Sin asignar"),
                    Estado = TextoBaseDatos.Desde<EstadoEquipo>(lector.GetString("estado_equipo"))
                });
            }
            return equipos;
        }

        /// <inheritdoc />
        public string Registrar(Equipo equipo)
        {
            using var conn = db.AbrirConexion();
            using var tx = conn.BeginTransaction();
            try
            {
                long id;
                using (var cmd = AyudanteSql.Crear(conn, tx,
                    @"INSERT INTO equipos (codigo_equipo, tipo_equipo, marca_modelo, numero_serie, id_contrato, estado_equipo)
                      VALUES (@codigo, @tipo, @marca, @serie, @contrato, @estado)",
                    ("@codigo", AyudanteSql.CodigoTemporal()),
                    ("@tipo", equipo.TipoEquipo), ("@marca", equipo.MarcaModelo), ("@serie", equipo.NumeroSerie),
                    ("@contrato", equipo.IdContrato), ("@estado", equipo.Estado.ATexto())))
                {
                    cmd.ExecuteNonQuery();
                    id = cmd.LastInsertedId;
                }
                string codigo = AyudanteSql.AsignarCodigo(conn, tx, FormatoCodigo.Equipo, id);
                tx.Commit();
                return codigo;
            }
            catch (MySqlException ex) when (ex.Number == ErrorClaveDuplicada && ex.Message.Contains("numero_serie"))
            {
                AyudanteSql.Deshacer(tx, ex);
                throw new RegistroDuplicadoException("número de serie", equipo.NumeroSerie, ex);
            }
            catch (MySqlException ex) when (ex.Number == ErrorClaveForanea)
            {
                AyudanteSql.Deshacer(tx, ex);
                throw new RegistroNoEncontradoException("el contrato", equipo.IdContrato ?? 0, ex);
            }
            catch (Exception ex)
            {
                AyudanteSql.Deshacer(tx, ex);
                throw;
            }
        }

        /// <inheritdoc />
        public bool ActualizarEstado(int idEquipo, EstadoEquipo estado, int? idContrato)
        {
            using var conn = db.AbrirConexion();
            try
            {
                using var cmd = AyudanteSql.Crear(conn, null,
                    "UPDATE equipos SET estado_equipo = @estado, id_contrato = @contrato WHERE id_equipo = @id",
                    ("@estado", estado.ATexto()), ("@contrato", idContrato), ("@id", idEquipo));
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (MySqlException ex) when (ex.Number == ErrorClaveForanea)
            {
                throw new RegistroNoEncontradoException("el contrato", idContrato ?? 0, ex);
            }
        }
    }
}
