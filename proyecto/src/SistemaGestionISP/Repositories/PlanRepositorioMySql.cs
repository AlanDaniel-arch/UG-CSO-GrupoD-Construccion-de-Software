// Archivo:   Repositories/PlanRepositorioMySql.cs
// Propósito: Implementación MySQL del repositorio de planes: consulta, alta y edición (RF-09, RF-10).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaGestionISP.Data;
using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>Implementación MySQL de <see cref="IPlanRepositorio"/> (tabla planes).</summary>
    public class PlanRepositorioMySql : IPlanRepositorio
    {
        private readonly IConexionBD db;

        /// <summary>Recibe el proveedor de conexiones por constructor (inyección de dependencias).</summary>
        /// <param name="db">Proveedor de conexiones a la base de datos.</param>
        public PlanRepositorioMySql(IConexionBD db)
        {
            this.db = db;
        }

        private const int ErrorClaveDuplicada = 1062;   // ER_DUP_ENTRY

        private const string SelectPlanes =
            "SELECT id_plan, codigo_plan, nombre_plan, velocidad, precio_mensual, descripcion, estado FROM planes";

        /// <inheritdoc />
        public List<PlanInternet> Listar()
        {
            var planes = new List<PlanInternet>();
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)

            using var cmd = AyudanteSql.Crear(conn, null, SelectPlanes + " ORDER BY id_plan");
            using var lector = cmd.ExecuteReader();

            while (lector.Read())
            {
                planes.Add(Leer(lector));
            }
            return planes;
        }

        /// <inheritdoc />
        public PlanInternet? Obtener(int idPlan)
        {
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)
            using var cmd = AyudanteSql.Crear(conn, null, SelectPlanes + " WHERE id_plan = @id", ("@id", idPlan));
            using var lector = cmd.ExecuteReader();
            return lector.Read() ? Leer(lector) : null;
        }

        /// <inheritdoc />
        public int Registrar(PlanInternet plan)
        {
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)
            using var cmd = AyudanteSql.Crear(conn, null,
                @"INSERT INTO planes (codigo_plan, nombre_plan, velocidad, precio_mensual, descripcion, estado)
                  VALUES (@codigo, @nombre, @velocidad, @precio, @descripcion, @estado)",
                ("@codigo", plan.CodigoPlan),
                ("@nombre", plan.NombrePlan),
                ("@velocidad", plan.Velocidad),
                ("@precio", plan.PrecioMensual),
                ("@descripcion", plan.Descripcion),
                ("@estado", plan.Estado.ATexto()));
            try
            {
                cmd.ExecuteNonQuery();
                return (int)cmd.LastInsertedId;
            }
            catch (MySqlException ex) when (ex.Number == ErrorClaveDuplicada)
            {
                throw new RegistroDuplicadoException("código de plan", plan.CodigoPlan, ex);
            }
        }

        /// <inheritdoc />
        public bool Actualizar(PlanInternet plan)
        {
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)
            using var cmd = AyudanteSql.Crear(conn, null,
                @"UPDATE planes SET nombre_plan = @nombre, velocidad = @velocidad, precio_mensual = @precio,
                         descripcion = @descripcion, estado = @estado
                  WHERE id_plan = @id",
                ("@nombre", plan.NombrePlan),
                ("@velocidad", plan.Velocidad),
                ("@precio", plan.PrecioMensual),
                ("@descripcion", plan.Descripcion),
                ("@estado", plan.Estado.ATexto()),
                ("@id", plan.IdPlan));
            return cmd.ExecuteNonQuery() > 0; // filas encontradas (MySql.Data): 0 = no existe
        }

        /// <summary>Convierte la fila actual en un <see cref="PlanInternet"/>.</summary>
        private static PlanInternet Leer(MySqlDataReader lector) => new()
        {
            IdPlan = lector.GetInt32("id_plan"),
            CodigoPlan = lector.LeerTexto("codigo_plan"),
            NombrePlan = lector.LeerTexto("nombre_plan"),
            Velocidad = lector.LeerTexto("velocidad"),
            PrecioMensual = lector.GetDecimal("precio_mensual"),
            Descripcion = lector.LeerTexto("descripcion"),
            Estado = TextoBaseDatos.Desde<EstadoPlan>(lector.GetString("estado"))
        };
    }
}
