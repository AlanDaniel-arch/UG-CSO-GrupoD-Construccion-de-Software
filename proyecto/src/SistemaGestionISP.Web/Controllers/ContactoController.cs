// Archivo:   Controllers/ContactoController.cs
// Propósito: Canal de contacto publicado con código QR hacia WhatsApp (RF-23).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using Microsoft.AspNetCore.Mvc;
using SistemaGestionISP.Servicios;

namespace SistemaGestionISP.Web.Controllers
{
    /// <summary>Datos de atención al cliente con su QR. Lo ven todos los roles (es información pública del ISP).</summary>
    public class ContactoController : Controller
    {
        private readonly ContactoService contacto;

        /// <summary>Recibe el servicio por constructor (inyección de dependencias).</summary>
        /// <param name="contacto">Servicio del canal de contacto.</param>
        public ContactoController(ContactoService contacto)
        {
            this.contacto = contacto;
        }

        /// <summary>RF-23: muestra el contacto y el QR que abre el chat de WhatsApp con el mensaje predefinido.</summary>
        /// <returns>La vista de contacto.</returns>
        [HttpGet]
        public IActionResult Index() => View(contacto.Obtener());
    }
}
