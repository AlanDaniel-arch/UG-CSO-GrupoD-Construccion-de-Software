// Archivo:   Repositories/ClienteRepositorioMySql.cs
// Propósito: Implementación MySQL del repositorio de clientes: registro transaccional cliente + contrato + servicio.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using MySql.Data.MySqlClient;
using SistemaGestionISP.Data;
using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>Implementación MySQL de <see cref="IClienteRepositorio"/> (tablas clientes, contratos y servicios).</summary>
    public class ClienteRepositorioMySql : IClienteRepositorio
    {
        private const int ErrorClaveDuplicada = 1062;   // ER_DUP_ENTRY
        private const int ErrorClaveForanea = 1452;     // ER_NO_REFERENCED_ROW_2

        private readonly IConexionBD db;

        /// <summary>Recibe el proveedor de conexiones por constructor (inyección de dependencias).</summary>
        /// <param name="db">Proveedor de conexiones a la base de datos.</param>
        public ClienteRepositorioMySql(IConexionBD db)
        {
            this.db = db;
        }

        /// <inheritdoc />
        public string RegistrarConContrato(Cliente cliente, int idPlan)
        {
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)
            using var tx = conn.BeginTransaction();
            try
            {
                long idCliente = InsertarCliente(conn, tx, cliente);
                long idContrato = InsertarContrato(conn, tx, idCliente, idPlan);
                InsertarServicio(conn, tx, idCliente, idContrato);
                string codigoContrato = LeerCodigoContrato(conn, tx, idContrato);

                tx.Commit(); // solo aquí se hacen visibles los tres registros
                return codigoContrato;
            }
            catch (MySqlException ex) when (ex.Number == ErrorClaveDuplicada && ex.Message.Contains("identificacion"))
            {
                AyudanteSql.Deshacer(tx, ex);
                throw new ClienteDuplicadoException(cliente.Identificacion, ex);
            }
            catch (MySqlException ex) when (ex.Number == ErrorClaveForanea)
            {
                AyudanteSql.Deshacer(tx, ex);
                throw new RegistroNoEncontradoException("el plan", idPlan, ex);
            }
            catch (Exception ex)
            {
                // Recuperación hacia atrás: no quedan clientes sin contrato ni contratos sin servicio.
                AyudanteSql.Deshacer(tx, ex);
                throw;
            }
        }

        /// <inheritdoc />
        public List<ClienteResumen> Listar()
        {
            var lista = new List<ClienteResumen>();
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)

            // LEFT JOIN: un cliente sin contrato también aparece en el listado.
            using var cmd = AyudanteSql.Crear(conn, null,
                @"SELECT c.id_cliente, c.identificacion, c.nombres_apellidos, c.telefono, c.correo,
                         ct.codigo_contrato, p.nombre_plan, ct.estado_contrato
                  FROM clientes c
                  LEFT JOIN contratos ct ON ct.id_cliente = c.id_cliente
                  LEFT JOIN planes p ON p.id_plan = ct.id_plan
                  ORDER BY c.id_cliente, ct.id_contrato");
            using var lector = cmd.ExecuteReader();

            while (lector.Read())
            {
                lista.Add(new ClienteResumen
                {
                    IdCliente = lector.GetInt32("id_cliente"),
                    Identificacion = lector.LeerTexto("identificacion"),
                    NombresApellidos = lector.LeerTexto("nombres_apellidos"),
                    Telefono = lector.LeerTexto("telefono"),
                    Correo = lector.LeerTexto("correo"),
                    CodigoContrato = lector.LeerTexto("codigo_contrato", "Sin contrato"),
                    NombrePlan = lector.LeerTexto("nombre_plan", "—"),
                    EstadoContrato = lector.LeerTexto("estado_contrato", "—")
                });
            }
            return lista;
        }

        /// <summary>Paso 1: inserta el cliente y devuelve su identificador.</summary>
        private static long InsertarCliente(MySqlConnection conn, MySqlTransaction tx, Cliente cliente)
        {
            using var cmd = AyudanteSql.Crear(conn, tx,
                @"INSERT INTO clientes (identificacion, nombres_apellidos, direccion, telefono, correo, fecha_registro)
                  VALUES (@identificacion, @nombres, @direccion, @telefono, @correo, @fecha)",
                ("@identificacion", cliente.Identificacion),
                ("@nombres", cliente.NombresApellidos),
                ("@direccion", cliente.Direccion),
                ("@telefono", cliente.Telefono),
                ("@correo", cliente.Correo),
                ("@fecha", cliente.FechaRegistro.Date));
            cmd.ExecuteNonQuery();
            return cmd.LastInsertedId;
        }

        /// <summary>
        /// Paso 2: inserta el contrato. El código definitivo (CTR-AAAA-NNN) se deriva del identificador
        /// autoincremental, para que nunca se repita (a diferencia de «length + 1», V2 §7.3); mientras
        /// tanto se usa un código temporal único. GREATEST evita que LPAD trunque los identificadores
        /// de 4 o más cifras (LPAD(1000, 3) devolvería «100»).
        /// </summary>
        private static long InsertarContrato(MySqlConnection conn, MySqlTransaction tx, long idCliente, int idPlan)
        {
            long idContrato;
            using (var cmd = AyudanteSql.Crear(conn, tx,
                @"INSERT INTO contratos (codigo_contrato, id_cliente, id_plan, fecha_inicio, estado_contrato)
                  VALUES (@codigo, @cliente, @plan, @inicio, 'Activo')",
                ("@codigo", "TMP-" + Guid.NewGuid().ToString("N")[..20]),
                ("@cliente", idCliente),
                ("@plan", idPlan),
                ("@inicio", DateTime.Today)))
            {
                cmd.ExecuteNonQuery();
                idContrato = cmd.LastInsertedId;
            }

            using (var cmd = AyudanteSql.Crear(conn, tx,
                @"UPDATE contratos
                  SET codigo_contrato = CONCAT('CTR-', YEAR(fecha_inicio), '-', LPAD(id_contrato, GREATEST(3, CHAR_LENGTH(id_contrato)), '0'))
                  WHERE id_contrato = @id",
                ("@id", idContrato)))
            {
                cmd.ExecuteNonQuery();
            }
            return idContrato;
        }

        /// <summary>Paso 3: crea el servicio del contrato (relación 1:1, RN-02), inicialmente Activo.</summary>
        private static void InsertarServicio(MySqlConnection conn, MySqlTransaction tx, long idCliente, long idContrato)
        {
            long idServicio;
            using (var cmd = AyudanteSql.Crear(conn, tx,
                @"INSERT INTO servicios (codigo_servicio, id_cliente, id_contrato, estado_servicio, fecha_actualizacion)
                  VALUES (@codigo, @cliente, @contrato, 'Activo', @fecha)",
                ("@codigo", "TMP-" + Guid.NewGuid().ToString("N")[..16]),
                ("@cliente", idCliente),
                ("@contrato", idContrato),
                ("@fecha", DateTime.Today)))
            {
                cmd.ExecuteNonQuery();
                idServicio = cmd.LastInsertedId;
            }

            using var actualizar = AyudanteSql.Crear(conn, tx,
                "UPDATE servicios SET codigo_servicio = CONCAT('SRV-', LPAD(id_servicio, GREATEST(3, CHAR_LENGTH(id_servicio)), '0')) WHERE id_servicio = @id",
                ("@id", idServicio));
            actualizar.ExecuteNonQuery();
        }

        /// <summary>Paso 4: lee el código del contrato recién creado, para informarlo al usuario.</summary>
        private static string LeerCodigoContrato(MySqlConnection conn, MySqlTransaction tx, long idContrato)
        {
            using var cmd = AyudanteSql.Crear(conn, tx,
                "SELECT codigo_contrato FROM contratos WHERE id_contrato = @id",
                ("@id", idContrato));
            return Convert.ToString(cmd.ExecuteScalar()) ?? string.Empty;
        }
    }
}
