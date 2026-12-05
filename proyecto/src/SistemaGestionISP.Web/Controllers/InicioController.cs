// Archivo:   Controllers/InicioController.cs
// Propósito: Panel general con los indicadores del negocio (RF-24) y los módulos visibles según el rol (RF-02).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using Microsoft.AspNetCore.Mvc;
using SistemaGestionISP.Servicios;

namespace SistemaGestionISP.Web.Controllers
{
    /// <summary>
    /// Inicio de la aplicación. El panel es de solo lectura para todos los roles (V2 §4.1, «Panel general»); los
    /// accesos a los módulos se filtran por rol. Exige sesión por la política global de autorización.
    /// </summary>
    public class InicioController : Controller
    {
        private readonly PanelService panel;

        /// <summary>Recibe el servicio por constructor (inyección de dependencias).</summary>
        /// <param name="panel">Servicio del panel general.</param>
        public InicioController(PanelService panel)
        {
            this.panel = panel;
        }

        /// <summary>RF-24: indicadores del negocio y accesos a los módulos del rol.</summary>
        /// <returns>La vista de inicio.</returns>
        [HttpGet]
        public IActionResult Index() => View(panel.Obtener());
    }
}
