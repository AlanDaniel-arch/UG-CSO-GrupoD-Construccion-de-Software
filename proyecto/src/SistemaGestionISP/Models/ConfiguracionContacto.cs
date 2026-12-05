// Archivo:   Models/ConfiguracionContacto.cs
// Propósito: Canal de atención al cliente publicado con código QR hacia WhatsApp (RF-23).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Models
{
    /// <summary>Datos de contacto del ISP (tabla <c>configuracion_contacto</c>, RF-23).</summary>
    public class ConfiguracionContacto
    {
        /// <summary>Teléfono que se muestra al cliente.</summary>
        public string TelefonoVisible { get; set; } = string.Empty;
        /// <summary>Número de WhatsApp en formato internacional sin «+» ni espacios (por ejemplo 5939…).</summary>
        public string WhatsappNumero { get; set; } = string.Empty;
        /// <summary>Correo de soporte.</summary>
        public string CorreoSoporte { get; set; } = string.Empty;
        /// <summary>Horario de atención.</summary>
        public string HorarioAtencion { get; set; } = string.Empty;
        /// <summary>Mensaje con el que se abre el chat.</summary>
        public string MensajeWhatsapp { get; set; } = string.Empty;

        /// <summary>
        /// Enlace «click to chat» de WhatsApp (<c>https://wa.me/NUMERO?text=MENSAJE</c>), el mismo que arma
        /// el prototipo en <c>app.js</c>. Del número solo se conservan los dígitos y el mensaje se codifica
        /// para URL, así un dato mal escrito no rompe ni altera el enlace.
        /// </summary>
        /// <returns>URL que codifica el código QR.</returns>
        public string EnlaceWhatsApp()
        {
            string digitos = new string(WhatsappNumero.Where(char.IsAsciiDigit).ToArray());
            return $"https://wa.me/{digitos}?text={Uri.EscapeDataString(MensajeWhatsapp)}";
        }
    }
}
