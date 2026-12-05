// Archivo:   Integracion/RepositoriosMySqlTests.cs
// Propósito: Pruebas de integración contra MySQL: transacción con rollback, RN-01, RN-07 y bloqueo de cuentas real.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Repositories;
using SistemaGestionISP.Servicios;

namespace SistemaGestionISP.Tests.Integracion
{
    /// <summary>Repositorios MySQL y AuthService contra la base <c>isp_gestion_test</c>.</summary>
    [Collection(ColeccionBaseDatos.Nombre)]
    [Trait("Categoria", "Integracion")]
    public class RepositoriosMySqlTests
    {
        private readonly BaseDatosPruebaFixture bd;

        /// <summary>Recibe la base de prueba compartida.</summary>
        public RepositoriosMySqlTests(BaseDatosPruebaFixture bd) => this.bd = bd;

        private static Cliente Cliente(string identificacion) => new()
        {
            Identificacion = identificacion,
            NombresApellidos = "Cliente de integración " + identificacion,
            Direccion = "Av. Integración 1",
            Telefono = "0990000000",
            Correo = "integracion@ejemplo.ec"
        };

        private long Contar(string tabla, string condicion, (string, object) parametro) =>
            Convert.ToInt64(bd.Escalar($"SELECT COUNT(*) FROM {tabla} WHERE {condicion}", parametro));

        [HechoIntegracion]
        public void RegistrarConContrato_CreaClienteContratoYServicioEnUnaTransaccion()
        {
            var repo = new ClienteRepositorioMySql(bd.Conexion);

            string codigo = repo.RegistrarConContrato(Cliente("0920000007"), idPlan: 1);

            Assert.Matches(@"^CTR-\d{4}-\d{3,}$", codigo);
            Assert.Equal(1, Contar("clientes", "identificacion = @id", ("@id", "0920000007")));
            Assert.Equal(1, Contar("servicios s JOIN contratos c ON c.id_contrato = s.id_contrato",
                "c.codigo_contrato = @c AND s.estado_servicio = 'Activo'", ("@c", codigo)));
        }

        [HechoIntegracion]
        public void RegistrarConContrato_PlanInexistente_HaceRollbackYNoDejaElCliente()
        {
            var repo = new ClienteRepositorioMySql(bd.Conexion);

            var ex = Assert.Throws<RegistroNoEncontradoException>(() => repo.RegistrarConContrato(Cliente("1700000019"), idPlan: 999));

            Assert.Equal(999, ex.Id);
            Assert.Equal(0, Contar("clientes", "identificacion = @id", ("@id", "1700000019"))); // rollback
        }

        [HechoIntegracion]
        public void RegistrarConContrato_IdentificacionRepetida_LanzaClienteDuplicadoException()
        {
            var repo = new ClienteRepositorioMySql(bd.Conexion);
            repo.RegistrarConContrato(Cliente("0912345675"), 2);

            Assert.Throws<ClienteDuplicadoException>(() => repo.RegistrarConContrato(Cliente("0912345675"), 3));
            Assert.Equal(1, Contar("clientes", "identificacion = @id", ("@id", "0912345675")));
        }

        [HechoIntegracion]
        public void CambiarEstado_SuspendeElServicioYSincronizaElContrato_RN07()
        {
            var repo = new ServicioRepositorioMySql(bd.Conexion);

            Assert.True(repo.CambiarEstado(1, EstadoServicio.Suspendido));
            Assert.Equal("Suspendido", bd.Escalar(
                "SELECT c.estado_contrato FROM contratos c JOIN servicios s ON s.id_contrato = c.id_contrato WHERE s.id_servicio = 1"));

            Assert.True(repo.CambiarEstado(1, EstadoServicio.Activo));
            Assert.Equal("Activo", bd.Escalar(
                "SELECT c.estado_contrato FROM contratos c JOIN servicios s ON s.id_contrato = c.id_contrato WHERE s.id_servicio = 1"));
        }

        [HechoIntegracion]
        public void CambiarEstado_ServicioInexistente_DevuelveFalse()
        {
            Assert.False(new ServicioRepositorioMySql(bd.Conexion).CambiarEstado(9999, EstadoServicio.Activo));
        }

        [HechoIntegracion]
        public void Listados_DevuelvenLosDatosIniciales()
        {
            Assert.True(new ClienteRepositorioMySql(bd.Conexion).Listar().Count >= 3);
            var planes = new PlanRepositorioMySql(bd.Conexion).Listar(); // otras pruebas pueden agregar planes (RF-09)
            Assert.All(new[] { "PLN-01", "PLN-02", "PLN-03" }, codigo => Assert.Contains(planes, p => p.CodigoPlan == codigo));
            Assert.True(new ServicioRepositorioMySql(bd.Conexion).Listar().Count >= 3);
        }

        [HechoIntegracion]
        public void AuthService_ConMySql_BloqueaEnLaBaseYElAdministradorDesbloquea()
        {
            var auth = new AuthService(new UsuarioRepositorioMySql(bd.Conexion), new VerificadorClavePbkdf2());

            var admin = auth.Autenticar("admin", "admin123");      // hash PBKDF2 del script
            Assert.Equal(RolUsuario.Administrador, admin.Rol);

            Assert.Throws<ContrasenaIncorrectaException>(() => auth.Autenticar("secretario", "mala"));
            Assert.Throws<ContrasenaIncorrectaException>(() => auth.Autenticar("secretario", "mala"));
            Assert.Throws<CuentaBloqueadaException>(() => auth.Autenticar("secretario", "mala"));
            Assert.True(Convert.ToBoolean(bd.Escalar("SELECT bloqueada FROM usuarios WHERE usuario = 'secretario'")));
            Assert.Throws<CuentaBloqueadaException>(() => auth.Autenticar("secretario", "secretario123"));

            auth.Desbloquear(admin, "secretario");

            Assert.Equal(RolUsuario.Secretario, auth.Autenticar("secretario", "secretario123").Rol);
            Assert.Equal(0, Convert.ToInt32(bd.Escalar("SELECT intentos_fallidos FROM usuarios WHERE usuario = 'secretario'")));
        }

        [HechoIntegracion]
        public void AuthService_ConMySql_UsuarioInexistente()
        {
            var auth = new AuthService(new UsuarioRepositorioMySql(bd.Conexion), new VerificadorClavePbkdf2());

            Assert.Throws<UsuarioNoExistenteException>(() => auth.Autenticar("noexiste", "x"));
        }
    }
}
