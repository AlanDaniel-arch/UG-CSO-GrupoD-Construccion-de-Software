// Archivo:   Servicios/ContactoService.cs
// Propósito: Canal de contacto publicado con código QR hacia WhatsApp (RF-23).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Repositories;

namespace SistemaGestionISP.Servicios
{
    /// <summary>
    /// Servicio del canal de contacto (RF-23). Entrega los datos de atención y el enlace de WhatsApp que la
    /// capa de presentación convierte en código QR.
    /// </summary>
    public class ContactoService
    {
        private readonly IContactoRepositorio contacto;

        /// <summary>Recibe el repositorio por constructor (inyección de dependencias).</summary>
        /// <param name="contacto">Repositorio de la configuración de contacto.</param>
        public ContactoService(IContactoRepositorio contacto)
        {
            this.contacto = contacto ?? throw new ArgumentNullException(nameof(contacto));
        }

        /// <summary>Devuelve la configuración de contacto vigente.</summary>
        /// <returns>Datos de contacto.</returns>
        /// <exception cref="RegistroNoEncontradoException">No hay configuración de contacto en la base.</exception>
        /// <exception cref="ReglaNegocioException">El número de WhatsApp no tiene dígitos suficientes para un enlace válido.</exception>
        public ConfiguracionContacto Obtener()
        {
            var datos = contacto.Obtener()
                        ?? throw new RegistroNoEncontradoException("No hay datos de contacto configurados (tabla configuracion_contacto).");
            int digitos = datos.WhatsappNumero.Count(char.IsAsciiDigit);
            if (digitos < 8 || digitos > 15) // E.164: hasta 15 dígitos
            {
                throw new ReglaNegocioException("RF-23", "el número de WhatsApp configurado no es válido; revise la tabla configuracion_contacto.");
            }
            return datos;
        }
    }
}
