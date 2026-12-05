// Archivo:   Web/FabricaWeb.cs
// Propósito: Arranca la aplicación web real en memoria (WebApplicationFactory) con repositorios dobles en memoria.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using SistemaGestionISP.Infraestructura;
using SistemaGestionISP.Models;
using SistemaGestionISP.Repositories;
using SistemaGestionISP.Servicios;
using SistemaGestionISP.Tests.Dobles;

namespace SistemaGestionISP.Tests.Web
{
    /// <summary>
    /// Aplicación web completa (rutas, filtros, autenticación, antifalsificación y vistas) con los repositorios
    /// reemplazados por dobles en memoria: así se prueba la capa web sin MySQL. Cada prueba crea su propia fábrica,
    /// de modo que los datos no se comparten entre pruebas.
    /// </summary>
    public class FabricaWeb : WebApplicationFactory<SistemaGestionISP.Web.Program>
    {
        /// <summary>Clave de todas las cuentas de prueba.</summary>
        public const string Clave = "Clave-Prueba-1";

        private static readonly VerificadorClavePbkdf2 Hasher = new();
        private static readonly string HashClave = Hasher.GenerarHash(Clave); // se calcula una sola vez (PBKDF2 es lento a propósito)

        /// <summary>Cuentas: admin, gerente, secretario, cajero y tecnico (un rol cada una).</summary>
        public UsuarioRepositorioEnMemoria Usuarios { get; } = new();
        /// <summary>Log en memoria.</summary>
        public RegistroEnMemoria Registro { get; } = new();
        /// <summary>Clientes y contratos.</summary>
        public ClienteRepositorioEnMemoria Clientes { get; } = new();
        /// <summary>Planes y servicios.</summary>
        public CatalogoEnMemoria Catalogo { get; } = new();
        /// <summary>Facturas y pagos.</summary>
        public FacturasEnMemoria Facturas { get; } = new();
        /// <summary>Equipos.</summary>
        public EquiposEnMemoria Equipos { get; } = new();
        /// <summary>Solicitudes de soporte.</summary>
        public SoporteEnMemoria Soporte { get; } = new();
        /// <summary>Contacto (RF-23).</summary>
        public ContactoEnMemoria Contacto { get; } = new();
        /// <summary>Panel (RF-24).</summary>
        public PanelEnMemoria Panel { get; } = new();

        /// <summary>Si no es <c>null</c>, reemplaza al repositorio de usuarios (por ejemplo, uno que simula MySQL caído).</summary>
        public IUsuarioRepositorio? UsuariosAlternativos { get; set; }

        /// <summary>Crea la fábrica con una cuenta activa por rol.</summary>
        public FabricaWeb()
        {
            foreach (var rol in Enum.GetValues<RolUsuario>())
            {
                string nombre = rol == RolUsuario.Administrador ? "admin" : rol.ToString().ToLowerInvariant();
                Usuarios.Con(new Usuario
                {
                    IdUsuario = (int)rol + 1,
                    NombreUsuario = nombre,
                    NombreCompleto = $"Cuenta {rol.ABaseDeDatos()}",
                    ClaveHash = HashClave,
                    Rol = rol
                });
            }
        }

        /// <inheritdoc />
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureTestServices(s =>
            {
                // La última registración gana: los servicios reales reciben estos dobles.
                s.AddSingleton<IRegistroErrores>(Registro);
                s.AddSingleton(UsuariosAlternativos ?? Usuarios);
                s.AddSingleton<IClienteRepositorio>(Clientes);
                s.AddSingleton<IPlanRepositorio>(Catalogo);
                s.AddSingleton<IServicioRepositorio>(Catalogo);
                s.AddSingleton<IConsultaFacturas>(Facturas);
                s.AddSingleton<IRegistroFacturas>(Facturas);
                s.AddSingleton<IEquipoRepositorio>(Equipos);
                s.AddSingleton<ISoporteRepositorio>(Soporte);
                s.AddSingleton<IContactoRepositorio>(Contacto);
                s.AddSingleton<IPanelRepositorio>(Panel);
            });
        }
    }
}
