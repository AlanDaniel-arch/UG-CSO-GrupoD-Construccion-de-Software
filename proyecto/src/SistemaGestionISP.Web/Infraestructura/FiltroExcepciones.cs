// Archivo:   Infraestructura/FiltroExcepciones.cs
// Propósito: Captura global de excepciones en MVC: página amigable, código HTTP adecuado y registro en el log.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Infraestructura;
using SistemaGestionISP.Web.Models;

namespace SistemaGestionISP.Web.Infraestructura
{
    /// <summary>
    /// Último nivel de la captura por niveles en la web (V2 §9.4; misma cadena que <c>MenuConsola</c>): las
    /// excepciones del dominio se traducen a un mensaje para el usuario y a un código HTTP; cualquier otra excepción
    /// muestra un mensaje genérico con un código de referencia, nunca la traza ni detalles internos. Todo queda
    /// registrado en <c>logs/</c> con el usuario, la ruta y la referencia.
    /// </summary>
    public sealed class FiltroExcepciones : IExceptionFilter
    {
        private readonly IRegistroErrores registro;
        private readonly IModelMetadataProvider metadatos;

        /// <summary>Recibe el log y el proveedor de metadatos de las vistas (inyección de dependencias).</summary>
        /// <param name="registro">Registro de errores en archivo.</param>
        /// <param name="metadatos">Metadatos para construir el ViewData de la página de error.</param>
        public FiltroExcepciones(IRegistroErrores registro, IModelMetadataProvider metadatos)
        {
            this.registro = registro;
            this.metadatos = metadatos;
        }

        /// <inheritdoc />
        public void OnException(ExceptionContext context)
        {
            var http = context.HttpContext;
            string referencia = http.TraceIdentifier;
            string contexto = $"{http.Request.Method} {http.Request.Path} · usuario {http.User.Identity?.Name ?? "anónimo"} · ref {referencia}";
            var (codigo, titulo, mensaje) = Traducir(context.Exception);

            if (codigo >= 500)
                registro.Error($"Error en la web ({codigo}) · {contexto}", context.Exception);
            else
                registro.Advertencia($"Operación rechazada ({codigo}) · {contexto}", context.Exception);

            var modelo = new ErrorViewModel { CodigoEstado = codigo, Titulo = titulo, Mensaje = mensaje, Referencia = referencia };
            context.Result = new ViewResult
            {
                ViewName = "~/Views/Shared/Error.cshtml",
                StatusCode = codigo,
                ViewData = new ViewDataDictionary<ErrorViewModel>(metadatos, context.ModelState) { Model = modelo }
            };
            context.ExceptionHandled = true;
        }

        /// <summary>
        /// Captura por niveles: de lo más específico a lo más general. Los mensajes de las excepciones del dominio
        /// están escritos para el usuario; los de las demás excepciones no se muestran.
        /// </summary>
        /// <param name="ex">Excepción no controlada por el controlador.</param>
        /// <returns>Código HTTP, título y mensaje visibles.</returns>
        public static (int Codigo, string Titulo, string Mensaje) Traducir(Exception ex) => ex switch
        {
            AccesoDenegadoException e => (StatusCodes.Status403Forbidden, "Acceso denegado", e.Message),
            RegistroNoEncontradoException e => (StatusCodes.Status404NotFound, "No encontrado", e.Message),
            ConexionBDException => (StatusCodes.Status503ServiceUnavailable, "Base de datos no disponible",
                "No se pudo conectar con la base de datos después de varios intentos. Intente de nuevo en unos minutos; si el problema continúa, avise al Administrador."),
            ValidacionException or ReglaNegocioException or RegistroDuplicadoException or ClienteDuplicadoException
                => (StatusCodes.Status400BadRequest, "No se pudo completar la operación", ex.Message),
            IspException e => (StatusCodes.Status400BadRequest, "No se pudo completar la operación", e.Message),
            _ => (StatusCodes.Status500InternalServerError, "Error inesperado",
                "Ocurrió un error inesperado y la operación no se completó. El detalle quedó registrado; indique al Administrador el código de referencia.")
        };
    }
}
