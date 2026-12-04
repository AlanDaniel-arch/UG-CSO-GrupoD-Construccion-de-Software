// Archivo:   Unitarias/ClienteServicioTests.cs
// Propósito: Pruebas del servicio de clientes: valida antes de persistir y propaga las excepciones del dominio.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Servicios;
using SistemaGestionISP.Tests.Dobles;

namespace SistemaGestionISP.Tests.Unitarias
{
    /// <summary>Pruebas de <see cref="ClienteServicio"/> con un repositorio en memoria (RF-04, RN-01).</summary>
    public class ClienteServicioTests
    {
        private static Cliente Cliente(string identificacion = "0912345675") => new()
        {
            Identificacion = identificacion,
            NombresApellidos = "Cliente QA",
            Direccion = "Av. QA 1",
            Telefono = "0990000000",
            Correo = "qa@ejemplo.ec"
        };

        [Fact]
        public void Registrar_DatosValidos_DevuelveElCodigoDelContrato()
        {
            var repo = new ClienteRepositorioEnMemoria();
            var servicio = new ClienteServicio(repo);

            string codigo = servicio.Registrar(Cliente(), idPlan: 1);

            Assert.Equal("CTR-2026-001", codigo);
            Assert.Single(servicio.Listar());
        }

        [Fact]
        public void Registrar_DatoInvalido_NoLlegaAlRepositorio()
        {
            var repo = new ClienteRepositorioEnMemoria();

            Assert.Throws<ValidacionException>(() => new ClienteServicio(repo).Registrar(Cliente("123"), 1));
            Assert.Equal(0, repo.LlamadasRegistrar); // prevención: la base de datos nunca se toca
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void Registrar_PlanNoSeleccionado_LanzaValidacionException(int idPlan)
        {
            var repo = new ClienteRepositorioEnMemoria();

            var ex = Assert.Throws<ValidacionException>(() => new ClienteServicio(repo).Registrar(Cliente(), idPlan));
            Assert.Equal("Plan", ex.Campo);
            Assert.Equal(0, repo.LlamadasRegistrar);
        }

        [Fact]
        public void Registrar_IdentificacionRepetida_LanzaClienteDuplicadoException()
        {
            var servicio = new ClienteServicio(new ClienteRepositorioEnMemoria());
            servicio.Registrar(Cliente(), 1);

            var ex = Assert.Throws<ClienteDuplicadoException>(() => servicio.Registrar(Cliente(), 2));
            Assert.Equal("0912345675", ex.Identificacion);
        }

        [Fact]
        public void Registrar_PlanInexistente_LanzaRegistroNoEncontradoException()
        {
            var servicio = new ClienteServicio(new ClienteRepositorioEnMemoria());

            var ex = Assert.Throws<RegistroNoEncontradoException>(() => servicio.Registrar(Cliente(), 99));
            Assert.Equal(99, ex.Id);
        }
    }
}
