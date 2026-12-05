// Archivo:   Infraestructura/Navegacion.cs
// Propósito: Menú de la aplicación: un solo lugar con las páginas de cada módulo, filtradas por el rol (RF-02).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Security.Claims;
using SistemaGestionISP.Servicios;

namespace SistemaGestionISP.Web.Infraestructura
{
    /// <summary>Una entrada del menú: módulo al que pertenece, texto y controlador.</summary>
    /// <param name="Modulo">Módulo del V2 §4.1 o <c>null</c> si es visible para todos los roles.</param>
    /// <param name="Texto">Texto del enlace.</param>
    /// <param name="Controlador">Controlador MVC de destino (acción Index).</param>
    /// <param name="Descripcion">Descripción corta para la página de inicio.</param>
    public sealed record EntradaMenu(Modulo? Modulo, string Texto, string Controlador, string Descripcion);

    /// <summary>
    /// Menú principal (RF-02: «mostrar únicamente los módulos autorizados para el rol»). La barra superior y la
    /// página de inicio se construyen desde aquí, con la misma matriz de permisos que protege los controladores.
    /// </summary>
    public static class Navegacion
    {
        /// <summary>Todas las entradas, en el orden del V2 (M1 → M4).</summary>
        public static IReadOnlyList<EntradaMenu> Entradas { get; } = new List<EntradaMenu>();

        /// <summary>Entradas que el usuario de la sesión puede ver.</summary>
        /// <param name="usuario">Usuario de la petición.</param>
        /// <returns>Entradas permitidas.</returns>
        public static IEnumerable<EntradaMenu> Visibles(ClaimsPrincipal usuario) =>
            Entradas.Where(e => e.Modulo is null || usuario.PuedeVer(e.Modulo.Value));
    }
}
