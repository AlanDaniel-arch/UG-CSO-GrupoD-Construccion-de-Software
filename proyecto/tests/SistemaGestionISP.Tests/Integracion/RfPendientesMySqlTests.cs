// Archivo:   Integracion/RfPendientesMySqlTests.cs
// Propósito: Pruebas de integración de RF-06 a RF-10, RF-23 y RF-24 contra MySQL (base isp_gestion_test).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Repositories;
using SistemaGestionISP.Servicios;

namespace SistemaGestionISP.Tests.Integracion
{
    /// <summary>
    /// Repositorios y servicios de los RF completados el 05/12/2026 contra la base de prueba. Cada prueba crea
    /// sus propios datos (identificaciones y códigos únicos), así no depende del orden de ejecución.
    /// </summary>
    [Collection(ColeccionBaseDatos.Nombre)]
    [Trait("Categoria", "Integracion")]
    public class RfPendientesMySqlTests
    {
        private readonly BaseDatosPruebaFixture bd;

        /// <summary>Recibe la base de prueba compartida.</summary>
        public RfPendientesMySqlTests(BaseDatosPruebaFixture bd) => this.bd = bd;

        private ClienteService Clientes() => new(new ClienteRepositorioMySql(bd.Conexion));
        private CatalogoService Catalogo() => new(new PlanRepositorioMySql(bd.Conexion), new ServicioRepositorioMySql(bd.Conexion));

        /// <summary>Registra un cliente nuevo con una cédula válida que no se repite entre pruebas.</summary>
        private (int IdCliente, int IdContrato) NuevoCliente(string nombre)
        {
            string cedula = CedulaUnica();
            Clientes().Registrar(new Cliente
            {
                Identificacion = cedula,
                NombresApellidos = nombre,
                Direccion = "Av. Integración 1",
                Telefono = "0990000000",
                Correo = "integracion@ejemplo.ec"
            }, 1);
            int idCliente = Convert.ToInt32(bd.Escalar("SELECT id_cliente FROM clientes WHERE identificacion = @i", ("@i", cedula)));
            int idContrato = Convert.ToInt32(bd.Escalar("SELECT id_contrato FROM contratos WHERE id_cliente = @c", ("@c", idCliente)));
            return (idCliente, idContrato);
        }

        private static int secuencia = 100;

        /// <summary>Cédula de Guayas (09) con dígito verificador módulo 10 válido.</summary>
        private static string CedulaUnica()
        {
            string baseNueve = "09" + Interlocked.Increment(ref secuencia).ToString("0000000");
            int suma = 0;
            for (int i = 0; i < 9; i++)
            {
                int v = (baseNueve[i] - '0') * (i % 2 == 0 ? 2 : 1);
                suma += v > 9 ? v - 9 : v;
            }
            return baseNueve + ((10 - suma % 10) % 10);
        }

        [HechoIntegracion]
        public void Rf06_BuscarPorNombreEIdentificacion_YComodinesLiterales()
        {
            var (id, _) = NuevoCliente("Búsqueda Integración Ñandú");
            string cedula = Clientes().Obtener(id).Identificacion;

            Assert.Contains(Clientes().Buscar("ñandú"), c => c.IdCliente == id);
            Assert.Contains(Clientes().Buscar(cedula[..6]), c => c.IdCliente == id);
            Assert.Empty(Clientes().Buscar("%"));   // el % se busca literalmente, no como comodín
            Assert.Empty(Clientes().Buscar("_"));
        }

        [HechoIntegracion]
        public void Rf07_ActualizarCliente_GuardaYDetectaDuplicados()
        {
            var (id, _) = NuevoCliente("Edición Integración");
            var (otro, _) = NuevoCliente("Otro Integración");

            var cliente = Clientes().Obtener(id);
            cliente.Direccion = "Dirección editada";
            Clientes().Actualizar(cliente);
            Assert.Equal("Dirección editada", Clientes().Obtener(id).Direccion);

            cliente.Identificacion = Clientes().Obtener(otro).Identificacion;
            Assert.Throws<ClienteDuplicadoException>(() => Clientes().Actualizar(cliente));

            var fantasma = Clientes().Obtener(id);
            fantasma.IdCliente = 999_999;
            Assert.Throws<RegistroNoEncontradoException>(() => Clientes().Actualizar(fantasma));
        }

        [HechoIntegracion]
        public void Rf07Rf08_EditarContrato_CambiaPlanYSincronizaElServicioEnLaMismaTransaccion()
        {
            var (idCliente, idContrato) = NuevoCliente("Contrato Integración");

            Clientes().ActualizarContrato(idContrato, 3, EstadoContrato.Cancelado);

            var contrato = Assert.Single(Clientes().ListarContratos(idCliente));
            Assert.Equal(3, contrato.IdPlan);
            Assert.Equal(EstadoContrato.Cancelado, contrato.EstadoContrato);
            Assert.Equal(EstadoServicio.Suspendido, contrato.EstadoServicio);
            Assert.Equal("Suspendido", bd.Escalar("SELECT estado_servicio FROM servicios WHERE id_contrato = @c", ("@c", idContrato)));

            // Plan inexistente: la clave foránea falla y el rollback deja el contrato como estaba.
            Assert.Throws<RegistroNoEncontradoException>(() => Clientes().ActualizarContrato(idContrato, 9999, EstadoContrato.Activo));
            Assert.Equal(EstadoContrato.Cancelado, Clientes().ObtenerContrato(idContrato).EstadoContrato);
            Assert.Throws<RegistroNoEncontradoException>(() => Clientes().ActualizarContrato(999_999, 1, EstadoContrato.Activo));
        }

        [HechoIntegracion]
        public void Rf09Rf10_RegistrarEditarYAlternarPlan()
        {
            string codigo = "PLN-" + (900 + Interlocked.Increment(ref secuencia) % 99);
            int id = Catalogo().RegistrarPlan(new PlanInternet
            {
                CodigoPlan = codigo, NombrePlan = "Plan Integración", Velocidad = "300 Mbps", PrecioMensual = 30.10m, Descripcion = "QA"
            });

            var plan = Catalogo().ObtenerPlan(id);
            Assert.Equal(EstadoPlan.Activo, plan.Estado);
            Assert.Throws<RegistroDuplicadoException>(() => Catalogo().RegistrarPlan(new PlanInternet
            {
                CodigoPlan = codigo, NombrePlan = "Repetido", Velocidad = "1 Mbps", PrecioMensual = 1m
            }));

            plan.PrecioMensual = 31.90m;
            Catalogo().ActualizarPlan(plan);
            Assert.Equal(31.90m, Catalogo().ObtenerPlan(id).PrecioMensual);
            Assert.Equal(EstadoPlan.Inactivo, Catalogo().AlternarEstadoPlan(id));
            Assert.Equal("Inactivo", bd.Escalar("SELECT estado FROM planes WHERE id_plan = @id", ("@id", id)));
            Assert.DoesNotContain(Catalogo().ListarPlanesActivos(), p => p.IdPlan == id);
        }

        [HechoIntegracion]
        public void Rf23_ContactoDelScript_GeneraUnEnlaceDeWhatsAppValido()
        {
            var contacto = new ContactoService(new ContactoRepositorioMySql(bd.Conexion)).Obtener();

            Assert.Matches(@"^https://wa\.me/\d{8,15}\?text=.+$", contacto.EnlaceWhatsApp());
        }

        [HechoIntegracion]
        public void Rf24_Indicadores_CoincidenConConsultasDirectas()
        {
            var repo = new FacturaRepositorioMySql(bd.Conexion);
            var indicadores = new PanelService(new PanelRepositorioMySql(bd.Conexion), repo).Obtener();

            Assert.Equal(Convert.ToInt32(bd.Escalar("SELECT COUNT(*) FROM clientes")), indicadores.ClientesRegistrados);
            Assert.Equal(Convert.ToDecimal(bd.Escalar("SELECT COALESCE(SUM(valor_pagado), 0) FROM pagos")), indicadores.Recaudacion);
            Assert.Equal(Convert.ToInt32(bd.Escalar("SELECT COUNT(*) FROM soporte_tecnico WHERE estado_solicitud <> 'Resuelto'")), indicadores.SoporteAbierto);
            Assert.True(indicadores.ClientesActivos <= indicadores.ClientesRegistrados);
            // RN-04 aplicado antes de calcular: no queda ninguna Pendiente vencida.
            Assert.Equal(0, Convert.ToInt32(bd.Escalar("SELECT COUNT(*) FROM facturas WHERE estado_factura = 'Pendiente' AND fecha_vencimiento < CURDATE()")));
        }
    }
}
