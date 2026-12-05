// Archivo:   Infraestructura/SesionUsuario.cs
// Propósito: Convierte la cuenta autenticada en claims de la cookie y de vuelta, y consulta los permisos del rol.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using SistemaGestionISP.Models;
using SistemaGestionISP.Servicios;

namespace SistemaGestionISP.Web.Infraestructura
{
    /// <summary>
    /// Puente entre la sesión web (claims de la cookie) y el modelo del dominio (<see cref="Usuario"/>). El rol se
    /// guarda con el nombre del enum (<c>Tecnico</c>), que es el que usan <c>[Authorize(Roles = …)]</c> y
    /// <see cref="Permisos"/>; en pantalla se muestra el texto de la base («Técnico»).
    /// </summary>
    public static class SesionUsuario
    {
        private const string ClaimNombreCompleto = "nombre_completo";

        /// <summary>Crea la identidad de la cookie a partir de la cuenta autenticada por <see cref="AuthService"/>.</summary>
        /// <param name="usuario">Cuenta autenticada.</param>
        /// <returns>Principal con id, usuario, nombre y rol.</returns>
        public static ClaimsPrincipal CrearPrincipal(Usuario usuario)
        {
            ArgumentNullException.ThrowIfNull(usuario);
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString(System.Globalization.CultureInfo.InvariantCulture)),
                new(ClaimTypes.Name, usuario.NombreUsuario),
                new(ClaimNombreCompleto, usuario.NombreCompleto),
                new(ClaimTypes.Role, usuario.Rol.ToString())
            };
            return new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        }

        /// <summary>Rol del usuario de la sesión o <c>null</c> si no hay sesión o el claim no es válido.</summary>
        /// <param name="principal">Usuario de la petición.</param>
        /// <returns>El rol.</returns>
        public static RolUsuario? Rol(this ClaimsPrincipal principal)
        {
            string? valor = principal?.FindFirstValue(ClaimTypes.Role);
            return Enum.TryParse(valor, out RolUsuario rol) && Enum.IsDefined(rol) ? rol : null;
        }

        /// <summary>Reconstruye la cuenta de la sesión para pasarla a los servicios que autorizan (RNF-04).</summary>
        /// <param name="principal">Usuario de la petición.</param>
        /// <returns>La cuenta (sin hash ni contadores).</returns>
        /// <exception cref="InvalidOperationException">Si no hay una sesión válida.</exception>
        public static Usuario AUsuario(this ClaimsPrincipal principal)
        {
            var rol = principal.Rol() ?? throw new InvalidOperationException("No hay una sesión válida.");
            return new Usuario
            {
                IdUsuario = int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out int id) ? id : 0,
                NombreUsuario = principal.Identity?.Name ?? string.Empty,
                NombreCompleto = principal.FindFirstValue(ClaimNombreCompleto) ?? string.Empty,
                Rol = rol
            };
        }

        /// <summary>Nombre completo para mostrar en la barra superior.</summary>
        /// <param name="principal">Usuario de la petición.</param>
        /// <returns>Nombre completo o, si falta, el nombre de usuario.</returns>
        public static string NombreParaMostrar(this ClaimsPrincipal principal) =>
            principal.FindFirstValue(ClaimNombreCompleto) is { Length: > 0 } nombre ? nombre : principal.Identity?.Name ?? string.Empty;

        /// <summary>Indica si el rol de la sesión puede consultar el módulo (matriz del V2, Tabla 10).</summary>
        /// <param name="principal">Usuario de la petición.</param>
        /// <param name="modulo">Módulo.</param>
        /// <returns><c>true</c> si puede verlo.</returns>
        public static bool PuedeVer(this ClaimsPrincipal principal, Modulo modulo) =>
            principal.Rol() is { } rol && Permisos.PuedeVer(rol, modulo);

        /// <summary>Indica si el rol de la sesión puede registrar o modificar en el módulo.</summary>
        /// <param name="principal">Usuario de la petición.</param>
        /// <param name="modulo">Módulo.</param>
        /// <returns><c>true</c> si puede editarlo.</returns>
        public static bool PuedeEditar(this ClaimsPrincipal principal, Modulo modulo) =>
            principal.Rol() is { } rol && Permisos.PuedeEditar(rol, modulo);
    }
}
