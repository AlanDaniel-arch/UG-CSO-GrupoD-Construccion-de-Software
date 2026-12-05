// Archivo:   Unitarias/ReglasYPermisosTests.cs
// Propósito: Pruebas de la regla RN-07, de la matriz de permisos (V2 Tabla 10) y de la jerarquía de excepciones.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Servicios;

namespace SistemaGestionISP.Tests.Unitarias
{
    /// <summary>Pruebas de reglas de negocio y de autorización.</summary>
    public class ReglasYPermisosTests
    {
        [Theory]
        [InlineData(EstadoServicio.Activo, EstadoContrato.Activo)]
        [InlineData(EstadoServicio.Suspendido, EstadoContrato.Suspendido)]
        [InlineData(EstadoServicio.Pendiente, EstadoContrato.Suspendido)]
        public void RN07_EstadoDelServicio_DeterminaElEstadoDelContrato(EstadoServicio servicio, EstadoContrato contrato)
        {
            Assert.Equal(contrato, servicio.AEstadoContrato());
        }

        // V2 Tabla 10: (rol, módulo, puede ver, puede editar)
        [Theory]
        [InlineData(RolUsuario.Administrador, Modulo.Clientes, true, true)]
        [InlineData(RolUsuario.Administrador, Modulo.Facturacion, true, true)]
        [InlineData(RolUsuario.Gerente, Modulo.Clientes, true, false)]
        [InlineData(RolUsuario.Gerente, Modulo.Soporte, true, false)]
        [InlineData(RolUsuario.Secretario, Modulo.Clientes, true, true)]
        [InlineData(RolUsuario.Secretario, Modulo.Facturacion, false, false)]
        [InlineData(RolUsuario.Cajero, Modulo.Facturacion, true, true)]
        [InlineData(RolUsuario.Cajero, Modulo.Clientes, false, false)]
        [InlineData(RolUsuario.Tecnico, Modulo.PlanesEquipos, true, true)]
        [InlineData(RolUsuario.Tecnico, Modulo.Soporte, true, true)]
        [InlineData(RolUsuario.Tecnico, Modulo.Clientes, false, false)]
        public void Permisos_SiguenLaMatrizDelV2(RolUsuario rol, Modulo modulo, bool ver, bool editar)
        {
            Assert.Equal(ver, Permisos.PuedeVer(rol, modulo));
            Assert.Equal(editar, Permisos.PuedeEditar(rol, modulo));
        }

        [Fact]
        public void Permisos_Exigir_LanzaAccesoDenegadoExceptionSiElRolNoTienePermiso()
        {
            var gerente = new Usuario { NombreUsuario = "gerente", Rol = RolUsuario.Gerente };

            Permisos.Exigir(gerente, Modulo.Clientes, editar: false); // consultar: permitido
            Assert.Throws<AccesoDenegadoException>(() => Permisos.Exigir(gerente, Modulo.Clientes, editar: true));
        }

        [Theory]
        [InlineData("Técnico", RolUsuario.Tecnico)]
        [InlineData("Administrador", RolUsuario.Administrador)]
        [InlineData("cajero", RolUsuario.Cajero)]
        public void RolUsuario_SeConvierteDesdeElEnumDeMySql(string texto, RolUsuario rol)
        {
            Assert.Equal(rol, RolUsuarioTexto.DesdeBaseDeDatos(texto));
        }

        [Fact]
        public void RolUsuario_TecnicoSeGuardaConTilde_YUnRolDesconocidoSeRechaza()
        {
            Assert.Equal("Técnico", RolUsuario.Tecnico.ABaseDeDatos());
            Assert.Throws<ArgumentException>(() => RolUsuarioTexto.DesdeBaseDeDatos("Invitado"));
        }

        [Fact]
        public void Excepciones_HeredanDeLaRaizIspException()
        {
            Exception[] todas =
            {
                new UsuarioNoExistenteException("u"), new ContrasenaIncorrectaException(2), new CuentaBloqueadaException("u"),
                new ValidacionException("Campo", "mensaje"), new ClienteDuplicadoException("0912345675"),
                new RegistroNoEncontradoException("el plan", 9), new AccesoDenegadoException(), new ConexionBDException(3, null)
            };

            Assert.All(todas, e => Assert.IsAssignableFrom<IspException>(e));
            Assert.All(todas, e => Assert.False(string.IsNullOrWhiteSpace(e.Message)));
        }

        [Fact]
        public void Excepciones_ConstructoresEstandar_ConservanLaCausa()
        {
            var causa = new InvalidOperationException("causa");

            Assert.Same(causa, new IspException("m", causa).InnerException);
            Assert.Same(causa, new ConexionBDException("m", causa).InnerException);
            Assert.Same(causa, new CuentaBloqueadaException("u", causa).InnerException);
            Assert.Same(causa, new ContrasenaIncorrectaException("m", causa).InnerException);
            Assert.Equal("La cuenta 'u' está bloqueada por tres intentos fallidos.", new CuentaBloqueadaException("u").Message);
        }
    }
}
