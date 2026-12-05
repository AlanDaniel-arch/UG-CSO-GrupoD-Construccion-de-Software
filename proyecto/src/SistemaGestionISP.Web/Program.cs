// Archivo:   Program.cs
// Propósito: Punto de entrada de la aplicación web: configura servicios, seguridad, manejo de errores y rutas.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.Extensions.WebEncoders;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using SistemaGestionISP.Web.Infraestructura;

namespace SistemaGestionISP.Web
{
    /// <summary>
    /// Aplicación ASP.NET Core MVC (V2 §6.2). Es la raíz de composición: el contenedor de inyección de
    /// dependencias entrega a los controladores los mismos servicios que usa la consola (V2 §7.2 «D»).
    /// </summary>
    public partial class Program
    {
        /// <summary>Arranca el servidor web.</summary>
        /// <param name="args">Argumentos de la línea de comandos.</param>
        public static void Main(string[] args)
        {
            Construir(args).Run();
        }

        /// <summary>
        /// Crea la aplicación con su configuración. Está separado de <see cref="Main"/> para que las pruebas
        /// (<c>WebApplicationFactory</c>) arranquen exactamente la misma aplicación.
        /// </summary>
        /// <param name="args">Argumentos de la línea de comandos.</param>
        /// <returns>La aplicación lista para ejecutarse.</returns>
        public static WebApplication Construir(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Capas de negocio y datos del proyecto SistemaGestionISP (la conexión sale de ISP_DB_CONNECTION).
            builder.Services.AgregarIspManager(builder.Environment.ContentRootPath);

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(opciones =>
                {
                    opciones.LoginPath = "/Cuenta/Login";
                    opciones.LogoutPath = "/Cuenta/Logout";
                    opciones.AccessDeniedPath = "/Cuenta/AccesoDenegado";
                    opciones.ExpireTimeSpan = TimeSpan.FromMinutes(30);
                    opciones.SlidingExpiration = true;
                    opciones.Cookie.Name = "IspManager.Sesion";
                    opciones.Cookie.HttpOnly = true;                       // el JavaScript no puede leerla (XSS)
                    opciones.Cookie.SameSite = SameSiteMode.Strict;        // no viaja en peticiones de otros sitios (CSRF)
                    opciones.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                });

            // Por defecto toda página exige sesión (las públicas se marcan con [AllowAnonymous]).
            builder.Services.AddAuthorization(opciones =>
            {
                opciones.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
            });

            builder.Services.AddControllersWithViews(opciones =>
            {
                opciones.Filters.Add(new AuthorizeFilter());
                opciones.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()); // anti-CSRF en todo POST
                opciones.Filters.Add<FiltroExcepciones>();                          // tolerancia a fallos por niveles
            });
            // Razor escapa igual todo lo que imprime (protección XSS), pero deja las tildes y la ñ legibles en el HTML.
            builder.Services.Configure<WebEncoderOptions>(o => o.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));
            builder.Services.AddAntiforgery(opciones =>
            {
                opciones.Cookie.Name = "IspManager.Antiforgery";
                opciones.Cookie.SameSite = SameSiteMode.Strict;
            });

            var app = builder.Build();

            // Último nivel de captura: fuera de MVC (o si el filtro falla) se muestra la página amigable y se registra.
            app.UseExceptionHandler("/Error/500");
            app.UseStatusCodePagesWithReExecute("/Error/{0}");
            app.Use(async (contexto, siguiente) =>
            {
                // Cabeceras de seguridad básicas para todas las respuestas.
                contexto.Response.Headers["X-Content-Type-Options"] = "nosniff";
                contexto.Response.Headers["X-Frame-Options"] = "DENY";
                contexto.Response.Headers["Referrer-Policy"] = "same-origin";
                await siguiente();
            });

            // Una sola cultura (es-EC con punto decimal): «49.99» siempre se lee igual, en cualquier servidor.
            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture(Opciones.Cultura),
                SupportedCultures = new[] { Opciones.Cultura },
                SupportedUICultures = new[] { Opciones.Cultura },
                RequestCultureProviders = new List<IRequestCultureProvider>()
            });
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(name: "default", pattern: "{controller=Inicio}/{action=Index}/{id?}");
            return app;
        }
    }
}
