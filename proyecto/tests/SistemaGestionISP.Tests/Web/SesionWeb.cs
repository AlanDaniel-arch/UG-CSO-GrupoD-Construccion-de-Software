// Archivo:   Web/SesionWeb.cs
// Propósito: Cliente HTTP de prueba que navega como un usuario: guarda la cookie y envía el token anti-CSRF.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SistemaGestionISP.Tests.Web
{
    /// <summary>
    /// Navegador de prueba: no sigue las redirecciones (para poder comprobarlas), conserva las cookies y, antes de
    /// cada envío de formulario, lee el token anti-CSRF de la página del formulario, como haría el navegador.
    /// </summary>
    public sealed class SesionWeb : IDisposable
    {
        private static readonly Regex Token = new("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"",
            RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

        /// <summary>Cliente HTTP subyacente.</summary>
        public HttpClient Http { get; }

        /// <summary>Crea la sesión sobre la aplicación de la fábrica.</summary>
        /// <param name="fabrica">Fábrica de la aplicación.</param>
        public SesionWeb(WebApplicationFactory<SistemaGestionISP.Web.Program> fabrica)
        {
            Http = fabrica.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = true });
        }

        /// <summary>Hace GET y devuelve la respuesta.</summary>
        /// <param name="url">Ruta relativa.</param>
        /// <returns>La respuesta.</returns>
        public Task<HttpResponseMessage> Get(string url) => Http.GetAsync(url);

        /// <summary>Hace GET y devuelve el HTML (falla si la respuesta no es 200).</summary>
        /// <param name="url">Ruta relativa.</param>
        /// <returns>El HTML de la página.</returns>
        public async Task<string> Html(string url)
        {
            var respuesta = await Http.GetAsync(url);
            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            return await respuesta.Content.ReadAsStringAsync();
        }

        /// <summary>Envía un formulario con el token anti-CSRF leído de <paramref name="paginaFormulario"/>.</summary>
        /// <param name="paginaFormulario">Página que contiene el formulario (de ahí se toma el token).</param>
        /// <param name="accion">Ruta a la que se envía el formulario.</param>
        /// <param name="campos">Campos del formulario.</param>
        /// <returns>La respuesta.</returns>
        public async Task<HttpResponseMessage> Enviar(string paginaFormulario, string accion, IDictionary<string, string> campos)
        {
            string html = await Html(paginaFormulario);
            var datos = new Dictionary<string, string>(campos)
            {
                ["__RequestVerificationToken"] = WebUtility.HtmlDecode(Token.Match(html).Groups[1].Value)
            };
            return await Http.PostAsync(accion, new FormUrlEncodedContent(datos));
        }

        /// <summary>Inicia sesión desde la página de ingreso.</summary>
        /// <param name="usuario">Usuario.</param>
        /// <param name="clave">Contraseña.</param>
        /// <returns>La respuesta del envío (302 si el ingreso es correcto).</returns>
        public Task<HttpResponseMessage> IniciarSesion(string usuario, string clave = FabricaWeb.Clave) =>
            Enviar("/Cuenta/Login", "/Cuenta/Login", new Dictionary<string, string> { ["Usuario"] = usuario, ["Clave"] = clave });

        /// <summary>Inicia sesión y comprueba que fue correcto.</summary>
        /// <param name="usuario">Usuario.</param>
        /// <returns>Tarea.</returns>
        public async Task Ingresar(string usuario)
        {
            var respuesta = await IniciarSesion(usuario);
            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
        }

        /// <inheritdoc />
        public void Dispose() => Http.Dispose();
    }
}
