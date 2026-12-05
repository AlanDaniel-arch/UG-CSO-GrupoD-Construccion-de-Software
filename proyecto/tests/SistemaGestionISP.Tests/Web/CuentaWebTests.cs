// Archivo:   Web/CuentaWebTests.cs
// Propósito: Pruebas de integración web del acceso: ingreso, las tres excepciones del foro, bloqueo, desbloqueo,
//            cierre de sesión, roles, anti-CSRF y páginas de error.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Net;
using SistemaGestionISP.Data;
using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Repositories;
using SistemaGestionISP.Web.Controllers;
using SistemaGestionISP.Web.Infraestructura;

namespace SistemaGestionISP.Tests.Web
{
    /// <summary>Acceso a la aplicación web (RF-01, RF-02, RF-03, RNF-04, RNF-05) contra la aplicación real en memoria.</summary>
    public class CuentaWebTests : IDisposable
    {
        private readonly FabricaWeb fabrica = new();
        private readonly SesionWeb sesion;

        /// <summary>Crea la aplicación y un navegador de prueba.</summary>
        public CuentaWebTests() => sesion = new SesionWeb(fabrica);

        /// <inheritdoc />
        public void Dispose()
        {
            sesion.Dispose();
            fabrica.Dispose();
        }

        // Razor escapa solo los caracteres especiales de HTML (las tildes salen tal cual, ver WebEncoderOptions).
        private static string Html(string texto) => texto.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");

        [Fact]
        public async Task SinSesion_CualquierPagina_RedirigeAlIngreso()
        {
            var respuesta = await sesion.Get("/Inicio");

            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.StartsWith("/Cuenta/Login", respuesta.Headers.Location!.PathAndQuery);
        }

        [Fact]
        public async Task IngresoCorrecto_CreaLaSesionYMuestraElRol()
        {
            var respuesta = await sesion.IniciarSesion("cajero");

            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.Equal("/", respuesta.Headers.Location!.OriginalString); // ruta por defecto: Inicio/Index
            string inicio = await sesion.Html("/Inicio");
            Assert.Contains("Cuenta Cajero", inicio);
            Assert.Contains(Html("Facturación y Pagos"), inicio);
            Assert.DoesNotContain(Html("Clientes y Contratos"), inicio); // RF-02: solo los módulos del rol
            Assert.Contains(fabrica.Registro.Eventos, e => e.Mensaje.Contains("Inicio de sesión web: cajero"));
        }

        [Fact]
        public async Task UsuarioNoExistente_MuestraElMensajeGenericoYRegistraLaExcepcion()
        {
            var respuesta = await sesion.IniciarSesion("fantasma");

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Contains(Html(CuentaController.MensajeCredenciales), await respuesta.Content.ReadAsStringAsync());
            Assert.True(fabrica.Registro.Contiene<UsuarioNoExistenteException>());
        }

        [Fact]
        public async Task ContrasenaIncorrecta_MismoMensajeQueUsuarioInexistente_PeroOtraExcepcionEnElLog()
        {
            var respuesta = await sesion.IniciarSesion("gerente", "mala");

            string html = await respuesta.Content.ReadAsStringAsync();
            Assert.Contains(Html(CuentaController.MensajeCredenciales), html);
            Assert.DoesNotContain("restante", html); // no revela que la cuenta existe (V2 §9.3)
            Assert.True(fabrica.Registro.Contiene<ContrasenaIncorrectaException>());
            Assert.Equal(1, fabrica.Usuarios.BuscarPorNombre("gerente")!.IntentosFallidos);
        }

        [Fact]
        public async Task TercerIntentoFallido_BloqueaLaCuenta_YNiLaClaveCorrectaEntra()
        {
            await sesion.IniciarSesion("secretario", "mala1");
            await sesion.IniciarSesion("secretario", "mala2");
            var tercero = await sesion.IniciarSesion("secretario", "mala3");
            var cuarto = await sesion.IniciarSesion("secretario"); // clave correcta

            Assert.Contains(Html(CuentaController.MensajeBloqueo), await tercero.Content.ReadAsStringAsync());
            Assert.Equal(HttpStatusCode.OK, cuarto.StatusCode);
            Assert.Contains(Html(CuentaController.MensajeBloqueo), await cuarto.Content.ReadAsStringAsync());
            Assert.True(fabrica.Usuarios.BuscarPorNombre("secretario")!.Bloqueada);
            Assert.True(fabrica.Registro.Contiene<CuentaBloqueadaException>());
        }

        [Fact]
        public async Task Administrador_DesbloqueaLaCuenta_YLuegoPuedeIngresar()
        {
            fabrica.Usuarios.BuscarPorNombre("tecnico")!.Bloqueada = true;
            await sesion.Ingresar("admin");

            var respuesta = await sesion.Enviar("/Cuenta/Desbloquear", "/Cuenta/Desbloquear",
                new Dictionary<string, string> { ["Usuario"] = "tecnico" });

            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.Contains("quedó desbloqueada", await sesion.Html("/Cuenta/Desbloquear"));
            using var otra = new SesionWeb(fabrica);
            await otra.Ingresar("tecnico");
        }

        [Fact]
        public async Task Desbloquear_UsuarioInexistente_MuestraElErrorEnElFormulario()
        {
            await sesion.Ingresar("admin");

            var respuesta = await sesion.Enviar("/Cuenta/Desbloquear", "/Cuenta/Desbloquear",
                new Dictionary<string, string> { ["Usuario"] = "nadie" });

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Contains("No existe una cuenta con ese usuario.", await respuesta.Content.ReadAsStringAsync());
        }

        [Theory]
        [InlineData("gerente")]
        [InlineData("cajero")]
        [InlineData("tecnico")]
        public async Task SoloElAdministrador_PuedeAbrirElDesbloqueo(string usuario)
        {
            await sesion.Ingresar(usuario);

            var respuesta = await sesion.Get("/Cuenta/Desbloquear");

            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.StartsWith("/Cuenta/AccesoDenegado", respuesta.Headers.Location!.PathAndQuery);
            var denegado = await sesion.Get(respuesta.Headers.Location!.PathAndQuery);
            Assert.Equal(HttpStatusCode.Forbidden, denegado.StatusCode);
        }

        [Fact]
        public async Task CuentaDesactivada_MuestraElMotivo()
        {
            fabrica.Usuarios.BuscarPorNombre("cajero")!.Activo = false;

            var respuesta = await sesion.IniciarSesion("cajero");

            Assert.Contains("desactivada", await respuesta.Content.ReadAsStringAsync());
            Assert.True(fabrica.Registro.Contiene<AccesoDenegadoException>());
        }

        [Fact]
        public async Task CamposVacios_SeValidanEnElServidor()
        {
            var respuesta = await sesion.Enviar("/Cuenta/Login", "/Cuenta/Login",
                new Dictionary<string, string> { ["Usuario"] = "", ["Clave"] = "" });

            string html = await respuesta.Content.ReadAsStringAsync();
            Assert.Contains("Ingrese su usuario.", html);
            Assert.Contains(Html("Ingrese su contraseña."), html);
            Assert.Equal(0, fabrica.Usuarios.Actualizaciones); // no llegó al servicio
        }

        [Fact]
        public async Task FormularioSinTokenAntiCsrf_SeRechaza()
        {
            var respuesta = await sesion.Http.PostAsync("/Cuenta/Login",
                new FormUrlEncodedContent(new Dictionary<string, string> { ["Usuario"] = "admin", ["Clave"] = FabricaWeb.Clave }));

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        }

        [Fact]
        public async Task RedireccionExterna_SeIgnora_YVaAlInicio()
        {
            var respuesta = await sesion.Enviar("/Cuenta/Login", "/Cuenta/Login?returnUrl=https%3A%2F%2Fejemplo.com",
                new Dictionary<string, string> { ["Usuario"] = "admin", ["Clave"] = FabricaWeb.Clave });

            Assert.Equal("/", respuesta.Headers.Location!.OriginalString);
        }

        [Fact]
        public async Task CerrarSesion_EliminaLaCookie()
        {
            await sesion.Ingresar("gerente");

            var salida = await sesion.Enviar("/Inicio", "/Cuenta/Logout", new Dictionary<string, string>());
            var despues = await sesion.Get("/Inicio");

            Assert.Equal("/Cuenta/Login", salida.Headers.Location!.OriginalString);
            Assert.Equal(HttpStatusCode.Redirect, despues.StatusCode);
        }

        [Fact]
        public async Task PaginaInexistente_MuestraLaPaginaAmigable404()
        {
            await sesion.Ingresar("admin");

            var respuesta = await sesion.Get("/NoExiste/Nada");

            Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
            Assert.Contains("data-codigo=\"404\"", await respuesta.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task MySqlCaido_MuestraPagina503SinDetallesInternos()
        {
            using var caida = new FabricaWeb { UsuariosAlternativos = new UsuariosSinBaseDeDatos() };
            using var otra = new SesionWeb(caida);

            var respuesta = await otra.IniciarSesion("admin");

            string html = await respuesta.Content.ReadAsStringAsync();
            Assert.Equal(HttpStatusCode.ServiceUnavailable, respuesta.StatusCode);
            Assert.Contains("No se pudo conectar con la base de datos", html);
            Assert.DoesNotContain("Unable to connect", html);  // el mensaje técnico solo va al log
            Assert.DoesNotContain("   at ", html);             // ni la traza
            Assert.Contains(caida.Registro.Eventos, e => e.Nivel == "ERROR" && e.Excepcion is ConexionBDException);
        }

        [Fact]
        public async Task Respuestas_IncluyenCabecerasDeSeguridad()
        {
            var respuesta = await sesion.Get("/Cuenta/Login");

            Assert.Equal("nosniff", respuesta.Headers.GetValues("X-Content-Type-Options").Single());
            Assert.Equal("DENY", respuesta.Headers.GetValues("X-Frame-Options").Single());
        }

        /// <summary>Repositorio que simula que MySQL no responde después de los reintentos.</summary>
        private sealed class UsuariosSinBaseDeDatos : IUsuarioRepositorio
        {
            public Usuario? BuscarPorNombre(string usuario) =>
                throw new ConexionBDException(ConexionBD.MaxIntentos, new InvalidOperationException("Unable to connect to any of the specified MySQL hosts."));

            public void Actualizar(Usuario usuario) => throw new NotSupportedException();
        }
    }

    /// <summary>Traducción de excepciones a respuestas (unidad del filtro global).</summary>
    public class FiltroExcepcionesTests
    {
        [Theory]
        [InlineData(typeof(AccesoDenegadoException), 403)]
        [InlineData(typeof(RegistroNoEncontradoException), 404)]
        [InlineData(typeof(ValidacionException), 400)]
        [InlineData(typeof(ReglaNegocioException), 400)]
        [InlineData(typeof(RegistroDuplicadoException), 400)]
        [InlineData(typeof(ClienteDuplicadoException), 400)]
        [InlineData(typeof(IspException), 400)]
        [InlineData(typeof(InvalidOperationException), 500)]
        public void Traducir_AsignaElCodigoHttpPorNivel(Type tipo, int codigo)
        {
            var ex = (Exception)Activator.CreateInstance(tipo, "mensaje del dominio")!;

            var (resultado, _, mensaje) = FiltroExcepciones.Traducir(ex);

            Assert.Equal(codigo, resultado);
            if (codigo == 500) Assert.DoesNotContain("mensaje del dominio", mensaje); // lo inesperado no se muestra
            else Assert.Equal(ex.Message, mensaje);                                 // el del dominio, sí
        }

        [Fact]
        public void Traducir_ConexionBD_Devuelve503ConMensajeAmigable()
        {
            var (codigo, _, mensaje) = FiltroExcepciones.Traducir(new ConexionBDException("detalle técnico"));

            Assert.Equal(503, codigo);
            Assert.DoesNotContain("detalle técnico", mensaje);
        }
    }
}
