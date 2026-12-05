// Archivo:   Unitarias/ModulosServiceTests.cs
// Propósito: Pruebas de los servicios de facturación (RN-04, RN-05), equipos (RN-03), soporte (RN-06) y catálogo.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Servicios;
using SistemaGestionISP.Tests.Dobles;

namespace SistemaGestionISP.Tests.Unitarias
{
    /// <summary>Pruebas de <see cref="FacturaService"/> con un reloj fijo (03/12/2026).</summary>
    public class FacturaServiceTests
    {
        private static readonly DateTime Hoy = new(2026, 12, 3);
        private readonly FacturasEnMemoria datos = new();
        private FacturaService Servicio() => new(datos, datos, () => Hoy);

        [Fact]
        public void Emitir_DatosValidos_CreaLaFacturaPendiente()
        {
            string codigo = Servicio().Emitir(1, 35.50m, Hoy, Hoy.AddDays(15));

            Assert.Equal("FAC-2026-001", codigo);
            Assert.Equal(EstadoFactura.Pendiente, datos.Facturas.Single().Estado); // RN-04: nace Pendiente
        }

        [Theory]
        [InlineData(0, 10.0, 0, "Contrato")]
        [InlineData(1, 0.0, 0, "Valor")]
        [InlineData(1, -5.0, 0, "Valor")]
        [InlineData(1, 10.555, 0, "Valor")]
        [InlineData(1, 10.0, -1, "Vencimiento")]
        public void Emitir_DatosInvalidos_LanzaValidacionException(int contrato, double valor, int diasVencimiento, string campo)
        {
            var ex = Assert.Throws<ValidacionException>(() => Servicio().Emitir(contrato, (decimal)valor, Hoy, Hoy.AddDays(diasVencimiento)));

            Assert.Equal(campo, ex.Campo);
            Assert.Empty(datos.Facturas);
        }

        [Fact]
        public void RegistrarPago_FacturaPendiente_LaMarcaPagadaPorElValorTotal()
        {
            Servicio().Emitir(1, 58m, Hoy, Hoy.AddDays(10));

            string codigo = Servicio().RegistrarPago(1, Hoy, MetodoPago.Deposito);

            Assert.Equal("PAG-2026-001", codigo);
            Assert.Equal(EstadoFactura.Pagada, datos.Facturas.Single().Estado);  // RF-16
            Assert.Equal(58m, datos.Pagos.Single().ValorPagado);                  // RN-05: valor total
        }

        [Fact]
        public void RegistrarPago_FacturaYaPagada_LanzaReglaNegocioExceptionRn05()
        {
            Servicio().Emitir(1, 25m, Hoy, Hoy);
            Servicio().RegistrarPago(1, Hoy, MetodoPago.Efectivo);

            var ex = Assert.Throws<ReglaNegocioException>(() => Servicio().RegistrarPago(1, Hoy, MetodoPago.Efectivo));

            Assert.Equal("RN-05", ex.Regla);
            Assert.Single(datos.Pagos);
        }

        [Fact]
        public void RegistrarPago_FacturaInexistenteOFechaFutura_SeRechaza()
        {
            Assert.Throws<RegistroNoEncontradoException>(() => Servicio().RegistrarPago(99, Hoy, MetodoPago.Efectivo));
            Assert.Throws<ValidacionException>(() => Servicio().RegistrarPago(1, Hoy.AddDays(1), MetodoPago.Efectivo));
            Assert.Throws<ValidacionException>(() => Servicio().RegistrarPago(1, Hoy, (MetodoPago)42));
        }

        [Fact]
        public void Listar_AplicaRn04_LasPendientesVencidasPasanAVencida()
        {
            Servicio().Emitir(1, 10m, Hoy.AddDays(-30), Hoy.AddDays(-1));   // vencida ayer
            Servicio().Emitir(2, 10m, Hoy, Hoy.AddDays(5));                 // vigente

            var lista = Servicio().Listar();

            Assert.Equal(Hoy, datos.UltimoMarcado);
            Assert.Equal(EstadoFactura.Vencida, lista[0].Estado);
            Assert.Equal(EstadoFactura.Pendiente, lista[1].Estado);
            Assert.Single(Servicio().Listar(EstadoFactura.Vencida));
        }
    }

    /// <summary>Pruebas de <see cref="EquipoService"/> (RN-03).</summary>
    public class EquipoServiceTests
    {
        private readonly EquiposEnMemoria datos = new();

        private static Equipo Equipo(string serie = "SER-1", int? contrato = 1, EstadoEquipo estado = EstadoEquipo.Asignado) => new()
        {
            TipoEquipo = "ONT Fibra", MarcaModelo = "Huawei HG8145V5", NumeroSerie = serie, IdContrato = contrato, Estado = estado
        };

        [Fact]
        public void Registrar_EquipoValido_DevuelveElCodigo()
        {
            Assert.Equal("EQ-001", new EquipoService(datos).Registrar(Equipo()));
            Assert.Equal("EQ-002", new EquipoService(datos).Registrar(Equipo("SER-2", null, EstadoEquipo.Disponible)));
        }

        [Fact]
        public void Registrar_SinContratoYAsignado_LanzaReglaNegocioExceptionRn03()
        {
            var ex = Assert.Throws<ReglaNegocioException>(() => new EquipoService(datos).Registrar(Equipo(contrato: null)));

            Assert.Equal("RN-03", ex.Regla);
            Assert.Empty(datos.Equipos);
        }

        [Fact]
        public void Registrar_SerieVaciaODuplicada_SeRechaza()
        {
            var servicio = new EquipoService(datos);
            Assert.Throws<ValidacionException>(() => servicio.Registrar(Equipo(serie: " ")));
            servicio.Registrar(Equipo());
            Assert.Throws<RegistroDuplicadoException>(() => servicio.Registrar(Equipo()));
        }

        [Fact]
        public void CambiarEstado_AplicaRn03YDetectaEquiposInexistentes()
        {
            var servicio = new EquipoService(datos);
            servicio.Registrar(Equipo());

            servicio.CambiarEstado(1, EstadoEquipo.Disponible, null); // vuelve a bodega
            Assert.Equal(EstadoEquipo.Disponible, datos.Equipos[0].Estado);
            Assert.Throws<ReglaNegocioException>(() => servicio.CambiarEstado(1, EstadoEquipo.Asignado, null));
            Assert.Throws<RegistroNoEncontradoException>(() => servicio.CambiarEstado(99, EstadoEquipo.Disponible, null));
        }
    }

    /// <summary>Pruebas de <see cref="SoporteService"/> (RN-06) y de <see cref="CatalogoService"/>.</summary>
    public class SoporteYCatalogoServiceTests
    {
        private readonly SoporteEnMemoria datos = new();
        private SoporteService Servicio() => new(datos, () => new DateTime(2026, 12, 3));

        [Fact]
        public void Registrar_CreaLaSolicitudAbiertaConLaFechaDeHoy()
        {
            Assert.Equal("SOP-001", Servicio().Registrar(2, "  Sin conexión desde ayer  "));

            var s = datos.Solicitudes.Single();
            Assert.Equal(EstadoTicket.Abierto, s.Estado);
            Assert.Equal("Sin conexión desde ayer", s.Descripcion);
            Assert.Equal(new DateTime(2026, 12, 3), s.FechaRegistro);
        }

        [Theory]
        [InlineData(0, "Sin servicio")]
        [InlineData(1, "   ")]
        public void Registrar_DatosInvalidos_LanzaValidacionException(int cliente, string descripcion)
        {
            Assert.Throws<ValidacionException>(() => Servicio().Registrar(cliente, descripcion));
        }

        [Fact]
        public void Avanzar_SigueElOrdenYNoPasaDeResuelto_Rn06()
        {
            Servicio().Registrar(1, "Intermitencia");

            Assert.Equal(EstadoTicket.EnProceso, Servicio().Avanzar(1));
            Assert.Equal(EstadoTicket.Resuelto, Servicio().Avanzar(1));
            var ex = Assert.Throws<ReglaNegocioException>(() => Servicio().Avanzar(1));
            Assert.Equal("RN-06", ex.Regla);
            Assert.Throws<RegistroNoEncontradoException>(() => Servicio().Avanzar(99));
        }

        [Fact]
        public void CatalogoService_CambiarEstadoServicio_DetectaServiciosInexistentes()
        {
            var catalogo = new CatalogoEnMemoria();
            var servicio = new CatalogoService(catalogo, catalogo);

            servicio.CambiarEstadoServicio(1, EstadoServicio.Suspendido);

            Assert.Equal(EstadoServicio.Suspendido, servicio.ListarServicios().Single().EstadoServicio);
            Assert.Equal(2, servicio.ListarPlanes().Count);
            Assert.Throws<RegistroNoEncontradoException>(() => servicio.CambiarEstadoServicio(9, EstadoServicio.Activo));
        }

        [Theory]
        [InlineData(EstadoTicket.EnProceso, "En proceso")]
        [InlineData(EstadoTicket.Abierto, "Abierto")]
        public void TextoBaseDatos_EstadoTicket_UsaElTextoDelEnumDeMySql(EstadoTicket estado, string texto)
        {
            Assert.Equal(texto, estado.ATexto());
            Assert.Equal(estado, TextoBaseDatos.Desde<EstadoTicket>(texto));
        }

        [Fact]
        public void TextoBaseDatos_ConvierteValoresConEspaciosYTildes()
        {
            Assert.Equal("En mantenimiento", EstadoEquipo.EnMantenimiento.ATexto());
            Assert.Equal(MetodoPago.Deposito, TextoBaseDatos.Desde<MetodoPago>("Depósito"));
            Assert.Equal(EstadoFactura.Vencida, TextoBaseDatos.Desde<EstadoFactura>("vencida"));
            Assert.Throws<ArgumentException>(() => TextoBaseDatos.Desde<EstadoFactura>("Anulada"));
        }
    }
}
