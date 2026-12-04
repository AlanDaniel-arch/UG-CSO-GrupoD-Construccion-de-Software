// Archivo:   Servicios/ValidadorCliente.cs
// Propósito: Validación defensiva de los datos del cliente antes de llegar a MySQL (prevención de fallos).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
// Autoría:   Jefferson Olvera (algoritmo de la cédula y estructura, rama jefferson/u1-s6-tolerancia-fallos);
//            adaptado al modelo del V2 (Identificacion = cédula o RUC, NombresApellidos, Correo, EstadoServicio).

using System.Text.RegularExpressions;
using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Servicios
{
    /// <summary>
    /// Validación de la entrada (programación defensiva). Es detección preventiva de fallos:
    /// las restricciones se comprueban antes de cambiar la base de datos, así un dato incorrecto
    /// nunca llega a MySQL. El dígito verificador de la cédula detecta errores de digitación por
    /// redundancia. Los límites de longitud coinciden con las columnas de la tabla <c>clientes</c>.
    /// </summary>
    public static class ValidadorCliente
    {
        private const int MaxNombres = 150;    // clientes.nombres_apellidos VARCHAR(150)
        private const int MaxDireccion = 255;  // clientes.direccion VARCHAR(255)
        private const int MaxCorreo = 120;     // clientes.correo VARCHAR(120)

        private static readonly Regex SoloDigitos10 = new(@"^\d{10}$");
        private static readonly Regex SoloDigitos13 = new(@"^\d{13}$");
        private static readonly Regex FormatoTelefono = new(@"^\d{7,15}$");
        private static readonly Regex FormatoCorreo = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        /// <summary>
        /// Valida todos los campos de un cliente y lanza <see cref="ValidacionException"/> con el
        /// campo que debe corregirse si alguno falla (RNF-02).
        /// </summary>
        /// <param name="cliente">Cliente a validar.</param>
        /// <exception cref="ValidacionException">Si algún campo no cumple su regla.</exception>
        public static void Validar(Cliente cliente)
        {
            ArgumentNullException.ThrowIfNull(cliente);

            ValidarIdentificacion(cliente.Identificacion);
            ValidarTexto("Nombres y apellidos", cliente.NombresApellidos, MaxNombres);
            ValidarTexto("Dirección", cliente.Direccion, MaxDireccion);

            if (string.IsNullOrWhiteSpace(cliente.Telefono) || !FormatoTelefono.IsMatch(cliente.Telefono))
                throw new ValidacionException("Teléfono", "Debe contener entre 7 y 15 dígitos numéricos.");

            ValidarTexto("Correo", cliente.Correo, MaxCorreo);
            if (!FormatoCorreo.IsMatch(cliente.Correo))
                throw new ValidacionException("Correo", "No tiene el formato usuario@dominio.ext.");

            if (cliente.FechaRegistro.Date > DateTime.Today)
                throw new ValidacionException("Fecha de registro", "No puede ser una fecha futura.");
        }

        /// <summary>
        /// Valida una identificación ecuatoriana: cédula de 10 dígitos o RUC de persona natural de
        /// 13 dígitos (cédula válida seguida de «001»). Los RUC de sociedades (tercer dígito 6 o 9)
        /// usan otro algoritmo y quedan fuera del alcance del primer parcial.
        /// </summary>
        /// <param name="identificacion">Cédula o RUC.</param>
        /// <param name="detalle">Motivo técnico del rechazo (vacío si es válida); no se muestra al usuario.</param>
        /// <returns><c>true</c> si la identificación es válida.</returns>
        public static bool TryValidarIdentificacion(string? identificacion, out string detalle)
        {
            if (identificacion is not null && SoloDigitos13.IsMatch(identificacion))
            {
                if (!identificacion.EndsWith("001", StringComparison.Ordinal))
                {
                    detalle = "Un RUC de persona natural termina en 001.";
                    return false;
                }
                return TryValidarCedula(identificacion[..10], out detalle);
            }
            return TryValidarCedula(identificacion, out detalle);
        }

        /// <summary>
        /// Valida una cédula ecuatoriana: 10 dígitos, provincia de 01 a 24 (o 30), tercer dígito
        /// de 0 a 5 y dígito verificador por módulo 10. Sigue el patrón Try de .NET: devuelve si es
        /// válida y, aparte, el motivo técnico en <paramref name="detalle"/> (vacío si es válida).
        /// </summary>
        /// <param name="cedula">Cédula a validar.</param>
        /// <param name="detalle">Motivo técnico del rechazo.</param>
        /// <returns><c>true</c> si la cédula es válida.</returns>
        public static bool TryValidarCedula(string? cedula, out string detalle)
        {
            detalle = string.Empty;

            if (string.IsNullOrWhiteSpace(cedula))
            {
                detalle = "La cédula está vacía.";
                return false;
            }

            if (!SoloDigitos10.IsMatch(cedula))
            {
                detalle = "No tiene exactamente 10 dígitos numéricos.";
                return false;
            }

            int provincia = int.Parse(cedula[..2]);
            if ((provincia < 1 || provincia > 24) && provincia != 30)
            {
                detalle = "El código de provincia (dos primeros dígitos) no existe.";
                return false;
            }

            if (cedula[2] - '0' > 5)
            {
                detalle = "El tercer dígito no corresponde a una persona natural.";
                return false;
            }

            int suma = 0;
            for (int i = 0; i < 9; i++)
            {
                int valor = (cedula[i] - '0') * (i % 2 == 0 ? 2 : 1);
                suma += valor > 9 ? valor - 9 : valor;
            }
            int verificador = (10 - suma % 10) % 10;

            if (verificador != cedula[9] - '0')
            {
                detalle = "El dígito verificador no coincide.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Igual que <see cref="TryValidarIdentificacion"/>, pero lanza <see cref="ValidacionException"/>
        /// si no es válida. Al usuario solo se le dice que no es válida, sin el motivo técnico.
        /// </summary>
        /// <param name="identificacion">Cédula o RUC.</param>
        /// <exception cref="ValidacionException">Si la identificación no es válida.</exception>
        public static void ValidarIdentificacion(string? identificacion)
        {
            if (!TryValidarIdentificacion(identificacion, out _))
                throw new ValidacionException("Cédula o RUC", "La identificación no es válida.");
        }

        /// <summary>
        /// Convierte el texto escrito por el usuario en un <see cref="EstadoServicio"/> válido
        /// (sin distinguir mayúsculas) o lanza <see cref="ValidacionException"/>.
        /// </summary>
        /// <param name="estado">Texto escrito por el usuario.</param>
        /// <returns>El estado reconocido.</returns>
        /// <exception cref="ValidacionException">Si el texto no es un estado permitido.</exception>
        public static EstadoServicio ValidarEstadoServicio(string? estado)
        {
            string texto = estado?.Trim() ?? string.Empty;
            bool esNombre = !int.TryParse(texto, out _); // evita que «7» se acepte como valor numérico del enum
            if (esNombre && Enum.TryParse(texto, ignoreCase: true, out EstadoServicio resultado) && Enum.IsDefined(resultado))
                return resultado;

            throw new ValidacionException("Estado", $"Estado no permitido. Use: {string.Join(", ", Enum.GetNames<EstadoServicio>())}.");
        }

        private static void ValidarTexto(string campo, string? valor, int max)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ValidacionException(campo, "Es un campo obligatorio.");
            if (valor.Length > max)
                throw new ValidacionException(campo, $"No puede superar los {max} caracteres.");
        }
    }
}
