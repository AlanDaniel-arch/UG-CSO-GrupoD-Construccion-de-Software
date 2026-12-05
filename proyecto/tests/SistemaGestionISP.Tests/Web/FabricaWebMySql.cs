// Archivo:   Web/FabricaWebMySql.cs
// Propósito: Arranca la aplicación web completa contra la base MySQL de prueba (isp_gestion_test).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using SistemaGestionISP.Data;
using SistemaGestionISP.Infraestructura;
using SistemaGestionISP.Tests.Dobles;
using SistemaGestionISP.Tests.Integracion;

namespace SistemaGestionISP.Tests.Web
{
    /// <summary>
    /// Aplicación web con sus repositorios MySQL reales; solo se cambia la conexión (a la base de prueba) y el
    /// log (a memoria). Es la prueba de integración de punta a punta: vista → controlador → servicio → MySQL.
    /// </summary>
    public class FabricaWebMySql : WebApplicationFactory<SistemaGestionISP.Web.Program>
    {
        private readonly BaseDatosPruebaFixture bd;

        /// <summary>Log en memoria.</summary>
        public RegistroEnMemoria Registro { get; } = new();

        /// <summary>Usa la base de prueba compartida.</summary>
        /// <param name="bd">Base de prueba creada desde el script del repositorio.</param>
        public FabricaWebMySql(BaseDatosPruebaFixture bd) => this.bd = bd;

        /// <inheritdoc />
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureTestServices(s =>
            {
                s.AddSingleton<IConexionBD>(bd.Conexion);
                s.AddSingleton<IRegistroErrores>(Registro);
            });
        }
    }
}
