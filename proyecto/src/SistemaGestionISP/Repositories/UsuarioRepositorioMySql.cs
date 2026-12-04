// Archivo:   Repositories/UsuarioRepositorioMySql.cs
// Propósito: Implementación MySQL del repositorio de usuarios (tabla usuarios con las columnas del CC-01).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Data;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>Implementación MySQL de <see cref="IUsuarioRepositorio"/>.</summary>
    public class UsuarioRepositorioMySql : IUsuarioRepositorio
    {
        private readonly IConexionBD db;

        /// <summary>Recibe el proveedor de conexiones por constructor (inyección de dependencias).</summary>
        /// <param name="db">Proveedor de conexiones a la base de datos.</param>
        public UsuarioRepositorioMySql(IConexionBD db)
        {
            this.db = db;
        }

        /// <inheritdoc />
        public Usuario? BuscarPorNombre(string usuario)
        {
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)
            using var cmd = AyudanteSql.Crear(conn, null,
                @"SELECT id_usuario, usuario, nombre_completo, correo, clave_hash, rol, estado,
                         intentos_fallidos, bloqueada
                  FROM usuarios WHERE usuario = @usuario",
                ("@usuario", usuario));
            using var lector = cmd.ExecuteReader();

            if (!lector.Read())
            {
                return null;
            }

            return new Usuario
            {
                IdUsuario = lector.GetInt32("id_usuario"),
                NombreUsuario = lector.LeerTexto("usuario"),
                NombreCompleto = lector.LeerTexto("nombre_completo"),
                Correo = lector.LeerTexto("correo"),
                ClaveHash = lector.LeerTexto("clave_hash"),
                Rol = RolUsuarioTexto.DesdeBaseDeDatos(lector.LeerTexto("rol")),
                Activo = lector.LeerTexto("estado") == "Activo",
                IntentosFallidos = lector.GetInt32("intentos_fallidos"),
                Bloqueada = lector.GetBoolean("bloqueada")
            };
        }

        /// <inheritdoc />
        public void Actualizar(Usuario usuario)
        {
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)
            using var cmd = AyudanteSql.Crear(conn, null,
                "UPDATE usuarios SET intentos_fallidos = @intentos, bloqueada = @bloqueada WHERE id_usuario = @id",
                ("@intentos", usuario.IntentosFallidos),
                ("@bloqueada", usuario.Bloqueada),
                ("@id", usuario.IdUsuario));
            cmd.ExecuteNonQuery();
        }
    }
}
