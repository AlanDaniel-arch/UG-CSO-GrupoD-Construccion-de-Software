// Archivo:   Repositories/ServicioRepositorioMySql.cs
// Propósito: Implementación MySQL del repositorio de servicios: consulta y cambio de estado con RN-07.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaGestionISP.Data;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>Implementación MySQL de <see cref="IServicioRepositorio"/> (tablas servicios y contratos).</summary>
    public class ServicioRepositorioMySql : IServicioRepositorio
    {
        private readonly IConexionBD db;

        /// <summary>Recibe el proveedor de conexiones por constructor (inyección de dependencias).</summary>
        /// <param name="db">Proveedor de conexiones a la base de datos.</param>
        public ServicioRepositorioMySql(IConexionBD db)
        {
            this.db = db;
        }

        /// <inheritdoc />
        public List<ServicioResumen> Listar()
        {
            var lista = new List<ServicioResumen>();
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)

            using var cmd = AyudanteSql.Crear(conn, null,
                @"SELECT s.id_servicio, s.codigo_servicio, c.nombres_apellidos, s.id_contrato, ct.codigo_contrato,
                         s.estado_servicio, s.fecha_actualizacion
                  FROM servicios s
                  JOIN clientes c ON c.id_cliente = s.id_cliente
                  JOIN contratos ct ON ct.id_contrato = s.id_contrato
                  ORDER BY s.id_servicio");
            using var lector = cmd.ExecuteReader();

            while (lector.Read())
            {
                lista.Add(new ServicioResumen
                {
                    IdServicio = lector.GetInt32("id_servicio"),
                    CodigoServicio = lector.LeerTexto("codigo_servicio"),
                    NombreCliente = lector.LeerTexto("nombres_apellidos"),
                    IdContrato = lector.GetInt32("id_contrato"),
                    CodigoContrato = lector.LeerTexto("codigo_contrato"),
                    EstadoServicio = Enum.Parse<EstadoServicio>(lector.GetString("estado_servicio")),
                    FechaActualizacion = lector.GetDateTime("fecha_actualizacion")
                });
            }
            return lista;
        }

        /// <inheritdoc />
        public bool CambiarEstado(int idServicio, EstadoServicio nuevoEstado)
        {
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)
            using var tx = conn.BeginTransaction();
            try
            {
                int filas;
                using (var cmd = AyudanteSql.Crear(conn, tx,
                    "UPDATE servicios SET estado_servicio = @estado, fecha_actualizacion = CURDATE() WHERE id_servicio = @id",
                    ("@estado", nuevoEstado.ToString()),
                    ("@id", idServicio)))
                {
                    filas = cmd.ExecuteNonQuery();
                }
                if (filas == 0)
                {
                    tx.Rollback();
                    return false; // no existe el servicio: no hay nada que confirmar
                }

                // RN-07: el contrato de este servicio queda en el estado que corresponde.
                using (var cmd = AyudanteSql.Crear(conn, tx,
                    @"UPDATE contratos SET estado_contrato = @estadoContrato
                      WHERE id_contrato = (SELECT id_contrato FROM servicios WHERE id_servicio = @id)",
                    ("@estadoContrato", nuevoEstado.AEstadoContrato().ToString()),
                    ("@id", idServicio)))
                {
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
                return true;
            }
            catch (Exception ex)
            {
                // Si falla la sincronización del contrato (RN-07) tampoco queda cambiado el servicio.
                AyudanteSql.Deshacer(tx, ex);
                throw;
            }
        }
    }
}
