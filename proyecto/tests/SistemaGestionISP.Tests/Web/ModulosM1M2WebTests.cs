// Archivo:   Web/ModulosM1M2WebTests.cs
// Propósito: Pruebas web de M1 (clientes y contratos) y M2 (planes y equipos): flujos por rol, permisos,
//            validación en el servidor y mensajes del dominio en los formularios.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Net;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Tests.Web
{
    /// <summary>Módulos 1 y 2 en la aplicación web real con repositorios en memoria.</summary>
    public class ModulosM1M2WebTests : IDisposable
    {
        private readonly FabricaWeb fabrica = new();
        private readonly SesionWeb sesion;

        /// <summary>Crea la aplicación y un navegador de prueba.</summary>
        public ModulosM1M2WebTests() => sesion = new SesionWeb(fabrica);

        /// <inheritdoc />
        public void Dispose()
        {
            sesion.Dispose();
            fabrica.Dispose();
        }

        private static Dictionary<string, string> Cliente(string cedula = "0912345675", string nombre = "Carla Mendoza") => new()
        {
            ["Identificacion"] = cedula,
            ["NombresApellidos"] = nombre,
            ["Direccion"] = "Av. Web 123",
            ["Telefono"] = "0990000000",
            ["Correo"] = "carla@ejemplo.ec",
            ["IdPlan"] = "1"
        };

        private Task<HttpResponseMessage> CrearCliente(Dictionary<string, string> datos) =>
            sesion.Enviar("/Clientes/Crear", "/Clientes/Crear", datos);

        [Fact]
        public async Task M1_Secretario_RegistraBuscaEditaYCambiaElContrato()
        {
            await sesion.Ingresar("secretario");

            var alta = await CrearCliente(Cliente());
            Assert.Equal(HttpStatusCode.Redirect, alta.StatusCode);
            Assert.Contains("Cliente registrado con el contrato CTR-2026-001.", await sesion.Html("/Clientes"));

            Assert.Contains("Carla Mendoza", await sesion.Html("/Clientes?q=mendoza"));            // RF-06
            Assert.DoesNotContain("Carla Mendoza", await sesion.Html("/Clientes?q=zambrano"));

            var edicion = Cliente(nombre: "Carla Mendoza Vera");                                      // RF-07
            var guardado = await sesion.Enviar("/Clientes/Editar/1", "/Clientes/Editar/1", edicion);
            Assert.Equal(HttpStatusCode.Redirect, guardado.StatusCode);
            Assert.Equal("Carla Mendoza Vera", fabrica.Clientes.Obtener(1)!.NombresApellidos);

            Assert.Contains("CTR-2026-001", await sesion.Html("/Clientes/Contratos/1"));               // RF-08
            var contrato = await sesion.Enviar("/Clientes/EditarContrato/1", "/Clientes/EditarContrato/1",
                new Dictionary<string, string> { ["IdPlan"] = "3", ["Estado"] = nameof(EstadoContrato.Suspendido) });
            Assert.Equal(HttpStatusCode.Redirect, contrato.StatusCode);
            var guardadoContrato = fabrica.Clientes.ObtenerContrato(1)!;
            Assert.Equal(3, guardadoContrato.IdPlan);
            Assert.Equal(EstadoServicio.Suspendido, guardadoContrato.EstadoServicio);
            Assert.Contains("servicio Suspendido", await sesion.Html("/Clientes/Contratos/1"));
        }

        [Fact]
        public async Task M1_CedulaInvalidaODuplicada_VuelveAlFormularioConElMensaje()
        {
            await sesion.Ingresar("admin");

            var invalida = await CrearCliente(Cliente(cedula: "0912345670"));   // dígito verificador incorrecto
            Assert.Equal(HttpStatusCode.OK, invalida.StatusCode);
            Assert.Contains("[Cédula o RUC] La identificación no es válida.", await invalida.Content.ReadAsStringAsync());

            await CrearCliente(Cliente());
            var duplicada = await CrearCliente(Cliente(nombre: "Otra persona"));
            Assert.Contains("0912345675", await duplicada.Content.ReadAsStringAsync());
            Assert.Single(fabrica.Clientes.Clientes);                           // RN-01: no se guardó
        }

        [Fact]
        public async Task M1_CamposObligatorios_SeValidanAntesDelServicio()
        {
            await sesion.Ingresar("admin");

            var respuesta = await CrearCliente(new Dictionary<string, string> { ["Identificacion"] = "abc", ["IdPlan"] = "1" });

            string html = await respuesta.Content.ReadAsStringAsync();
            Assert.Contains("La cédula tiene 10 dígitos y el RUC 13.", html);
            Assert.Contains("Ingrese los nombres y apellidos.", html);
            Assert.Equal(0, fabrica.Clientes.LlamadasRegistrar);
        }

        [Fact]
        public async Task M1_Gerente_SoloConsulta()
        {
            await sesion.Ingresar("gerente");

            string lista = await sesion.Html("/Clientes");
            var formulario = await sesion.Get("/Clientes/Crear");
            var envio = await sesion.Enviar("/Clientes", "/Clientes/Crear", Cliente());

            Assert.DoesNotContain("btn-nuevo-cliente", lista);                  // la interfaz no ofrece editar…
            Assert.StartsWith("/Cuenta/AccesoDenegado", formulario.Headers.Location!.PathAndQuery);
            Assert.StartsWith("/Cuenta/AccesoDenegado", envio.Headers.Location!.PathAndQuery); // …y el servidor lo impide
            Assert.Empty(fabrica.Clientes.Clientes);
        }

        [Theory]
        [InlineData("cajero", "/Clientes")]
        [InlineData("tecnico", "/Clientes")]
        [InlineData("cajero", "/Planes")]
        [InlineData("secretario", "/Equipos")]
        public async Task RolSinPermiso_RecibeAccesoDenegado(string usuario, string ruta)
        {
            await sesion.Ingresar(usuario);

            var respuesta = await sesion.Get(ruta);

            Assert.StartsWith("/Cuenta/AccesoDenegado", respuesta.Headers.Location!.PathAndQuery);
        }

        [Fact]
        public async Task M1_ClienteInexistente_Pagina404()
        {
            await sesion.Ingresar("admin");

            var respuesta = await sesion.Get("/Clientes/Editar/999");

            Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
            Assert.Contains("data-codigo=\"404\"", await respuesta.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task M2_Tecnico_RegistraEditaYCambiaElEstadoDeUnPlan()
        {
            await sesion.Ingresar("tecnico");
            Assert.Contains("value=\"PLN-03\"", await sesion.Html("/Planes/Crear"));          // código sugerido

            var alta = await sesion.Enviar("/Planes/Crear", "/Planes/Crear", new Dictionary<string, string>
            {
                ["CodigoPlan"] = "PLN-03", ["NombrePlan"] = "Fibra Web 600", ["Velocidad"] = "600 Mbps",
                ["PrecioMensual"] = "49.99", ["Descripcion"] = "Plan creado desde la web"
            });
            Assert.Equal(HttpStatusCode.Redirect, alta.StatusCode);
            var plan = fabrica.Catalogo.Planes.Single(p => p.CodigoPlan == "PLN-03");
            Assert.Equal(49.99m, plan.PrecioMensual);                                         // punto decimal, cultura fija

            var edicion = await sesion.Enviar($"/Planes/Editar/{plan.IdPlan}", $"/Planes/Editar/{plan.IdPlan}", new Dictionary<string, string>
            {
                ["CodigoPlan"] = "PLN-99", ["NombrePlan"] = "Fibra Web 600", ["Velocidad"] = "600 Mbps",
                ["PrecioMensual"] = "52.50", ["Descripcion"] = "", ["Estado"] = nameof(EstadoPlan.Activo)
            });
            Assert.Equal(HttpStatusCode.Redirect, edicion.StatusCode);
            Assert.Equal(52.50m, fabrica.Catalogo.Planes.Single(p => p.IdPlan == plan.IdPlan).PrecioMensual);
            Assert.Equal("PLN-03", fabrica.Catalogo.Planes.Single(p => p.IdPlan == plan.IdPlan).CodigoPlan); // el código no cambia

            await sesion.Enviar("/Planes", $"/Planes/AlternarEstado/{plan.IdPlan}", new Dictionary<string, string>());
            Assert.Equal(EstadoPlan.Inactivo, fabrica.Catalogo.Planes.Single(p => p.IdPlan == plan.IdPlan).Estado);
            Assert.Contains("marcado como Inactivo", await sesion.Html("/Planes"));
        }

        [Fact]
        public async Task M2_CodigoDePlanRepetido_MuestraElError()
        {
            await sesion.Ingresar("admin");

            var respuesta = await sesion.Enviar("/Planes/Crear", "/Planes/Crear", new Dictionary<string, string>
            {
                ["CodigoPlan"] = "PLN-01", ["NombrePlan"] = "Copia", ["Velocidad"] = "1 Mbps", ["PrecioMensual"] = "1"
            });

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Contains("Ya existe un registro con código de plan «PLN-01».", await respuesta.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task M2_Equipos_RegistroYRn03()
        {
            fabrica.Clientes.RegistrarConContrato(new Cliente { Identificacion = "0912345675", NombresApellidos = "Titular" }, 1);
            await sesion.Ingresar("tecnico");

            var alta = await sesion.Enviar("/Equipos/Crear", "/Equipos/Crear", new Dictionary<string, string>
            {
                ["TipoEquipo"] = "ONT", ["MarcaModelo"] = "Huawei HG8145", ["NumeroSerie"] = "SN-WEB-1",
                ["IdContrato"] = "1", ["Estado"] = nameof(EstadoEquipo.Asignado)
            });
            Assert.Equal(HttpStatusCode.Redirect, alta.StatusCode);
            Assert.Contains("EQ-001", await sesion.Html("/Equipos"));

            var rn03 = await sesion.Enviar("/Equipos/CambiarEstado/1", "/Equipos/CambiarEstado/1", new Dictionary<string, string>
            {
                ["IdContrato"] = "", ["Estado"] = nameof(EstadoEquipo.Asignado)
            });
            Assert.Equal(HttpStatusCode.OK, rn03.StatusCode);
            Assert.Contains("RN-03: un equipo sin contrato", await rn03.Content.ReadAsStringAsync());

            var bodega = await sesion.Enviar("/Equipos/CambiarEstado/1", "/Equipos/CambiarEstado/1", new Dictionary<string, string>
            {
                ["IdContrato"] = "", ["Estado"] = nameof(EstadoEquipo.Disponible)
            });
            Assert.Equal(HttpStatusCode.Redirect, bodega.StatusCode);
            Assert.Null(fabrica.Equipos.Equipos.Single().IdContrato);

            var repetido = await sesion.Enviar("/Equipos/Crear", "/Equipos/Crear", new Dictionary<string, string>
            {
                ["TipoEquipo"] = "ONT", ["MarcaModelo"] = "Otro", ["NumeroSerie"] = "SN-WEB-1", ["Estado"] = nameof(EstadoEquipo.Disponible)
            });
            Assert.Contains("SN-WEB-1", await repetido.Content.ReadAsStringAsync());
            Assert.Single(fabrica.Equipos.Equipos);
        }
    }
}
