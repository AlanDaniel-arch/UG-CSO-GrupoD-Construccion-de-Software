// Archivo:   Unitarias/AuthServiceTests.cs
// Propósito: Pruebas del inicio de sesión: las tres excepciones del foro S6, el bloqueo tras tres
//            intentos (RNF-05), el reinicio del contador y el desbloqueo por el Administrador.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Servicios;
using SistemaGestionISP.Tests.Dobles;

namespace SistemaGestionISP.Tests.Unitarias
{
    /// <summary>Pruebas unitarias de <see cref="AuthService"/> con un repositorio en memoria.</summary>
    public class AuthServiceTests
    {
        // Pocas iteraciones: el algoritmo es el mismo, pero las pruebas corren rápido.
        private static readonly VerificadorClavePbkdf2 Hasher = new(iteraciones: 1_000);

        private static Usuario Cuenta(string nombre, string clave, RolUsuario rol = RolUsuario.Cajero,
            int intentos = 0, bool bloqueada = false, bool activo = true) => new()
            {
                IdUsuario = nombre.Length,
                NombreUsuario = nombre,
                NombreCompleto = "Cuenta de prueba " + nombre,
                ClaveHash = Hasher.GenerarHash(clave),
                Rol = rol,
                IntentosFallidos = intentos,
                Bloqueada = bloqueada,
                Activo = activo
            };

        private static (AuthService Servicio, UsuarioRepositorioEnMemoria Repo) Crear(params Usuario[] cuentas)
        {
            var repo = new UsuarioRepositorioEnMemoria();
            foreach (var c in cuentas) repo.Con(c);
            return (new AuthService(repo, Hasher), repo);
        }

        [Fact]
        public void Autenticar_UsuarioInexistente_LanzaUsuarioNoExistenteException()
        {
            var (auth, repo) = Crear(Cuenta("cajero", "cajero123"));

            var ex = Assert.Throws<UsuarioNoExistenteException>(() => auth.Autenticar("noexiste", "x"));

            Assert.Equal("noexiste", ex.Usuario);
            Assert.IsAssignableFrom<AutenticacionException>(ex);
            Assert.Equal(0, repo.Actualizaciones); // un usuario inexistente no altera ninguna cuenta
        }

        [Fact]
        public void Autenticar_ContrasenaIncorrecta_LanzaExcepcionConIntentosRestantes()
        {
            var (auth, repo) = Crear(Cuenta("cajero", "cajero123"));

            var primero = Assert.Throws<ContrasenaIncorrectaException>(() => auth.Autenticar("cajero", "mala"));
            var segundo = Assert.Throws<ContrasenaIncorrectaException>(() => auth.Autenticar("cajero", "mala"));

            Assert.Equal(2, primero.IntentosRestantes);
            Assert.Equal(1, segundo.IntentosRestantes);
            Assert.Equal(2, repo.BuscarPorNombre("cajero")!.IntentosFallidos);
            Assert.False(repo.BuscarPorNombre("cajero")!.Bloqueada);
        }

        [Fact]
        public void Autenticar_TercerIntentoFallido_BloqueaLaCuentaYLanzaCuentaBloqueadaException()
        {
            var (auth, repo) = Crear(Cuenta("cajero", "cajero123"));
            Assert.Throws<ContrasenaIncorrectaException>(() => auth.Autenticar("cajero", "mala"));
            Assert.Throws<ContrasenaIncorrectaException>(() => auth.Autenticar("cajero", "mala"));

            var ex = Assert.Throws<CuentaBloqueadaException>(() => auth.Autenticar("cajero", "mala"));

            Assert.Equal("cajero", ex.Usuario);
            Assert.True(repo.BuscarPorNombre("cajero")!.Bloqueada);
            Assert.Equal(AuthService.MaxIntentos, repo.BuscarPorNombre("cajero")!.IntentosFallidos);
        }

        [Fact]
        public void Autenticar_CuentaBloqueadaConClaveCorrecta_SigueBloqueada()
        {
            var (auth, _) = Crear(Cuenta("cajero", "cajero123", intentos: 3, bloqueada: true));

            Assert.Throws<CuentaBloqueadaException>(() => auth.Autenticar("cajero", "cajero123"));
        }

        [Fact]
        public void Autenticar_IngresoCorrecto_ReiniciaElContadorDeIntentos()
        {
            var (auth, repo) = Crear(Cuenta("cajero", "cajero123", intentos: 2));

            var usuario = auth.Autenticar("  cajero ", "cajero123");

            Assert.Equal(RolUsuario.Cajero, usuario.Rol);
            Assert.Equal(0, repo.BuscarPorNombre("cajero")!.IntentosFallidos);
        }

        [Fact]
        public void Autenticar_IngresoCorrectoSinIntentosPrevios_NoEscribeEnLaBase()
        {
            var (auth, repo) = Crear(Cuenta("cajero", "cajero123"));

            auth.Autenticar("cajero", "cajero123");

            Assert.Equal(0, repo.Actualizaciones);
        }

        [Fact]
        public void Autenticar_CuentaInactiva_LanzaAccesoDenegadoException()
        {
            var (auth, _) = Crear(Cuenta("gerente", "gerente123", RolUsuario.Gerente, activo: false));

            Assert.Throws<AccesoDenegadoException>(() => auth.Autenticar("gerente", "gerente123"));
        }

        [Fact]
        public void Desbloquear_ComoAdministrador_ReiniciaLaCuentaYPermiteIngresar()
        {
            var admin = Cuenta("admin", "admin123", RolUsuario.Administrador);
            var (auth, repo) = Crear(admin, Cuenta("cajero", "cajero123", intentos: 3, bloqueada: true));

            auth.Desbloquear(admin, "cajero");

            Assert.False(repo.BuscarPorNombre("cajero")!.Bloqueada);
            Assert.Equal(0, repo.BuscarPorNombre("cajero")!.IntentosFallidos);
            Assert.Equal("cajero", auth.Autenticar("cajero", "cajero123").NombreUsuario);
        }

        [Theory]
        [InlineData(RolUsuario.Gerente)]
        [InlineData(RolUsuario.Secretario)]
        [InlineData(RolUsuario.Cajero)]
        [InlineData(RolUsuario.Tecnico)]
        public void Desbloquear_SinSerAdministrador_LanzaAccesoDenegadoException(RolUsuario rol)
        {
            var solicitante = Cuenta("otro", "x", rol);
            var (auth, repo) = Crear(solicitante, Cuenta("cajero", "cajero123", intentos: 3, bloqueada: true));

            Assert.Throws<AccesoDenegadoException>(() => auth.Desbloquear(solicitante, "cajero"));
            Assert.True(repo.BuscarPorNombre("cajero")!.Bloqueada);
        }

        [Fact]
        public void Desbloquear_CuentaInexistente_LanzaUsuarioNoExistenteException()
        {
            var admin = Cuenta("admin", "admin123", RolUsuario.Administrador);
            var (auth, _) = Crear(admin);

            Assert.Throws<UsuarioNoExistenteException>(() => auth.Desbloquear(admin, "fantasma"));
        }
    }
}
