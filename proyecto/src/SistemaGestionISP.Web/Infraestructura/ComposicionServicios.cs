// Archivo:   Infraestructura/ComposicionServicios.cs
// Propósito: Registra en el contenedor de ASP.NET Core las capas de datos y de negocio del proyecto SistemaGestionISP.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Data;
using SistemaGestionISP.Infraestructura;
using SistemaGestionISP.Repositories;
using SistemaGestionISP.Servicios;

namespace SistemaGestionISP.Web.Infraestructura
{
    /// <summary>
    /// Raíz de composición de la web (V2 §7.2 «D»): los controladores reciben servicios y los servicios reciben
    /// interfaces de repositorio. Es el mismo grafo que arma a mano <c>Program.Componer</c> en la consola, así
    /// no hay lógica duplicada entre las dos presentaciones.
    /// </summary>
    public static class ComposicionServicios
    {
        /// <summary>Registra el log, la conexión, los repositorios y los servicios.</summary>
        /// <param name="servicios">Colección de servicios de la aplicación.</param>
        /// <param name="raizContenido">Carpeta raíz de la aplicación (ahí se crea <c>logs/</c>).</param>
        /// <returns>La misma colección, para encadenar.</returns>
        public static IServiceCollection AgregarIspManager(this IServiceCollection servicios, string raizContenido)
        {
            servicios.AddSingleton<IRegistroErrores>(_ => new RegistroErroresArchivo(Path.Combine(raizContenido, "logs")));

            // La conexión se crea al primer uso: si falta ISP_DB_CONNECTION, la aplicación arranca igual y la
            // ConexionBDException llega al filtro de excepciones, que muestra una página amigable (503).
            servicios.AddSingleton<IConexionBD>(sp =>
            {
                var registro = sp.GetRequiredService<IRegistroErrores>();
                return new ConexionBD(alReintentar: (intento, ex) =>
                    registro.Advertencia($"Intento {intento} de {ConexionBD.MaxIntentos} de conexión a MySQL fallido", ex));
            });

            // Repositorios (sin estado: una conexión por operación). Un solo objeto implementa las dos
            // interfaces segregadas de facturación (V2 §7.2 «I»).
            servicios.AddScoped<IUsuarioRepositorio, UsuarioRepositorioMySql>();
            servicios.AddScoped<IClienteRepositorio, ClienteRepositorioMySql>();
            servicios.AddScoped<IPlanRepositorio, PlanRepositorioMySql>();
            servicios.AddScoped<IServicioRepositorio, ServicioRepositorioMySql>();
            servicios.AddScoped<FacturaRepositorioMySql>();
            servicios.AddScoped<IConsultaFacturas>(sp => sp.GetRequiredService<FacturaRepositorioMySql>());
            servicios.AddScoped<IRegistroFacturas>(sp => sp.GetRequiredService<FacturaRepositorioMySql>());
            servicios.AddScoped<IEquipoRepositorio, EquipoRepositorioMySql>();
            servicios.AddScoped<ISoporteRepositorio, SoporteRepositorioMySql>();
            servicios.AddScoped<IContactoRepositorio, ContactoRepositorioMySql>();
            servicios.AddScoped<IPanelRepositorio, PanelRepositorioMySql>();

            // Servicios de negocio (los mismos de la consola).
            servicios.AddSingleton<IVerificadorClave, VerificadorClavePbkdf2>();
            servicios.AddScoped<AuthService>();
            servicios.AddScoped<ClienteService>();
            servicios.AddScoped(sp => new CatalogoService(sp.GetRequiredService<IPlanRepositorio>(), sp.GetRequiredService<IServicioRepositorio>()));
            servicios.AddScoped(sp => new FacturaService(sp.GetRequiredService<IConsultaFacturas>(), sp.GetRequiredService<IRegistroFacturas>()));
            servicios.AddScoped<EquipoService>();
            servicios.AddScoped(sp => new SoporteService(sp.GetRequiredService<ISoporteRepositorio>()));
            servicios.AddScoped<ContactoService>();
            servicios.AddScoped(sp => new PanelService(sp.GetRequiredService<IPanelRepositorio>(), sp.GetRequiredService<IRegistroFacturas>()));
            return servicios;
        }
    }
}
