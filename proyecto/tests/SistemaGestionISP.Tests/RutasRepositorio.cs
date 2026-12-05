// Archivo:   RutasRepositorio.cs
// Propósito: Localiza archivos del repositorio (por ejemplo, el script SQL) desde la carpeta de salida de las pruebas.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Tests
{
    /// <summary>Rutas de archivos del repositorio usados por las pruebas.</summary>
    public static class RutasRepositorio
    {
        /// <summary>Ruta de <c>proyecto/database/base_datos_isp.sql</c>, buscada hacia arriba desde bin/.</summary>
        /// <returns>Ruta absoluta del script.</returns>
        public static string ScriptBaseDatos()
        {
            var carpeta = new DirectoryInfo(AppContext.BaseDirectory);
            while (carpeta is not null)
            {
                string candidato = Path.Combine(carpeta.FullName, "proyecto", "database", "base_datos_isp.sql");
                if (File.Exists(candidato)) return candidato;
                carpeta = carpeta.Parent;
            }
            throw new FileNotFoundException("No se encontró proyecto/database/base_datos_isp.sql desde " + AppContext.BaseDirectory);
        }
    }
}
