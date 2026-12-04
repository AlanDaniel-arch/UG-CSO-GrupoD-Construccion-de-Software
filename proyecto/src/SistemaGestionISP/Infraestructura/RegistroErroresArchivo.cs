// Archivo:   Infraestructura/RegistroErroresArchivo.cs
// Propósito: Log simple a archivo de texto (logs/isp_AAAAMMDD.log), excluido del repositorio por .gitignore.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Globalization;
using System.Text;

namespace SistemaGestionISP.Infraestructura
{
    /// <summary>
    /// Escribe una línea por evento en <c>logs/isp_AAAAMMDD.log</c>. Si el archivo no se puede escribir
    /// (disco lleno, carpeta sin permisos), el aviso pasa a la salida de error de la consola: el fallo
    /// del registro nunca detiene la aplicación ni se pierde en silencio.
    /// </summary>
    public class RegistroErroresArchivo : IRegistroErrores
    {
        private readonly string carpeta;
        private readonly object candado = new();

        /// <summary>Crea el registro en la carpeta indicada (se crea si no existe).</summary>
        /// <param name="carpeta">Carpeta de los archivos de log.</param>
        public RegistroErroresArchivo(string carpeta)
        {
            this.carpeta = carpeta;
        }

        /// <summary>Ruta del archivo de log del día.</summary>
        public string RutaArchivoActual =>
            Path.Combine(carpeta, $"isp_{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.log");

        /// <inheritdoc />
        public void Informacion(string mensaje) => Escribir("INFO", mensaje, null);

        /// <inheritdoc />
        public void Advertencia(string mensaje, Exception? excepcion = null) => Escribir("ADVERTENCIA", mensaje, excepcion);

        /// <inheritdoc />
        public void Error(string mensaje, Exception? excepcion = null) => Escribir("ERROR", mensaje, excepcion);

        private void Escribir(string nivel, string mensaje, Exception? excepcion)
        {
            var linea = new StringBuilder()
                .Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture))
                .Append(" [").Append(nivel).Append("] ").Append(mensaje);
            if (excepcion is not null)
            {
                linea.Append(" | ").Append(excepcion.GetType().Name).Append(": ").Append(excepcion.Message);
                if (excepcion.InnerException is not null)
                {
                    linea.Append(" | causa: ").Append(excepcion.InnerException.GetType().Name)
                         .Append(": ").Append(excepcion.InnerException.Message);
                }
                if (nivel == "ERROR" && excepcion.StackTrace is not null)
                {
                    linea.AppendLine().Append(excepcion.StackTrace);
                }
            }

            try
            {
                lock (candado)
                {
                    Directory.CreateDirectory(carpeta);
                    File.AppendAllText(RutaArchivoActual, linea.AppendLine().ToString(), Encoding.UTF8);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Console.Error.WriteLine($"[REGISTRO] No se pudo escribir el log ({ex.Message}). Evento: {linea}");
            }
        }
    }
}
