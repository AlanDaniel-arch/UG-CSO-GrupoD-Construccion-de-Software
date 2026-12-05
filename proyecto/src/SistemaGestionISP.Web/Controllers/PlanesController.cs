// Archivo:   Controllers/PlanesController.cs
// Propósito: Módulo 2 · Catálogo de planes: listar, registrar, editar y cambiar el estado (RF-09, RF-10).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using Microsoft.AspNetCore.Mvc;
using SistemaGestionISP.Models;
using SistemaGestionISP.Servicios;
using SistemaGestionISP.Web.Infraestructura;
using SistemaGestionISP.Web.Models;

namespace SistemaGestionISP.Web.Controllers
{
    /// <summary>
    /// Controlador del catálogo de planes (Módulo 2). Consultan el Administrador, el Gerente y el Técnico; editan el
    /// Administrador y el Técnico (V2 Tabla 10). Delega en <see cref="CatalogoService"/>.
    /// </summary>
    [Permiso(Modulo.PlanesEquipos)]
    public class PlanesController : ControladorBase
    {
        private readonly CatalogoService catalogo;

        /// <summary>Recibe el servicio por constructor (inyección de dependencias).</summary>
        /// <param name="catalogo">Servicio del catálogo.</param>
        public PlanesController(CatalogoService catalogo)
        {
            this.catalogo = catalogo;
        }

        /// <summary>Lista los planes activos e inactivos.</summary>
        /// <returns>La lista.</returns>
        [HttpGet]
        public IActionResult Index() => View(catalogo.ListarPlanes());

        /// <summary>Formulario de registro con el código sugerido (RF-09).</summary>
        /// <returns>El formulario.</returns>
        [HttpGet]
        [Permiso(Modulo.PlanesEquipos, Editar = true)]
        public IActionResult Crear() => View(new PlanFormViewModel { CodigoPlan = catalogo.SugerirCodigoPlan() });

        /// <summary>RF-09: registra un plan (nace Activo).</summary>
        /// <param name="modelo">Datos del formulario.</param>
        /// <returns>Redirección a la lista o el formulario con los errores.</returns>
        [HttpPost]
        [Permiso(Modulo.PlanesEquipos, Editar = true)]
        public IActionResult Crear(PlanFormViewModel modelo)
        {
            var plan = modelo.APlan();
            if (ModelState.IsValid && Ejecutar(() => catalogo.RegistrarPlan(plan), PlanFormViewModel.Campos))
            {
                Confirmar($"Plan {plan.CodigoPlan} «{plan.NombrePlan}» registrado.");
                return RedirectToAction(nameof(Index));
            }
            return View(modelo);
        }

        /// <summary>Formulario de edición (RF-10).</summary>
        /// <param name="id">Plan.</param>
        /// <returns>El formulario con los datos actuales.</returns>
        [HttpGet]
        [Permiso(Modulo.PlanesEquipos, Editar = true)]
        public IActionResult Editar(int id) => View(PlanFormViewModel.Desde(catalogo.ObtenerPlan(id)));

        /// <summary>RF-10: guarda nombre, velocidad, precio, descripción y estado (el código no cambia).</summary>
        /// <param name="id">Plan.</param>
        /// <param name="modelo">Datos del formulario.</param>
        /// <returns>Redirección a la lista o el formulario con los errores.</returns>
        [HttpPost]
        [Permiso(Modulo.PlanesEquipos, Editar = true)]
        public IActionResult Editar(int id, PlanFormViewModel modelo)
        {
            var actual = catalogo.ObtenerPlan(id);
            modelo.IdPlan = id;
            modelo.CodigoPlan = actual.CodigoPlan; // el código no se modifica
            ModelState.Remove(nameof(PlanFormViewModel.CodigoPlan));
            if (ModelState.IsValid && Ejecutar(() => catalogo.ActualizarPlan(modelo.APlan()), PlanFormViewModel.Campos))
            {
                Confirmar($"Plan {actual.CodigoPlan} actualizado.");
                return RedirectToAction(nameof(Index));
            }
            return View(modelo);
        }

        /// <summary>RF-10: alterna el estado Activo/Inactivo (como el botón del prototipo).</summary>
        /// <param name="id">Plan.</param>
        /// <returns>Redirección a la lista con la confirmación.</returns>
        [HttpPost]
        [Permiso(Modulo.PlanesEquipos, Editar = true)]
        public IActionResult AlternarEstado(int id)
        {
            var estado = catalogo.AlternarEstadoPlan(id);
            Confirmar($"Plan {catalogo.ObtenerPlan(id).CodigoPlan} marcado como {estado.ATexto()}.");
            return RedirectToAction(nameof(Index));
        }
    }
}
