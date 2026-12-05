// Archivo:   Unitarias/RfPendientesServiceTests.cs
// Propósito: Pruebas de los RF completados el 05/12/2026: búsqueda y edición de clientes y contratos (RF-06 a RF-08),
//            alta y edición de planes (RF-09, RF-10), contacto con WhatsApp (RF-23) y panel (RF-24).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Servicios;
using SistemaGestionISP.Tests.Dobles;

namespace SistemaGestionISP.Tests.Unitarias
{
    /// <summary>Clientes y contratos: RF-06, RF-07 y RF-08.</summary>
    public class ClienteServiceRfPendientesTests
    {
        private readonly ClienteRepositorioEnMemoria repo = new();
        private readonly ClienteService servicio;

        /// <summary>Crea el servicio con dos clientes registrados.</summary>
        public ClienteServiceRfPendientesTests()
        {
            servicio = new ClienteService(repo);
            servicio.Registrar(Nuevo("0912345675", "Carla Mendoza"), 1);
            servicio.Registrar(Nuevo("1700000001", "Luis Zambrano"), 2);
        }

        private static Cliente Nuevo(string identificacion, string nombre) => new()
        {
            Identificacion = identificacion,
            NombresApellidos = nombre,
            Direccion = "Av. QA 1",
            Telefono = "0990000000",
            Correo = "qa@ejemplo.ec"
        };

        [Theory]
        [InlineData("mendoza", 1)]
        [InlineData("17000", 1)]
        [InlineData("  ZAMBRANO ", 1)]
        [InlineData("no existe", 0)]
        public void Buscar_PorNombreOIdentificacion_FiltraSinDistinguirMayusculas(string texto, int esperados)
        {
            Assert.Equal(esperados, servicio.Buscar(texto).Count);
            Assert.Equal(texto.Trim(), repo.UltimaBusqueda); // el servicio recorta los espacios
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Buscar_TextoVacio_ListaTodos(string? texto)
        {
            Assert.Equal(2, servicio.Buscar(texto).Count);
            Assert.Null(repo.UltimaBusqueda);
        }

        [Fact]
        public void Buscar_TextoDemasiadoLargo_LanzaValidacion()
        {
            Assert.Throws<ValidacionException>(() => servicio.Buscar(new string('a', 151)));
        }

        [Fact]
        public void Actualizar_DatosValidos_GuardaLosCambios()
        {
            var cliente = servicio.Obtener(1);
            cliente.Direccion = "Nueva dirección 123";

            servicio.Actualizar(cliente);

            Assert.Equal("Nueva dirección 123", servicio.Obtener(1).Direccion);
        }

        [Fact]
        public void Actualizar_IdentificacionDeOtroCliente_LanzaClienteDuplicado()
        {
            var cliente = servicio.Obtener(2);
            cliente.Identificacion = "0912345675";

            Assert.Throws<ClienteDuplicadoException>(() => servicio.Actualizar(cliente));
        }

        [Fact]
        public void Actualizar_DatoInvalido_NoLlegaAlRepositorio()
        {
            var cliente = servicio.Obtener(1);
            cliente.Correo = "sin-arroba";

            Assert.Throws<ValidacionException>(() => servicio.Actualizar(cliente));
            Assert.Equal("qa@ejemplo.ec", repo.Obtener(1)!.Correo);
        }

        [Fact]
        public void Obtener_Inexistente_LanzaRegistroNoEncontrado()
        {
            Assert.Throws<RegistroNoEncontradoException>(() => servicio.Obtener(99));
            Assert.Throws<RegistroNoEncontradoException>(() => servicio.Actualizar(Nuevo("0911111110", "Nadie")));
        }

        [Fact]
        public void ListarContratos_PorCliente_DevuelveSoloLosSuyos()
        {
            Assert.Equal(2, servicio.ListarContratos().Count);
            var propios = servicio.ListarContratos(2);
            Assert.Single(propios);
            Assert.Equal(2, propios[0].IdCliente);
        }

        [Theory]
        [InlineData(EstadoContrato.Activo, EstadoServicio.Activo)]
        [InlineData(EstadoContrato.Suspendido, EstadoServicio.Suspendido)]
        [InlineData(EstadoContrato.Cancelado, EstadoServicio.Suspendido)]
        public void ActualizarContrato_SincronizaElEstadoDelServicio(EstadoContrato contrato, EstadoServicio esperado)
        {
            servicio.ActualizarContrato(1, 3, contrato);

            var resultado = servicio.ObtenerContrato(1);
            Assert.Equal(3, resultado.IdPlan);
            Assert.Equal(contrato, resultado.EstadoContrato);
            Assert.Equal(esperado, resultado.EstadoServicio);
        }

        [Fact]
        public void ActualizarContrato_DatosInvalidos_LanzanExcepcionesDelDominio()
        {
            Assert.Throws<ValidacionException>(() => servicio.ActualizarContrato(1, 0, EstadoContrato.Activo));
            Assert.Throws<ValidacionException>(() => servicio.ActualizarContrato(1, 1, (EstadoContrato)9));
            Assert.Throws<RegistroNoEncontradoException>(() => servicio.ActualizarContrato(99, 1, EstadoContrato.Activo));
            Assert.Throws<RegistroNoEncontradoException>(() => servicio.ActualizarContrato(1, 50, EstadoContrato.Activo));
            Assert.Throws<RegistroNoEncontradoException>(() => servicio.ObtenerContrato(99));
        }
    }

    /// <summary>Catálogo de planes: RF-09 y RF-10.</summary>
    public class CatalogoServiceRfPendientesTests
    {
        private readonly CatalogoEnMemoria datos = new();
        private CatalogoService Servicio() => new(datos, datos);

        private static PlanInternet Plan(string codigo = "pln-03") => new()
        {
            CodigoPlan = codigo,
            NombrePlan = "  Fibra QA 600 ",
            Velocidad = "600 Mbps",
            PrecioMensual = 49.99m,
            Descripcion = "Plan de prueba",
            Estado = EstadoPlan.Inactivo
        };

        [Fact]
        public void RegistrarPlan_Valido_NormalizaElCodigoYNaceActivo()
        {
            int id = Servicio().RegistrarPlan(Plan());

            var guardado = Servicio().ObtenerPlan(id);
            Assert.Equal("PLN-03", guardado.CodigoPlan);
            Assert.Equal("Fibra QA 600", guardado.NombrePlan);
            Assert.Equal(EstadoPlan.Activo, guardado.Estado);
        }

        [Theory]
        [InlineData("PLAN-1")]
        [InlineData("PLN-")]
        [InlineData("")]
        public void RegistrarPlan_CodigoConFormatoInvalido_LanzaValidacion(string codigo)
        {
            var ex = Assert.Throws<ValidacionException>(() => Servicio().RegistrarPlan(Plan(codigo)));
            Assert.Equal("Código", ex.Campo);
        }

        [Fact]
        public void RegistrarPlan_CodigoRepetido_LanzaRegistroDuplicado()
        {
            Assert.Throws<RegistroDuplicadoException>(() => Servicio().RegistrarPlan(Plan("PLN-01")));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        [InlineData(10.555)]
        [InlineData(100000000)]
        public void RegistrarPlan_PrecioInvalido_LanzaValidacion(double precio)
        {
            var plan = Plan();
            plan.PrecioMensual = (decimal)precio;
            var ex = Assert.Throws<ValidacionException>(() => Servicio().RegistrarPlan(plan));
            Assert.Equal("Precio mensual", ex.Campo);
        }

        [Fact]
        public void RegistrarPlan_CamposObligatoriosOLargos_LanzanValidacion()
        {
            var sinNombre = Plan(); sinNombre.NombrePlan = " ";
            var velocidadLarga = Plan(); velocidadLarga.Velocidad = new string('9', 41);
            var descripcionLarga = Plan(); descripcionLarga.Descripcion = new string('x', 1001);

            Assert.Equal("Nombre", Assert.Throws<ValidacionException>(() => Servicio().RegistrarPlan(sinNombre)).Campo);
            Assert.Equal("Velocidad", Assert.Throws<ValidacionException>(() => Servicio().RegistrarPlan(velocidadLarga)).Campo);
            Assert.Equal("Descripción", Assert.Throws<ValidacionException>(() => Servicio().RegistrarPlan(descripcionLarga)).Campo);
        }

        [Fact]
        public void ActualizarPlan_CambiaDatosYEstadoPeroNoElCodigo()
        {
            var plan = Servicio().ObtenerPlan(1);
            plan.CodigoPlan = "PLN-99";
            plan.PrecioMensual = 27.50m;
            plan.Estado = EstadoPlan.Inactivo;

            Servicio().ActualizarPlan(plan);

            var guardado = Servicio().ObtenerPlan(1);
            Assert.Equal("PLN-01", guardado.CodigoPlan);
            Assert.Equal(27.50m, guardado.PrecioMensual);
            Assert.Equal(EstadoPlan.Inactivo, guardado.Estado);
        }

        [Fact]
        public void ActualizarPlan_InexistenteOEstadoInvalido_LanzaExcepcion()
        {
            var fantasma = Plan("PLN-50"); fantasma.IdPlan = 50;
            var estadoRaro = Servicio().ObtenerPlan(1); estadoRaro.Estado = (EstadoPlan)7;

            Assert.Throws<RegistroNoEncontradoException>(() => Servicio().ActualizarPlan(fantasma));
            Assert.Throws<ValidacionException>(() => Servicio().ActualizarPlan(estadoRaro));
            Assert.Throws<RegistroNoEncontradoException>(() => Servicio().ObtenerPlan(50));
        }

        [Fact]
        public void AlternarEstadoPlan_PasaDeActivoAInactivoYVuelve()
        {
            Assert.Equal(EstadoPlan.Inactivo, Servicio().AlternarEstadoPlan(1));
            Assert.Equal(EstadoPlan.Activo, Servicio().AlternarEstadoPlan(1));
            Assert.Throws<RegistroNoEncontradoException>(() => Servicio().AlternarEstadoPlan(50));
        }

        [Fact]
        public void PlanesActivosYCodigoSugerido_SiguenElCatalogo()
        {
            Assert.Single(Servicio().ListarPlanesActivos()); // PLN-02 está Inactivo
            Assert.Equal("PLN-03", Servicio().SugerirCodigoPlan());
        }
    }

    /// <summary>Contacto con QR a WhatsApp (RF-23) y panel general (RF-24).</summary>
    public class ContactoYPanelServiceTests
    {
        [Fact]
        public void EnlaceWhatsApp_ConservaSoloLosDigitosYCodificaElMensaje()
        {
            var contacto = new ConfiguracionContacto { WhatsappNumero = "+593 99-000-0000", MensajeWhatsapp = "Hola & adiós?" };

            Assert.Equal("https://wa.me/593990000000?text=Hola%20%26%20adi%C3%B3s%3F", contacto.EnlaceWhatsApp());
        }

        [Fact]
        public void ContactoService_DevuelveLaConfiguracion()
        {
            var datos = new ContactoService(new ContactoEnMemoria()).Obtener();

            Assert.Equal("soporte@ispmanager.ec", datos.CorreoSoporte);
            Assert.StartsWith("https://wa.me/593990000000?text=", datos.EnlaceWhatsApp());
        }

        [Fact]
        public void ContactoService_SinConfiguracion_LanzaRegistroNoEncontrado()
        {
            var repo = new ContactoEnMemoria { Configuracion = null };

            Assert.Throws<RegistroNoEncontradoException>(() => new ContactoService(repo).Obtener());
        }

        [Theory]
        [InlineData("12345")]
        [InlineData("1234567890123456")]
        public void ContactoService_NumeroInvalido_LanzaReglaDeNegocio(string numero)
        {
            var repo = new ContactoEnMemoria();
            repo.Configuracion!.WhatsappNumero = numero;

            var ex = Assert.Throws<ReglaNegocioException>(() => new ContactoService(repo).Obtener());
            Assert.Equal("RF-23", ex.Regla);
        }

        [Fact]
        public void PanelService_AplicaRn04AntesDeCalcular()
        {
            var hoy = new DateTime(2026, 12, 5);
            var facturas = new FacturasEnMemoria();
            var panel = new PanelEnMemoria();

            var indicadores = new PanelService(panel, facturas, () => hoy).Obtener();

            Assert.Equal(hoy, facturas.UltimoMarcado);
            Assert.Equal(1, panel.Consultas);
            Assert.Equal(2, indicadores.ClientesActivos);
        }

        [Fact]
        public void Servicios_SinDependencias_LanzanArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ContactoService(null!));
            Assert.Throws<ArgumentNullException>(() => new PanelService(null!, new FacturasEnMemoria()));
            Assert.Throws<ArgumentNullException>(() => new PanelService(new PanelEnMemoria(), null!));
        }
    }
}
