// Archivo:   Unitarias/RegistroErroresArchivoTests.cs
// Propósito: Pruebas del log a archivo (técnica T6): escribe el detalle y no se cae si no puede escribir.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Infraestructura;

namespace SistemaGestionISP.Tests.Unitarias
{
    /// <summary>Pruebas de <see cref="RegistroErroresArchivo"/>.</summary>
    public class RegistroErroresArchivoTests
    {
        [Fact]
        public void Error_EscribeNivelTipoMensajeYCausaEnElArchivoDelDia()
        {
            string carpeta = Path.Combine(Path.GetTempPath(), "isp-log-" + Guid.NewGuid().ToString("N"));
            try
            {
                var registro = new RegistroErroresArchivo(carpeta);

                registro.Error("Base de datos no disponible", new ConexionBDException(3, new TimeoutException("sin respuesta")));
                registro.Informacion("Consola iniciada");

                string contenido = File.ReadAllText(registro.RutaArchivoActual);
                Assert.Contains("[ERROR] Base de datos no disponible | ConexionBDException", contenido);
                Assert.Contains("causa: TimeoutException: sin respuesta", contenido);
                Assert.Contains("[INFO] Consola iniciada", contenido);
            }
            finally
            {
                if (Directory.Exists(carpeta)) Directory.Delete(carpeta, recursive: true);
            }
        }

        [Fact]
        public void Advertencia_SiNoSePuedeEscribir_NoLanzaYAvisaPorLaSalidaDeError()
        {
            // Una «carpeta» que en realidad es un archivo: crear el log falla con IOException.
            string archivo = Path.GetTempFileName();
            var salidaError = new StringWriter();
            var original = Console.Error;
            try
            {
                Console.SetError(salidaError);
                var registro = new RegistroErroresArchivo(archivo);

                registro.Advertencia("evento de prueba");

                Assert.Contains("[REGISTRO] No se pudo escribir el log", salidaError.ToString());
                Assert.Contains("evento de prueba", salidaError.ToString());
            }
            finally
            {
                Console.SetError(original);
                File.Delete(archivo);
            }
        }
    }
}
