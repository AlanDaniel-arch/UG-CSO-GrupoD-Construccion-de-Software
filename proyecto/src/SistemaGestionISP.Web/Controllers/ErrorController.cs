// Archivo:   Controllers/ErrorController.cs
// Propósito: Páginas de error amigables para códigos HTTP (404, 403…) y excepciones fuera de MVC (500).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SistemaGestionISP.Infraestructura;
using SistemaGestionISP.Web.Models;

namespace SistemaGestionISP.Web.Controllers
{
    /// <summary>
    /// Destino de <c>UseStatusCodePagesWithReExecute</c> y <c>UseExceptionHandler</c>. Es anónimo (también lo ve
    /// quien no inició sesión) y no valida el token anti-CSRF porque se vuelve a ejecutar con el método original.
    /// </summary>
    [AllowAnonymous]
    [IgnoreAntiforgeryToken]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ErrorController : Controller
    {
        private readonly IRegistroErrores registro;

        /// <summary>Recibe el registro de errores (inyección de dependencias).</summary>
        /// <param name="registro">Registro de errores.</param>
        public ErrorController(IRegistroErrores registro)
        {
            this.registro = registro;
        }

        /// <summary>Muestra la página para el código HTTP indicado.</summary>
        /// <param name="codigo">Código HTTP (404, 403, 500…).</param>
        /// <returns>Página de error con ese código.</returns>
        [Route("Error/{codigo:int}")]
        public IActionResult Index(int codigo)
        {
            var excepcion = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            if (excepcion?.Error is not null)
            {
                // Excepción que escapó del filtro de MVC (por ejemplo, en un middleware): se registra aquí.
                registro.Error($"Error fuera de MVC en {excepcion.Path} · ref {HttpContext.TraceIdentifier}", excepcion.Error);
                codigo = StatusCodes.Status500InternalServerError;
            }

            var (titulo, mensaje) = codigo switch
            {
                StatusCodes.Status404NotFound => ("Página no encontrada", "La dirección no existe o el registro ya no está disponible."),
                StatusCodes.Status403Forbidden => ("Acceso denegado", "Su rol no tiene permiso para abrir esta página."),
                StatusCodes.Status400BadRequest => ("Solicitud no válida", "La solicitud no se pudo procesar. Vuelva a intentarlo desde el formulario."),
                _ => ("Error inesperado", "Ocurrió un error inesperado. El detalle quedó registrado; indique al Administrador el código de referencia.")
            };
            Response.StatusCode = codigo;
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel
            {
                CodigoEstado = codigo,
                Titulo = titulo,
                Mensaje = mensaje,
                Referencia = HttpContext.TraceIdentifier
            });
        }
    }
}
