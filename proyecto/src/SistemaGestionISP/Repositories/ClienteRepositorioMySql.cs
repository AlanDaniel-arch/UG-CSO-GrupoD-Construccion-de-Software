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
                string codigoContrato = AyudanteSql.AsignarCodigo(conn, tx, FormatoCodigo.Contrato, idContrato);
                long idServicio = InsertarServicio(conn, tx, idCliente, idContrato);
                AyudanteSql.AsignarCodigo(conn, tx, FormatoCodigo.Servicio, idServicio);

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
        public List<ClienteResumen> Listar() => ConsultarResumen(null);

        /// <inheritdoc />
        public List<ClienteResumen> Buscar(string texto)
        {
            // Los comodines de LIKE (% y _) y la barra se escapan: el texto se busca literalmente.
            string literal = (texto ?? string.Empty).Trim()
                .Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
            return ConsultarResumen("%" + literal + "%");
        }

        /// <inheritdoc />
        public Cliente? Obtener(int idCliente)
        {
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)
            using var cmd = AyudanteSql.Crear(conn, null,
                @"SELECT id_cliente, identificacion, nombres_apellidos, direccion, telefono, correo, fecha_registro
                  FROM clientes WHERE id_cliente = @id", ("@id", idCliente));
            using var lector = cmd.ExecuteReader();
            if (!lector.Read()) return null;
            return new Cliente
            {
                IdCliente = lector.GetInt32("id_cliente"),
                Identificacion = lector.LeerTexto("identificacion"),
                NombresApellidos = lector.LeerTexto("nombres_apellidos"),
                Direccion = lector.LeerTexto("direccion"),
                Telefono = lector.LeerTexto("telefono"),
                Correo = lector.LeerTexto("correo"),
                FechaRegistro = lector.GetDateTime("fecha_registro")
            };
        }

        /// <inheritdoc />
        public bool Actualizar(Cliente cliente)
        {
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)
            using var cmd = AyudanteSql.Crear(conn, null,
                @"UPDATE clientes SET identificacion = @identificacion, nombres_apellidos = @nombres,
                         direccion = @direccion, telefono = @telefono, correo = @correo
                  WHERE id_cliente = @id",
                ("@identificacion", cliente.Identificacion),
                ("@nombres", cliente.NombresApellidos),
                ("@direccion", cliente.Direccion),
                ("@telefono", cliente.Telefono),
                ("@correo", cliente.Correo),
                ("@id", cliente.IdCliente));
            try
            {
                // MySql.Data devuelve las filas encontradas (no solo las cambiadas): 0 = no existe.
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (MySqlException ex) when (ex.Number == ErrorClaveDuplicada)
            {
                throw new ClienteDuplicadoException(cliente.Identificacion, ex);
            }
        }

        /// <inheritdoc />
        public List<ContratoResumen> ListarContratos(int? idCliente = null)
        {
            var lista = new List<ContratoResumen>();
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)
            using var cmd = AyudanteSql.Crear(conn, null,
                SelectContratos + (idCliente is null ? string.Empty : " WHERE ct.id_cliente = @cliente") + " ORDER BY ct.id_contrato",
                ("@cliente", idCliente));
            using var lector = cmd.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(LeerContrato(lector));
            }
            return lista;
        }

        /// <inheritdoc />
        public ContratoResumen? ObtenerContrato(int idContrato)
        {
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)
            using var cmd = AyudanteSql.Crear(conn, null, SelectContratos + " WHERE ct.id_contrato = @id", ("@id", idContrato));
            using var lector = cmd.ExecuteReader();
            return lector.Read() ? LeerContrato(lector) : null;
        }

        /// <inheritdoc />
        public bool ActualizarContrato(int idContrato, int idPlan, EstadoContrato estado)
        {
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)
            using var tx = conn.BeginTransaction();
            try
            {
                int filas;
                using (var contrato = AyudanteSql.Crear(conn, tx,
                    "UPDATE contratos SET id_plan = @plan, estado_contrato = @estado WHERE id_contrato = @id",
                    ("@plan", idPlan), ("@estado", estado.ATexto()), ("@id", idContrato)))
                {
                    filas = contrato.ExecuteNonQuery();
                }
                if (filas == 0)
                {
                    tx.Rollback();
                    return false;
                }
                // Misma transacción: el servicio nunca queda con un estado distinto del de su contrato.
                using (var servicio = AyudanteSql.Crear(conn, tx,
                    "UPDATE servicios SET estado_servicio = @estado, fecha_actualizacion = @fecha WHERE id_contrato = @id",
                    ("@estado", estado.AEstadoServicio().ATexto()), ("@fecha", DateTime.Today), ("@id", idContrato)))
                {
                    servicio.ExecuteNonQuery();
                }
                tx.Commit();
                return true;
            }
            catch (MySqlException ex) when (ex.Number == ErrorClaveForanea)
            {
                AyudanteSql.Deshacer(tx, ex);
                throw new RegistroNoEncontradoException("el plan", idPlan, ex);
            }
            catch (Exception ex)
            {
                AyudanteSql.Deshacer(tx, ex); // recuperación hacia atrás
                throw;
            }
        }

        private const string SelectContratos =
            @"SELECT ct.id_contrato, ct.codigo_contrato, ct.id_cliente, c.nombres_apellidos, ct.id_plan, p.nombre_plan,
                     p.precio_mensual, ct.fecha_inicio, ct.estado_contrato, s.estado_servicio
              FROM contratos ct
              JOIN clientes c ON c.id_cliente = ct.id_cliente
              JOIN planes p ON p.id_plan = ct.id_plan
              LEFT JOIN servicios s ON s.id_contrato = ct.id_contrato";

        /// <summary>Convierte la fila actual de <see cref="SelectContratos"/> en un <see cref="ContratoResumen"/>.</summary>
        private static ContratoResumen LeerContrato(MySqlDataReader lector)
        {
            string servicio = lector.LeerTexto("estado_servicio");
            return new ContratoResumen
            {
                IdContrato = lector.GetInt32("id_contrato"),
                CodigoContrato = lector.LeerTexto("codigo_contrato"),
                IdCliente = lector.GetInt32("id_cliente"),
                NombreCliente = lector.LeerTexto("nombres_apellidos"),
                IdPlan = lector.GetInt32("id_plan"),
                NombrePlan = lector.LeerTexto("nombre_plan"),
                PrecioMensual = lector.GetDecimal("precio_mensual"),
                FechaInicio = lector.GetDateTime("fecha_inicio"),
                EstadoContrato = TextoBaseDatos.Desde<EstadoContrato>(lector.GetString("estado_contrato")),
                EstadoServicio = servicio.Length == 0 ? null : TextoBaseDatos.Desde<EstadoServicio>(servicio)
            };
        }

        /// <summary>
        /// Consulta común de RF-05 y RF-06. LEFT JOIN: un cliente sin contrato también aparece. Si
        /// <paramref name="patron"/> no es <c>null</c>, filtra por identificación o nombre con LIKE.
        /// </summary>
        private List<ClienteResumen> ConsultarResumen(string? patron)
        {
            var lista = new List<ClienteResumen>();
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)
            // El filtro solo se agrega si hay patrón: «@patron IS NULL OR … LIKE @patron» con NULL provoca en
            // MySQL 8 el error 1267 (mezcla de colaciones entre el parámetro y la columna).
            string filtro = patron is null ? string.Empty
                : "WHERE c.identificacion LIKE @patron OR c.nombres_apellidos LIKE @patron";
            using var cmd = AyudanteSql.Crear(conn, null,
                $@"SELECT c.id_cliente, c.identificacion, c.nombres_apellidos, c.telefono, c.correo,
                          ct.id_contrato, ct.codigo_contrato, p.nombre_plan, ct.estado_contrato
                   FROM clientes c
                   LEFT JOIN contratos ct ON ct.id_cliente = c.id_cliente
                   LEFT JOIN planes p ON p.id_plan = ct.id_plan
                   {filtro}
                   ORDER BY c.id_cliente, ct.id_contrato",
                ("@patron", patron));
            using var lector = cmd.ExecuteReader();

            while (lector.Read())
            {
                int posContrato = lector.GetOrdinal("id_contrato");
                lista.Add(new ClienteResumen
                {
                    IdCliente = lector.GetInt32("id_cliente"),
                    Identificacion = lector.LeerTexto("identificacion"),
                    NombresApellidos = lector.LeerTexto("nombres_apellidos"),
                    Telefono = lector.LeerTexto("telefono"),
                    Correo = lector.LeerTexto("correo"),
                    IdContrato = lector.IsDBNull(posContrato) ? null : lector.GetInt32(posContrato),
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
        /// Paso 2: inserta el contrato con un código temporal único; el definitivo (CTR-AAAA-NNN) se deriva
        /// después del identificador AUTO_INCREMENT con <see cref="AyudanteSql.AsignarCodigo"/>.
        /// </summary>
        private static long InsertarContrato(MySqlConnection conn, MySqlTransaction tx, long idCliente, int idPlan)
        {
            using var cmd = AyudanteSql.Crear(conn, tx,
                @"INSERT INTO contratos (codigo_contrato, id_cliente, id_plan, fecha_inicio, estado_contrato)
                  VALUES (@codigo, @cliente, @plan, @inicio, 'Activo')",
                ("@codigo", AyudanteSql.CodigoTemporal(20)),
                ("@cliente", idCliente),
                ("@plan", idPlan),
                ("@inicio", DateTime.Today));
            cmd.ExecuteNonQuery();
            return cmd.LastInsertedId;
        }

        /// <summary>Paso 3: crea el servicio del contrato (relación 1:1, RN-02), inicialmente Activo.</summary>
        private static long InsertarServicio(MySqlConnection conn, MySqlTransaction tx, long idCliente, long idContrato)
        {
            using var cmd = AyudanteSql.Crear(conn, tx,
                @"INSERT INTO servicios (codigo_servicio, id_cliente, id_contrato, estado_servicio, fecha_actualizacion)
                  VALUES (@codigo, @cliente, @contrato, 'Activo', @fecha)",
                ("@codigo", AyudanteSql.CodigoTemporal()),
                ("@cliente", idCliente),
                ("@contrato", idContrato),
                ("@fecha", DateTime.Today));
            cmd.ExecuteNonQuery();
            return cmd.LastInsertedId;
        }
    }
}
