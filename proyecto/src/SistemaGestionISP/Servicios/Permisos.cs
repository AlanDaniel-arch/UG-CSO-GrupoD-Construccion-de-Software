// Archivo:   Servicios/Permisos.cs
// Propósito: Matriz de permisos por rol del V2 (Tabla 10), aplicada en el servidor (RF-02, RNF-04).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.ComponentModel;
using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Servicios
{
    /// <summary>Módulos funcionales del primer parcial (V2 §4.1).</summary>
    public enum Modulo
    {
        /// <summary>M1 · Clientes y Contratos.</summary>
        [Description("Clientes y Contratos")] Clientes,
        /// <summary>M2 · Planes y Equipos.</summary>
        [Description("Planes y Equipos")] PlanesEquipos,
        /// <summary>M3 · Facturación y Pagos.</summary>
        [Description("Facturación y Pagos")] Facturacion,
        /// <summary>M4 · Servicio y Soporte.</summary>
        [Description("Servicio y Soporte")] Soporte
    }

    /// <summary>
    /// Matriz de permisos por rol (V2 Tabla 10). Es la misma matriz que el prototipo aplica en
    /// <c>auth.js</c> (arreglo USUARIOS: vistas y edita), ahora del lado del servidor.
    /// </summary>
    public static class Permisos
    {
        private static readonly Dictionary<RolUsuario, (Modulo[] Ver, Modulo[] Editar)> Matriz = new()
        {
            [RolUsuario.Administrador] = (Todos(), Todos()),
            [RolUsuario.Gerente] = (Todos(), Array.Empty<Modulo>()),
            [RolUsuario.Secretario] = (new[] { Modulo.Clientes, Modulo.Soporte }, new[] { Modulo.Clientes, Modulo.Soporte }),
            [RolUsuario.Cajero] = (new[] { Modulo.Facturacion }, new[] { Modulo.Facturacion }),
            [RolUsuario.Tecnico] = (new[] { Modulo.PlanesEquipos, Modulo.Soporte }, new[] { Modulo.PlanesEquipos, Modulo.Soporte })
        };

        /// <summary>Indica si el rol puede consultar el módulo.</summary>
        /// <param name="rol">Rol del usuario.</param>
        /// <param name="modulo">Módulo solicitado.</param>
        /// <returns><c>true</c> si está permitido.</returns>
        public static bool PuedeVer(RolUsuario rol, Modulo modulo) => Matriz[rol].Ver.Contains(modulo);

        /// <summary>Indica si el rol puede registrar o modificar datos del módulo.</summary>
        /// <param name="rol">Rol del usuario.</param>
        /// <param name="modulo">Módulo solicitado.</param>
        /// <returns><c>true</c> si está permitido.</returns>
        public static bool PuedeEditar(RolUsuario rol, Modulo modulo) => Matriz[rol].Editar.Contains(modulo);

        /// <summary>Lanza <see cref="AccesoDenegadoException"/> si el usuario no tiene el permiso pedido.</summary>
        /// <param name="usuario">Usuario con sesión iniciada.</param>
        /// <param name="modulo">Módulo solicitado.</param>
        /// <param name="editar"><c>true</c> para operaciones de escritura.</param>
        /// <exception cref="AccesoDenegadoException">Si el rol no tiene el permiso.</exception>
        public static void Exigir(Usuario usuario, Modulo modulo, bool editar)
        {
            ArgumentNullException.ThrowIfNull(usuario);
            bool permitido = editar ? PuedeEditar(usuario.Rol, modulo) : PuedeVer(usuario.Rol, modulo);
            if (!permitido)
            {
                string accion = editar ? "modificar" : "consultar";
                throw new AccesoDenegadoException($"El rol {usuario.Rol.ABaseDeDatos()} no puede {accion} el módulo {modulo.ATexto()}.");
            }
        }

        private static Modulo[] Todos() => Enum.GetValues<Modulo>();
    }
}
