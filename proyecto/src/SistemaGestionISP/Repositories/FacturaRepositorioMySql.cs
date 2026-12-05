// Archivo:   Repositories/FacturaRepositorioMySql.cs
// Propósito: Implementación MySQL de la facturación (tablas facturas y pagos), con el pago en una transacción.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using MySql.Data.MySqlClient;
using SistemaGestionISP.Data;
using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>Implementa <see cref="IConsultaFacturas"/> e <see cref="IRegistroFacturas"/> sobre MySQL.</summary>
    public class FacturaRepositorioMySql : IConsultaFacturas, IRegistroFacturas
    {
        private const string SelectFacturas =
            @"SELECT f.id_factura, f.codigo_factura, f.id_cliente, c.nombres_apellidos, f.id_contrato, ct.codigo_contrato,
                     f.fecha_emision, f.fecha_vencimiento, f.valor_total, f.estado_factura
              FROM facturas f
              JOIN clientes c ON c.id_cliente = f.id_cliente
              JOIN contratos ct ON ct.id_contrato = f.id_contrato";

        private readonly IConexionBD db;

        /// <summary>Recibe el proveedor de conexiones por constructor (inyección de dependencias).</summary>
        /// <param name="db">Proveedor de conexiones a la base de datos.</param>
        public FacturaRepositorioMySql(IConexionBD db)
        {
            this.db = db;
        }

        /// <inheritdoc />
        public List<Factura> ListarFacturas(EstadoFactura? estado = null, int? idCliente = null)
        {
            // Solo se agregan los filtros pedidos: «@p IS NULL OR col = @p» con @p = NULL provoca en MySQL 8 el
            // error 1267 (mezcla de colaciones), según la conexión que entregue el pool.
            var condiciones = new List<string>();
            if (estado is not null) condiciones.Add("f.estado_factura = @estado");
            if (idCliente is not null) condiciones.Add("f.id_cliente = @cliente");
            string filtro = condiciones.Count == 0 ? string.Empty : " WHERE " + string.Join(" AND ", condiciones);

            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)
            using var cmd = AyudanteSql.Crear(conn, null,
                SelectFacturas + filtro + " ORDER BY f.fecha_emision, f.id_factura",
                ("@estado", estado?.ATexto()),
                ("@cliente", idCliente));
            return LeerFacturas(cmd);
        }

        /// <inheritdoc />
        public Factura? ObtenerFactura(int idFactura)
        {
            using var conn = db.AbrirConexion();
            using var cmd = AyudanteSql.Crear(conn, null, SelectFacturas + " WHERE f.id_factura = @id", ("@id", idFactura));
            return LeerFacturas(cmd).FirstOrDefault();
        }

        /// <inheritdoc />
        public List<Pago> HistorialPagos()
        {
            var pagos = new List<Pago>();
            using var conn = db.AbrirConexion();
            using var cmd = AyudanteSql.Crear(conn, null,
                @"SELECT p.id_pago, p.codigo_pago, p.id_factura, f.codigo_factura, c.nombres_apellidos,
                         p.fecha_pago, p.valor_pagado, p.metodo_pago
                  FROM pagos p
                  JOIN facturas f ON f.id_factura = p.id_factura
                  JOIN clientes c ON c.id_cliente = p.id_cliente
                  ORDER BY p.fecha_pago DESC, p.id_pago DESC");
            using var lector = cmd.ExecuteReader();
            while (lector.Read())
            {
                pagos.Add(new Pago
                {
                    IdPago = lector.GetInt32("id_pago"),
                    CodigoPago = lector.LeerTexto("codigo_pago"),
                    IdFactura = lector.GetInt32("id_factura"),
                    CodigoFactura = lector.LeerTexto("codigo_factura"),
                    NombreCliente = lector.LeerTexto("nombres_apellidos"),
                    FechaPago = lector.GetDateTime("fecha_pago"),
                    ValorPagado = lector.GetDecimal("valor_pagado"),
                    Metodo = TextoBaseDatos.Desde<MetodoPago>(lector.GetString("metodo_pago"))
                });
            }
            return pagos;
        }

        /// <inheritdoc />
        public string EmitirFactura(Factura factura)
        {
            using var conn = db.AbrirConexion();
            using var tx = conn.BeginTransaction();
            try
            {
                long idFactura;
                // El cliente se deriva del contrato: si el contrato no existe, no se inserta ninguna fila.
                using (var cmd = AyudanteSql.Crear(conn, tx,
                    @"INSERT INTO facturas (codigo_factura, id_cliente, id_contrato, fecha_emision, fecha_vencimiento, valor_total, estado_factura)
                      SELECT @codigo, id_cliente, id_contrato, @emision, @vencimiento, @valor, 'Pendiente'
                      FROM contratos WHERE id_contrato = @contrato",
                    ("@codigo", AyudanteSql.CodigoTemporal(20)),
                    ("@emision", factura.FechaEmision.Date),
                    ("@vencimiento", factura.FechaVencimiento.Date),
                    ("@valor", factura.ValorTotal),
                    ("@contrato", factura.IdContrato)))
                {
                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        throw new RegistroNoEncontradoException("el contrato", factura.IdContrato);
                    }
                    idFactura = cmd.LastInsertedId;
                }

                string codigo = AyudanteSql.AsignarCodigo(conn, tx, FormatoCodigo.Factura, idFactura);
                tx.Commit();
                return codigo;
            }
            catch (Exception ex)
            {
                AyudanteSql.Deshacer(tx, ex);
                throw;
            }
        }

        /// <inheritdoc />
        public string RegistrarPago(int idFactura, DateTime fechaPago, MetodoPago metodo)
        {
            using var conn = db.AbrirConexion();
            using var tx = conn.BeginTransaction();
            try
            {
                // FOR UPDATE bloquea la fila: dos cajeros no pueden pagar la misma factura a la vez (RN-05).
                decimal valor; long idCliente; string estado;
                using (var cmd = AyudanteSql.Crear(conn, tx,
                    "SELECT valor_total, id_cliente, estado_factura FROM facturas WHERE id_factura = @id FOR UPDATE",
                    ("@id", idFactura)))
                using (var lector = cmd.ExecuteReader())
                {
                    if (!lector.Read()) throw new RegistroNoEncontradoException("la factura", idFactura);
                    valor = lector.GetDecimal("valor_total");
                    idCliente = lector.GetInt64("id_cliente");
                    estado = lector.GetString("estado_factura");
                }
                if (TextoBaseDatos.Desde<EstadoFactura>(estado) == EstadoFactura.Pagada)
                {
                    throw new ReglaNegocioException("RN-05", "la factura ya está pagada y no admite un nuevo pago.");
                }

                long idPago;
                // RN-05: el pago es por el valor total. pagos.id_cliente se copia de la factura (dato redundante
                // del olor V2-8: se garantiza su coherencia en lugar de pedirlo al usuario).
                using (var cmd = AyudanteSql.Crear(conn, tx,
                    @"INSERT INTO pagos (codigo_pago, id_factura, id_cliente, fecha_pago, valor_pagado, metodo_pago)
                      VALUES (@codigo, @factura, @cliente, @fecha, @valor, @metodo)",
                    ("@codigo", AyudanteSql.CodigoTemporal(20)),
                    ("@factura", idFactura), ("@cliente", idCliente), ("@fecha", fechaPago.Date),
                    ("@valor", valor), ("@metodo", metodo.ATexto())))
                {
                    cmd.ExecuteNonQuery();
                    idPago = cmd.LastInsertedId;
                }
                using (var cmd = AyudanteSql.Crear(conn, tx,
                    "UPDATE facturas SET estado_factura = 'Pagada' WHERE id_factura = @id", ("@id", idFactura)))
                {
                    cmd.ExecuteNonQuery(); // RF-16
                }

                string codigo = AyudanteSql.AsignarCodigo(conn, tx, FormatoCodigo.Pago, idPago);
                tx.Commit();
                return codigo;
            }
            catch (Exception ex)
            {
                AyudanteSql.Deshacer(tx, ex);
                throw;
            }
        }

        /// <inheritdoc />
        public int MarcarVencidas(DateTime hoy)
        {
            using var conn = db.AbrirConexion();
            using var cmd = AyudanteSql.Crear(conn, null,
                "UPDATE facturas SET estado_factura = 'Vencida' WHERE estado_factura = 'Pendiente' AND fecha_vencimiento < @hoy",
                ("@hoy", hoy.Date));
            return cmd.ExecuteNonQuery();
        }

        private static List<Factura> LeerFacturas(MySqlCommand cmd)
        {
            var facturas = new List<Factura>();
            using var lector = cmd.ExecuteReader();
            while (lector.Read())
            {
                facturas.Add(new Factura
                {
                    IdFactura = lector.GetInt32("id_factura"),
                    CodigoFactura = lector.LeerTexto("codigo_factura"),
                    IdCliente = lector.GetInt32("id_cliente"),
                    NombreCliente = lector.LeerTexto("nombres_apellidos"),
                    IdContrato = lector.GetInt32("id_contrato"),
                    CodigoContrato = lector.LeerTexto("codigo_contrato"),
                    FechaEmision = lector.GetDateTime("fecha_emision"),
                    FechaVencimiento = lector.GetDateTime("fecha_vencimiento"),
                    ValorTotal = lector.GetDecimal("valor_total"),
                    Estado = TextoBaseDatos.Desde<EstadoFactura>(lector.GetString("estado_factura"))
                });
            }
            return facturas;
        }
    }
}
