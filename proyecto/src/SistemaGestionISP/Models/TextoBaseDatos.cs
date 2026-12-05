// Archivo:   Models/TextoBaseDatos.cs
// Propósito: Conversión entre los enums del dominio y los valores ENUM de MySQL que llevan espacios o tildes.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.ComponentModel;
using System.Reflection;

namespace SistemaGestionISP.Models
{
    /// <summary>
    /// Traduce un enum al texto que guarda MySQL y viceversa. Si el miembro tiene
    /// <see cref="DescriptionAttribute"/> (por ejemplo «En proceso» o «Depósito») se usa ese texto;
    /// si no, el nombre del miembro. Así se eliminan las cadenas mágicas repetidas (olor V2-3).
    /// </summary>
    public static class TextoBaseDatos
    {
        /// <summary>Texto que se guarda en la base para el valor del enum.</summary>
        /// <typeparam name="T">Tipo enum.</typeparam>
        /// <param name="valor">Valor del enum.</param>
        /// <returns>Texto del ENUM de MySQL.</returns>
        public static string ATexto<T>(this T valor) where T : struct, Enum
        {
            var miembro = typeof(T).GetField(valor.ToString());
            return miembro?.GetCustomAttribute<DescriptionAttribute>()?.Description ?? valor.ToString();
        }

        /// <summary>Convierte el texto de la base al enum (sin distinguir mayúsculas).</summary>
        /// <typeparam name="T">Tipo enum.</typeparam>
        /// <param name="texto">Valor leído de MySQL.</param>
        /// <returns>El valor del enum.</returns>
        /// <exception cref="ArgumentException">Si el texto no corresponde a ningún valor.</exception>
        public static T Desde<T>(string texto) where T : struct, Enum
        {
            foreach (T valor in Enum.GetValues<T>())
            {
                if (string.Equals(valor.ATexto(), texto, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(valor.ToString(), texto, StringComparison.OrdinalIgnoreCase))
                {
                    return valor;
                }
            }
            throw new ArgumentException($"El valor '{texto}' no corresponde a {typeof(T).Name}.", nameof(texto));
        }
    }
}
