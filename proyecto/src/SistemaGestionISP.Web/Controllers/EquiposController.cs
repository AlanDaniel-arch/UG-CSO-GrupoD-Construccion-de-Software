// Archivo:   Controllers/EquiposController.cs
// Propósito: Módulo 2 · Equipos CPE/ONT: listar, registrar y cambiar estado y asignación (RF-11, RF-12, RN-03).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using Microsoft.AspNetCore.Mvc;
using SistemaGestionISP.Models;
using SistemaGestionISP.Servicios;
using SistemaGestionISP.Web.Infraestructura;
using SistemaGestionISP.Web.Models;

namespace SistemaGestionISP.Web.Controllers
{
    /// <summary>
    /// Controlador del inventario de equipos (Módulo 2). Mismos permisos que los planes. Delega en
    /// <see cref="EquipoService"/>, que aplica RN-03 (serie única; sin contrato no puede estar Asignado).
    /// </summary>
    [Permiso(Modulo.PlanesEquipos)]
    public class EquiposController : ControladorBase
    {
        private readonly EquipoService equipos;
        private readonly ClienteService clientes;

        /// <summary>Recibe los servicios por constructor (inyección de dependencias).</summary>
        /// <param name="equipos">Servicio de equipos.</param>
        /// <param name="clientes">Servicio de clientes (para listar los contratos).</param>
        public EquiposController(EquipoService equipos, ClienteService clientes)
        {
            this.equipos = equipos;
            this.clientes = clientes;
        }

        /// <summary>RF-12: inventario con el contrato asignado y el estado.</summary>
        /// <returns>La lista.</returns>
        [HttpGet]
        public IActionResult Index() => View(equipos.Listar());

        /// <summary>Formulario de registro (RF-11).</summary>
        /// <returns>El formulario.</returns>
        [HttpGet]
        [Permiso(Modulo.PlanesEquipos, Editar = true)]
        public IActionResult Crear() => View(ConContratos(new EquipoFormViewModel()));

        /// <summary>RF-11: registra un equipo.</summary>
        /// <param name="modelo">Datos del formulario.</param>
        /// <returns>Redirección a la lista o el formulario con los errores.</returns>
        [HttpPost]
        [Permiso(Modulo.PlanesEquipos, Editar = true)]
        public IActionResult Crear(EquipoFormViewModel modelo)
        {
            string codigo = string.Empty;
            if (ModelState.IsValid && Ejecutar(() => codigo = equipos.Registrar(modelo.AEquipo()), EquipoFormViewModel.Campos))
            {
                Confirmar($"Equipo {codigo} registrado.");
                return RedirectToAction(nameof(Index));
            }
            return View(ConContratos(modelo));
        }

        /// <summary>Formulario de cambio de estado y asignación (RF-12).</summary>
        /// <param name="id">Equipo.</param>
        /// <returns>El formulario.</returns>
        [HttpGet]
        [Permiso(Modulo.PlanesEquipos, Editar = true)]
        public IActionResult CambiarEstado(int id) => View(ConContratos(EquipoFormViewModel.Desde(equipos.Obtener(id))));

        /// <summary>RF-12: guarda el estado y el contrato asignado.</summary>
        /// <param name="id">Equipo.</param>
        /// <param name="modelo">Estado y contrato.</param>
        /// <returns>Redirección a la lista o el formulario con los errores.</returns>
        [HttpPost]
        [Permiso(Modulo.PlanesEquipos, Editar = true)]
        public IActionResult CambiarEstado(int id, EquipoFormViewModel modelo)
        {
            var actual = equipos.Obtener(id);
            if (Ejecutar(() => equipos.CambiarEstado(id, modelo.Estado, modelo.IdContrato)))
            {
                Confirmar($"Equipo {actual.CodigoEquipo}: {modelo.Estado.ATexto()}.");
                return RedirectToAction(nameof(Index));
            }
            var vista = EquipoFormViewModel.Desde(actual);
            vista.Estado = modelo.Estado;
            vista.IdContrato = modelo.IdContrato;
            return View(ConContratos(vista));
        }

        private EquipoFormViewModel ConContratos(EquipoFormViewModel modelo)
        {
            modelo.Contratos = Opciones.DeContratos(clientes.ListarContratos(), modelo.IdContrato);
            return modelo;
        }
    }
}
