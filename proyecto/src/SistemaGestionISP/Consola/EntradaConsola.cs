// Archivo:   Consola/EntradaConsola.cs
// Propósito: Lectura segura de datos desde la consola (texto, números, fechas, contraseñas), separada del menú.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Globalization;
using System.Text;
using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Consola
{
    /// <summary>
    /// Entrada de datos de la consola de verificación. Se separó de <see cref="MenuConsola"/> (Extract Class)
    /// para que el menú solo coordine opciones. Los datos mal escritos se convierten en
    /// <see cref="ValidacionException"/>, que el menú captura y explica al usuario.
    /// </summary>
    public static class EntradaConsola
    {
        private const char MarcaBom = (char)0xFEFF;
        private static readonly CultureInfo Cultura = CultureInfo.InvariantCulture;

        /// <summary>Muestra un mensaje y devuelve lo que el usuario escribe (nunca nulo).</summary>
        /// <param name="mensaje">Indicación para el usuario.</param>
        /// <returns>Texto sin espacios externos.</returns>
        public static string Texto(string mensaje)
        {
            Console.Write(mensaje);
            return Normalizar(Console.ReadLine() ?? string.Empty);
        }

        /// <summary>Lee un número entero o lanza <see cref="ValidacionException"/>.</summary>
        /// <param name="mensaje">Indicación para el usuario.</param>
        /// <param name="campo">Nombre del campo, para el mensaje de error.</param>
        /// <returns>El número leído.</returns>
        public static int Entero(string mensaje, string campo)
        {
            return int.TryParse(Texto(mensaje), out int valor)
                ? valor
                : throw new ValidacionException(campo, "Debe ser un número entero.");
        }

        /// <summary>Lee un entero opcional (vacío = <c>null</c>).</summary>
        /// <param name="mensaje">Indicación para el usuario.</param>
        /// <param name="campo">Nombre del campo, para el mensaje de error.</param>
        /// <returns>El número o <c>null</c>.</returns>
        public static int? EnteroOpcional(string mensaje, string campo)
        {
            string texto = Texto(mensaje);
            if (texto.Length == 0) return null;
            return int.TryParse(texto, out int valor) ? valor : throw new ValidacionException(campo, "Debe ser un número entero o quedar vacío.");
        }

        /// <summary>Lee un valor monetario con punto o coma decimal.</summary>
        /// <param name="mensaje">Indicación para el usuario.</param>
        /// <param name="campo">Nombre del campo, para el mensaje de error.</param>
        /// <returns>El valor leído.</returns>
        public static decimal Decimal(string mensaje, string campo)
        {
            string texto = Texto(mensaje).Replace(',', '.');
            return decimal.TryParse(texto, NumberStyles.Number, Cultura, out decimal valor)
                ? valor
                : throw new ValidacionException(campo, "Debe ser un número, por ejemplo 35.50.");
        }

        /// <summary>Lee una fecha AAAA-MM-DD; vacío equivale a la fecha indicada por defecto.</summary>
        /// <param name="mensaje">Indicación para el usuario.</param>
        /// <param name="campo">Nombre del campo, para el mensaje de error.</param>
        /// <param name="porDefecto">Fecha que se usa si se deja vacío.</param>
        /// <returns>La fecha leída.</returns>
        public static DateTime Fecha(string mensaje, string campo, DateTime porDefecto)
        {
            string texto = Texto(mensaje);
            if (texto.Length == 0) return porDefecto;
            return DateTime.TryParseExact(texto, "yyyy-MM-dd", Cultura, DateTimeStyles.None, out DateTime fecha)
                ? fecha
                : throw new ValidacionException(campo, "Use el formato AAAA-MM-DD.");
        }

        /// <summary>Lee el nombre de un valor de enum (sin distinguir mayúsculas; admite espacios).</summary>
        /// <typeparam name="T">Tipo enum.</typeparam>
        /// <param name="mensaje">Indicación para el usuario.</param>
        /// <param name="campo">Nombre del campo, para el mensaje de error.</param>
        /// <returns>El valor elegido.</returns>
        public static T Opcion<T>(string mensaje, string campo) where T : struct, Enum
        {
            string texto = Texto(mensaje);
            if (!int.TryParse(texto, out _)) // un número no se acepta como valor del enum
            {
                foreach (T valor in Enum.GetValues<T>())
                {
                    if (string.Equals(valor.ATexto(), texto, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(valor.ToString(), texto.Replace(" ", string.Empty), StringComparison.OrdinalIgnoreCase))
                    {
                        return valor;
                    }
                }
            }
            throw new ValidacionException(campo,
                $"Valor no permitido. Use: {string.Join(", ", Enum.GetValues<T>().Select(e => e.ATexto()))}.");
        }

        /// <summary>Lee la contraseña mostrando asteriscos; con la entrada redirigida la lee como texto.</summary>
        /// <param name="mensaje">Indicación para el usuario.</param>
        /// <returns>La contraseña escrita.</returns>
        public static string Clave(string mensaje)
        {
            Console.Write(mensaje);
            if (Console.IsInputRedirected)
            {
                return Console.ReadLine() ?? string.Empty;
            }

            var clave = new StringBuilder();
            ConsoleKeyInfo tecla;
            while ((tecla = Console.ReadKey(intercept: true)).Key != ConsoleKey.Enter)
            {
                if (tecla.Key == ConsoleKey.Backspace && clave.Length > 0)
                {
                    clave.Length--;
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(tecla.KeyChar))
                {
                    clave.Append(tecla.KeyChar);
                    Console.Write('*');
                }
            }
            Console.WriteLine();
            return clave.ToString();
        }

        /// <summary>
        /// Lee una línea de opción del menú. Devuelve <c>null</c> si la entrada terminó (ejecución
        /// redirigida), para que el menú salga en lugar de quedar en un bucle infinito.
        /// </summary>
        /// <returns>El número escrito, -1 si no es un número, o <c>null</c> al final de la entrada.</returns>
        public static int? LineaDeOpcion()
        {
            string? linea = Console.ReadLine();
            if (linea is null) return null;
            return int.TryParse(Normalizar(linea), out int valor) ? valor : -1;
        }

        /// <summary>Espera una tecla (solo con teclado real; con entrada redirigida ReadKey lanzaría excepción).</summary>
        public static void Pausar()
        {
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            if (!Console.IsInputRedirected)
            {
                Console.ReadKey(intercept: true);
            }
        }

        /// <summary>Quita espacios y la marca BOM que algunas consolas anteponen a la entrada redirigida.</summary>
        /// <param name="texto">Texto leído.</param>
        /// <returns>Texto normalizado.</returns>
        public static string Normalizar(string texto) => texto.Trim().Trim(MarcaBom).Trim();
    }
}
