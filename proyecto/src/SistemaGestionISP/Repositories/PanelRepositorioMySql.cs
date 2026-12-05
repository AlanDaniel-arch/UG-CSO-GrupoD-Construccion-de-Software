// Archivo:   Repositories/PanelRepositorioMySql.cs
// Propósito: Implementación MySQL de los indicadores del panel general (RF-24).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Data;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>Implementación MySQL de <see cref="IPanelRepositorio"/>: una sola consulta con subconsultas de agregación.</summary>
    public class PanelRepositorioMySql : IPanelRepositorio
    {
        private readonly IConexionBD db;

        /// <summary>Recibe el proveedor de conexiones por constructor (inyección de dependencias).</summary>
        /// <param name="db">Proveedor de conexiones a la base de datos.</param>
        public PanelRepositorioMySql(IConexionBD db)
        {
            this.db = db;
        }

        /// <inheritdoc />
        public IndicadoresNegocio ObtenerIndicadores()
        {
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)
            // Una sola ida a la base; COALESCE convierte en 0 las sumas de tablas vacías.
            using var cmd = AyudanteSql.Crear(conn, null,
                @"SELECT
                    (SELECT COUNT(*) FROM clientes) AS clientes,
                    (SELECT COUNT(DISTINCT id_cliente) FROM contratos WHERE estado_contrato = 'Activo') AS activos,
                    (SELECT COUNT(*) FROM servicios WHERE estado_servicio = 'Suspendido') AS suspendidos,
                    (SELECT COALESCE(SUM(valor_pagado), 0) FROM pagos) AS recaudacion,
                    (SELECT COALESCE(SUM(valor_total), 0) FROM facturas WHERE estado_factura IN ('Pendiente', 'Vencida')) AS por_cobrar,
                    (SELECT COUNT(*) FROM facturas WHERE estado_factura = 'Vencida') AS vencidas,
                    (SELECT COUNT(*) FROM soporte_tecnico WHERE estado_solicitud <> 'Resuelto') AS soporte,
                    (SELECT COUNT(*) FROM planes WHERE estado = 'Activo') AS planes");
            using var lector = cmd.ExecuteReader();
            lector.Read(); // una consulta de solo subconsultas siempre devuelve exactamente una fila
            return new IndicadoresNegocio
            {
                ClientesRegistrados = Convert.ToInt32(lector["clientes"]),
                ClientesActivos = Convert.ToInt32(lector["activos"]),
                ServiciosSuspendidos = Convert.ToInt32(lector["suspendidos"]),
                Recaudacion = Convert.ToDecimal(lector["recaudacion"]),
                ValoresPorCobrar = Convert.ToDecimal(lector["por_cobrar"]),
                FacturasVencidas = Convert.ToInt32(lector["vencidas"]),
                SoporteAbierto = Convert.ToInt32(lector["soporte"]),
                PlanesActivos = Convert.ToInt32(lector["planes"])
            };
        }
    }
}
