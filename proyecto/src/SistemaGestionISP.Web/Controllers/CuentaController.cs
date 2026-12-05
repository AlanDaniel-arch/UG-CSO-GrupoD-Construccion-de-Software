// Archivo:   Controllers/CuentaController.cs
// Propósito: Inicio y cierre de sesión (RF-01, RF-03), bloqueo tras 3 intentos (RNF-05) y desbloqueo por el Administrador.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Infraestructura;
using SistemaGestionISP.Models;
using SistemaGestionISP.Servicios;
using SistemaGestionISP.Web.Infraestructura;
using SistemaGestionISP.Web.Models;

namespace SistemaGestionISP.Web.Controllers
{
    /// <summary>
    /// Controlador de acceso (V2 Tabla 21: <c>auth.js</c> → <c>AuthController</c>). Delega la autenticación en
    /// <see cref="AuthService"/>, que crea y lanza las excepciones del dominio, y aquí cada una se traduce a un
    /// mensaje (V2 §9.3: «la capa de presentación decide qué mostrar»).
    /// </summary>
    public class CuentaController : Controller
    {
        /// <summary>
        /// Mismo mensaje para usuario inexistente y contraseña incorrecta: no revela qué cuentas existen
        /// (decisión de seguridad del V2 §9.3). La excepción exacta sí queda en el log.
        /// </summary>
        public const string MensajeCredenciales = "Usuario o contraseña incorrectos.";

        /// <summary>Mensaje de la cuenta bloqueada: el bloqueo sí se informa, para que el usuario pida ayuda.</summary>
        public const string MensajeBloqueo = "La cuenta está bloqueada por 3 intentos fallidos. Solicite el desbloqueo al Administrador.";

        private readonly AuthService auth;
        private readonly IRegistroErrores registro;

        /// <summary>Recibe sus dependencias por constructor (inyección de dependencias).</summary>
        /// <param name="auth">Servicio de autenticación.</param>
        /// <param name="registro">Registro de errores.</param>
        public CuentaController(AuthService auth, IRegistroErrores registro)
        {
            this.auth = auth;
            this.registro = registro;
        }

        /// <summary>Muestra el formulario de ingreso.</summary>
        /// <param name="returnUrl">Página a la que volver después de ingresar.</param>
        /// <returns>La vista de ingreso o, si ya hay sesión, el inicio.</returns>
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Inicio");
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        /// <summary>RF-01: autentica, crea la cookie de sesión y traduce cada excepción del dominio a un mensaje.</summary>
        /// <param name="modelo">Usuario y contraseña.</param>
        /// <param name="returnUrl">Página a la que volver (solo direcciones locales).</param>
        /// <returns>Redirección si el ingreso es correcto; si no, el formulario con el mensaje.</returns>
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel modelo, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid) return View(modelo); // validación en el servidor (además de la del navegador)

            try
            {
                var usuario = auth.Autenticar(modelo.Usuario, modelo.Clave);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, SesionUsuario.CrearPrincipal(usuario));
                registro.Informacion($"Inicio de sesión web: {usuario.NombreUsuario} ({usuario.Rol.ABaseDeDatos()})");
                // Solo direcciones locales: evita usar el inicio de sesión como redirector abierto.
                return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl!) : RedirectToAction("Index", "Inicio");
            }
            catch (UsuarioNoExistenteException ex)
            {
                registro.Advertencia("Inicio de sesión web rechazado", ex);
                ModelState.AddModelError(string.Empty, MensajeCredenciales);
            }
            catch (ContrasenaIncorrectaException ex)
            {
                registro.Advertencia($"Inicio de sesión web rechazado ({ex.IntentosRestantes} intento(s) restante(s))", ex);
                ModelState.AddModelError(string.Empty, MensajeCredenciales);
            }
            catch (CuentaBloqueadaException ex)
            {
                registro.Advertencia("Inicio de sesión web rechazado: cuenta bloqueada", ex);
                ModelState.AddModelError(string.Empty, MensajeBloqueo);
            }
            catch (AccesoDenegadoException ex)
            {
                registro.Advertencia("Inicio de sesión web rechazado: cuenta desactivada", ex);
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            modelo.Clave = string.Empty; // la contraseña no se devuelve a la vista
            return View(modelo);
        }

        /// <summary>RF-03: cierra la sesión y vuelve a la pantalla de ingreso.</summary>
        /// <returns>Redirección al ingreso.</returns>
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            registro.Informacion($"Cierre de sesión web: {User.Identity?.Name}");
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        /// <summary>Página de acceso denegado (403) cuando el rol no tiene permiso (RNF-04).</summary>
        /// <returns>La página de error con el código 403.</returns>
        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel
            {
                CodigoEstado = StatusCodes.Status403Forbidden,
                Titulo = "Acceso denegado",
                Mensaje = "Su rol no tiene permiso para abrir esta página.",
                Referencia = HttpContext.TraceIdentifier
            });
        }

        /// <summary>Formulario de desbloqueo de cuentas (solo Administrador).</summary>
        /// <returns>La vista del formulario.</returns>
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        [HttpGet]
        public IActionResult Desbloquear() => View(new DesbloqueoViewModel());

        /// <summary>
        /// Desbloquea una cuenta. Además del atributo, <see cref="AuthService.Desbloquear"/> vuelve a comprobar que
        /// quien lo pide sea Administrador (autorización en el servicio, RNF-04).
        /// </summary>
        /// <param name="modelo">Usuario a desbloquear.</param>
        /// <returns>El formulario con la confirmación o el error.</returns>
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        [HttpPost]
        public IActionResult Desbloquear(DesbloqueoViewModel modelo)
        {
            if (!ModelState.IsValid) return View(modelo);
            try
            {
                auth.Desbloquear(User.AUsuario(), modelo.Usuario);
                registro.Informacion($"Cuenta desbloqueada por {User.Identity?.Name}: {modelo.Usuario}");
                TempData["Exito"] = $"La cuenta «{modelo.Usuario.Trim()}» quedó desbloqueada y su contador de intentos en 0.";
                return RedirectToAction(nameof(Desbloquear));
            }
            catch (UsuarioNoExistenteException ex)
            {
                registro.Advertencia("Desbloqueo rechazado", ex);
                ModelState.AddModelError(nameof(modelo.Usuario), "No existe una cuenta con ese usuario.");
                return View(modelo);
            }
        }
    }
}
