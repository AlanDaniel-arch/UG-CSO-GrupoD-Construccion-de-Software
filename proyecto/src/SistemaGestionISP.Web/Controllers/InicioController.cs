// Archivo:   Controllers/InicioController.cs
// Propósito: Página de inicio después del ingreso: módulos visibles según el rol.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using Microsoft.AspNetCore.Mvc;

namespace SistemaGestionISP.Web.Controllers
{
    /// <summary>
    /// Inicio de la aplicación (RF-02: solo se muestran los módulos autorizados para el rol). Exige sesión por la
    /// política global de autorización.
    /// </summary>
    public class InicioController : Controller
    {
        /// <summary>Muestra los accesos a los módulos del rol.</summary>
        /// <returns>La vista de inicio.</returns>
        [HttpGet]
        public IActionResult Index() => View();
    }
}
