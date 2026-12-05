// Archivo:   Integracion/DatosUnicos.cs
// Propósito: Datos de prueba que no se repiten entre pruebas de integración (cédulas válidas, sufijos).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Tests.Integracion
{
    /// <summary>
    /// Genera valores únicos dentro de una ejecución, para que cada prueba cree sus propios registros en la base
    /// compartida y no dependa del orden de ejecución ni choque con las restricciones UNIQUE.
    /// </summary>
    public static class DatosUnicos
    {
        private static int secuencia = 100;

        /// <summary>Número siguiente de la secuencia (seguro entre hilos).</summary>
        /// <returns>Entero creciente.</returns>
        public static int Siguiente() => Interlocked.Increment(ref secuencia);

        /// <summary>Cédula de Guayas (09) con dígito verificador módulo 10 válido.</summary>
        /// <returns>Cédula de 10 dígitos.</returns>
        public static string Cedula()
        {
            string baseNueve = "09" + Siguiente().ToString("0000000", System.Globalization.CultureInfo.InvariantCulture);
            int suma = 0;
            for (int i = 0; i < 9; i++)
            {
                int v = (baseNueve[i] - '0') * (i % 2 == 0 ? 2 : 1);
                suma += v > 9 ? v - 9 : v;
            }
            return baseNueve + ((10 - suma % 10) % 10);
        }
    }
}
