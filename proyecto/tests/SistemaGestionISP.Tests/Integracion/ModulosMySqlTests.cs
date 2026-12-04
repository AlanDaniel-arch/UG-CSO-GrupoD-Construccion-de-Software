// Archivo:   Integracion/ModulosMySqlTests.cs
// Propósito: Pruebas de integración de facturación, equipos y soporte contra MySQL (base isp_gestion_test).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Repositories;
using SistemaGestionISP.Servicios;

namespace SistemaGestionISP.Tests.Integracion
{
    /// <summary>Repositorios de M2, M3 y M4 con sus servicios, contra la base de prueba.</summary>
    [Collection(ColeccionBaseDatos.Nombre)]
    [Trait("Categoria", "Integracion")]
    public class ModulosMySqlTests
    {
        private readonly BaseDatosPruebaFixture bd;

        /// <summary>Recibe la base de prueba compartida.</summary>
        public ModulosMySqlTests(BaseDatosPruebaFixture bd) => this.bd = bd;

        private FacturaService Facturas()
        {
            var repo = new FacturaRepositorioMySql(bd.Conexion);
            return new FacturaService(repo, repo);
        }

        [HechoIntegracion]
        public void Factura_EmitirYPagar_QuedaPagadaYElPagoEsCoherente()
        {
            var servicio = Facturas();

            string codigo = servicio.Emitir(2, 41.25m, DateTime.Today, DateTime.Today.AddDays(10));
            int id = Convert.ToInt32(bd.Escalar("SELECT id_factura FROM facturas WHERE codigo_factura = @c", ("@c", codigo)));
            string pago = servicio.RegistrarPago(id, DateTime.Today, MetodoPago.Deposito);

            Assert.Matches(@"^FAC-\d{4}-\d{3,}$", codigo);
            Assert.Matches(@"^PAG-\d{4}-\d{3,}$", pago);
            Assert.Equal("Pagada", bd.Escalar("SELECT estado_factura FROM facturas WHERE id_factura = @id", ("@id", id)));
            Assert.Equal(41.25m, Convert.ToDecimal(bd.Escalar("SELECT valor_pagado FROM pagos WHERE codigo_pago = @p", ("@p", pago))));
            Assert.Equal("Depósito", bd.Escalar("SELECT metodo_pago FROM pagos WHERE codigo_pago = @p", ("@p", pago)));
            // V2-8: el cliente del pago es el mismo de la factura.
            Assert.Equal(0L, Convert.ToInt64(bd.Escalar(
                "SELECT COUNT(*) FROM pagos p JOIN facturas f ON f.id_factura = p.id_factura WHERE p.id_cliente <> f.id_cliente")));
            Assert.Contains(servicio.HistorialPagos(), p => p.CodigoPago == pago);
        }

        [HechoIntegracion]
        public void Factura_PagarDosVeces_ElRepositorioTambienLoImpide_Rn05()
        {
            var repo = new FacturaRepositorioMySql(bd.Conexion);
            string codigo = repo.EmitirFactura(new Factura { IdContrato = 1, ValorTotal = 35m, FechaEmision = DateTime.Today, FechaVencimiento = DateTime.Today });
            int id = Convert.ToInt32(bd.Escalar("SELECT id_factura FROM facturas WHERE codigo_factura = @c", ("@c", codigo)));
            repo.RegistrarPago(id, DateTime.Today, MetodoPago.Efectivo);

            // Se llama directamente al repositorio (sin el servicio) para probar la defensa dentro de la transacción.
            Assert.Throws<ReglaNegocioException>(() => repo.RegistrarPago(id, DateTime.Today, MetodoPago.Efectivo));
            Assert.Equal(1L, Convert.ToInt64(bd.Escalar("SELECT COUNT(*) FROM pagos WHERE id_factura = @id", ("@id", id))));
        }

        [HechoIntegracion]
        public void Factura_ContratoInexistente_LanzaRegistroNoEncontradoException()
        {
            Assert.Throws<RegistroNoEncontradoException>(() => Facturas().Emitir(9999, 10m, DateTime.Today, DateTime.Today));
        }

        [HechoIntegracion]
        public void Factura_PendienteConVencimientoPasado_SeListaComoVencida_Rn04()
        {
            var servicio = Facturas();
            string codigo = servicio.Emitir(3, 25m, DateTime.Today.AddDays(-40), DateTime.Today.AddDays(-10));

            var factura = servicio.Listar().Single(f => f.CodigoFactura == codigo);

            Assert.Equal(EstadoFactura.Vencida, factura.Estado);
        }

        [HechoIntegracion]
        public void Equipo_RegistrarListarYDuplicado_Rn03()
        {
            var servicio = new EquipoService(new EquipoRepositorioMySql(bd.Conexion));

            string codigo = servicio.Registrar(new Equipo { TipoEquipo = "ONT Fibra", MarcaModelo = "ZTE F670L", NumeroSerie = "INT-SERIE-001", IdContrato = 2, Estado = EstadoEquipo.Asignado });

            Assert.Matches(@"^EQ-\d{3,}$", codigo);
            Assert.Contains(servicio.Listar(), e => e.CodigoEquipo == codigo && e.Estado == EstadoEquipo.Asignado);
            Assert.Throws<RegistroDuplicadoException>(() => servicio.Registrar(new Equipo { TipoEquipo = "ONT", MarcaModelo = "X", NumeroSerie = "INT-SERIE-001", Estado = EstadoEquipo.Disponible }));
            Assert.Throws<RegistroNoEncontradoException>(() => servicio.Registrar(new Equipo { TipoEquipo = "ONT", MarcaModelo = "X", NumeroSerie = "INT-SERIE-002", IdContrato = 9999, Estado = EstadoEquipo.Asignado }));

            int id = servicio.Listar().Single(e => e.CodigoEquipo == codigo).IdEquipo;
            servicio.CambiarEstado(id, EstadoEquipo.EnMantenimiento, 2);
            Assert.Equal("En mantenimiento", bd.Escalar("SELECT estado_equipo FROM equipos WHERE id_equipo = @id", ("@id", id)));
        }

        [HechoIntegracion]
        public void Soporte_RegistrarYAvanzarHastaResuelto_Rn06()
        {
            var servicio = new SoporteService(new SoporteRepositorioMySql(bd.Conexion));
            string codigo = servicio.Registrar(1, "Prueba de integración: sin señal");
            int id = servicio.Listar().Single(s => s.CodigoSolicitud == codigo).IdSoporte;

            Assert.Equal(EstadoTicket.EnProceso, servicio.Avanzar(id));
            Assert.Equal("En proceso", bd.Escalar("SELECT estado_solicitud FROM soporte_tecnico WHERE id_soporte = @id", ("@id", id)));
            Assert.Equal(EstadoTicket.Resuelto, servicio.Avanzar(id));
            Assert.Throws<ReglaNegocioException>(() => servicio.Avanzar(id));
            Assert.Throws<RegistroNoEncontradoException>(() => servicio.Registrar(9999, "Cliente inexistente"));
        }
    }
}
