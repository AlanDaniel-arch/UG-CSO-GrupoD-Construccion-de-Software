// Archivo:   Infraestructura/PermisoAttribute.cs
// Propósito: Autorización por rol en el servidor (RNF-04) con la matriz de permisos del V2 (Tabla 10).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SistemaGestionISP.Servicios;

namespace SistemaGestionISP.Web.Infraestructura
{
    /// <summary>
    /// Exige que el rol de la sesión pueda consultar (o, con <see cref="Editar"/>, modificar) un módulo. Equivale
    /// a <c>[Authorize(Roles = …)]</c> del V2 (Tabla 21), pero toma los roles de <see cref="Permisos"/>, la misma
    /// matriz que aplica la consola: la regla vive en un solo lugar. Si el rol no tiene permiso, la respuesta es
    /// 403 (acceso denegado), aunque la petición se haga sin pasar por el menú.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public sealed class PermisoAttribute : Attribute, IAuthorizationFilter
    {
        /// <summary>Crea el requisito para un módulo.</summary>
        /// <param name="modulo">Módulo protegido.</param>
        public PermisoAttribute(Modulo modulo)
        {
            Modulo = modulo;
        }

        /// <summary>Módulo protegido.</summary>
        public Modulo Modulo { get; }

        /// <summary>Si es <c>true</c>, exige permiso de edición; si no, de consulta.</summary>
        public bool Editar { get; set; }

        /// <inheritdoc />
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var usuario = context.HttpContext.User;
            if (usuario.Identity?.IsAuthenticated != true)
            {
                context.Result = new ChallengeResult(); // sin sesión: al inicio de sesión
                return;
            }
            bool permitido = Editar ? usuario.PuedeEditar(Modulo) : usuario.PuedeVer(Modulo);
            if (!permitido)
            {
                context.Result = new ForbidResult(); // con sesión pero sin permiso: 403
            }
        }
    }
}
