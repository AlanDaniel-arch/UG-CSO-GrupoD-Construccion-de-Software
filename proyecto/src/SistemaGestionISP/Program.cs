// Archivo:   Program.cs
// Propósito: Punto de entrada: raíz de composición de las dependencias y último nivel de captura de errores.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Consola;
using SistemaGestionISP.Data;
using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Infraestructura;
using SistemaGestionISP.Repositories;
using SistemaGestionISP.Servicios;

namespace SistemaGestionISP
{
    /// <summary>
    /// Punto de entrada de la consola de verificación. Crea las dependencias (inyección manual, el
    /// mismo papel que tendrá el contenedor de ASP.NET Core, V2 §7.2) y captura los errores de
    /// arranque, como la falta de la variable ISP_DB_CONNECTION.
    /// <para>Uso adicional: <c>dotnet run -- --generar-hash CLAVE</c> imprime el hash PBKDF2 de una
    /// contraseña, para preparar los datos iniciales de la tabla usuarios.</para>
    /// </summary>
    internal static class Program
    {
        private const int SalidaCorrecta = 0;
        private const int SalidaErrorInesperado = 1;
        private const int SalidaErrorConfiguracion = 2;

        /// <summary>Arranca la aplicación y devuelve el código de salida del proceso.</summary>
        private static int Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--generar-hash")
            {
                return GenerarHash(args);
            }

            var registro = new RegistroErroresArchivo(Path.Combine(Directory.GetCurrentDirectory(), "logs"));
            try
            {
                var menu = Componer(registro);
                registro.Informacion("Consola iniciada");
                menu.Ejecutar();
                registro.Informacion("Consola cerrada por el usuario");
                return SalidaCorrecta;
            }
            catch (ConexionBDException ex)
            {
                registro.Error("No se pudo configurar la conexión a la base de datos", ex);
                Console.WriteLine($"[CONFIGURACIÓN] {ex.Message}");
                return SalidaErrorConfiguracion;
            }
            catch (Exception ex)
            {
                // Último nivel: nada termina el proceso sin dejar rastro en el log.
                registro.Error("Error fatal no controlado", ex);
                Console.WriteLine("[ERROR FATAL] La aplicación no pudo continuar. El detalle quedó registrado en la carpeta logs/.");
                return SalidaErrorInesperado;
            }
        }

        /// <summary>Raíz de composición: aquí se crean las dependencias y se entregan a quien las usa.</summary>
        private static MenuConsola Componer(IRegistroErrores registro)
        {
            IConexionBD conexion = new ConexionBD(alReintentar: (intento, ex) =>
            {
                registro.Advertencia($"Intento {intento} de {ConexionBD.MaxIntentos} de conexión a MySQL fallido", ex);
                Console.WriteLine($"[AVISO] MySQL no responde (intento {intento} de {ConexionBD.MaxIntentos}); reintentando...");
            });

            // Un solo repositorio implementa las dos interfaces segregadas de facturación (V2 §7.2 «I»).
            var repositorioFacturas = new FacturaRepositorioMySql(conexion);
            return new MenuConsola(
                new AuthService(new UsuarioRepositorioMySql(conexion), new VerificadorClavePbkdf2()),
                new ClienteService(new ClienteRepositorioMySql(conexion)),
                new CatalogoService(new PlanRepositorioMySql(conexion), new ServicioRepositorioMySql(conexion)),
                new FacturaService(repositorioFacturas, repositorioFacturas),
                new EquipoService(new EquipoRepositorioMySql(conexion)),
                new SoporteService(new SoporteRepositorioMySql(conexion)),
                registro);
        }

        /// <summary>Imprime el hash PBKDF2 de la contraseña recibida (utilidad para los datos iniciales).</summary>
        private static int GenerarHash(string[] args)
        {
            if (args.Length < 2 || string.IsNullOrEmpty(args[1]))
            {
                Console.WriteLine("Uso: dotnet run --project proyecto/src/SistemaGestionISP -- --generar-hash CLAVE");
                return SalidaErrorConfiguracion;
            }
            Console.WriteLine(new VerificadorClavePbkdf2().GenerarHash(args[1]));
            return SalidaCorrecta;
        }
    }
}
