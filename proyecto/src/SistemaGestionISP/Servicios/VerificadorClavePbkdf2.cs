// Archivo:   Servicios/VerificadorClavePbkdf2.cs
// Propósito: Hash de contraseñas con PBKDF2-SHA256 y sal aleatoria, incluido en .NET (sin paquetes externos).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using SistemaGestionISP.Excepciones;

namespace SistemaGestionISP.Servicios
{
    /// <summary>
    /// Implementación de <see cref="IVerificadorClave"/> con PBKDF2 (RFC 8018) sobre HMAC-SHA256,
    /// 100 000 iteraciones y sal aleatoria de 16 bytes. Formato almacenado:
    /// <c>pbkdf2-sha256$iteraciones$sal-base64$hash-base64</c>. Reemplaza al SHA2 sin sal del
    /// script original (hallazgo D2 de Code_Smells_y_Refactorizacion.md).
    /// </summary>
    public class VerificadorClavePbkdf2 : IVerificadorClave
    {
        private const string Prefijo = "pbkdf2-sha256";
        private const int BytesSal = 16;
        private const int BytesHash = 32;

        /// <summary>Iteraciones por defecto (costo de cada verificación frente a ataques de fuerza bruta).</summary>
        public const int IteracionesPorDefecto = 100_000;

        private readonly int iteraciones;

        /// <summary>Crea el verificador.</summary>
        /// <param name="iteraciones">Iteraciones de PBKDF2 para los hashes nuevos.</param>
        public VerificadorClavePbkdf2(int iteraciones = IteracionesPorDefecto)
        {
            if (iteraciones < 1) throw new ArgumentOutOfRangeException(nameof(iteraciones));
            this.iteraciones = iteraciones;
        }

        /// <inheritdoc />
        public string GenerarHash(string clave)
        {
            ArgumentNullException.ThrowIfNull(clave);
            byte[] sal = RandomNumberGenerator.GetBytes(BytesSal);
            byte[] hash = Derivar(clave, sal, iteraciones);
            return string.Join('$', Prefijo, iteraciones.ToString(CultureInfo.InvariantCulture),
                Convert.ToBase64String(sal), Convert.ToBase64String(hash));
        }

        /// <inheritdoc />
        /// <exception cref="IspException">Si el hash almacenado no tiene el formato PBKDF2 (dato corrupto
        /// o heredado del SHA2 anterior): es un fallo de datos, no un intento fallido del usuario.</exception>
        public bool Verificar(string clave, string hashAlmacenado)
        {
            string[] partes = (hashAlmacenado ?? string.Empty).Split('$');
            if (partes.Length != 4 || partes[0] != Prefijo
                || !int.TryParse(partes[1], NumberStyles.None, CultureInfo.InvariantCulture, out int iter) || iter < 1)
            {
                throw new IspException("El hash de la contraseña almacenado no tiene el formato PBKDF2 esperado. Ejecute el script actualizado de la base de datos.");
            }

            try
            {
                byte[] sal = Convert.FromBase64String(partes[2]);
                byte[] esperado = Convert.FromBase64String(partes[3]);
                byte[] calculado = Derivar(clave ?? string.Empty, sal, iter, esperado.Length);
                // Comparación en tiempo constante: no filtra por cuánto tiempo tarda qué parte coincide.
                return CryptographicOperations.FixedTimeEquals(calculado, esperado);
            }
            catch (FormatException ex)
            {
                throw new IspException("El hash de la contraseña almacenado está dañado (Base64 inválido).", ex);
            }
        }

        private static byte[] Derivar(string clave, byte[] sal, int iteraciones, int longitud = BytesHash)
        {
            return Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(clave), sal, iteraciones,
                HashAlgorithmName.SHA256, longitud);
        }
    }
}
