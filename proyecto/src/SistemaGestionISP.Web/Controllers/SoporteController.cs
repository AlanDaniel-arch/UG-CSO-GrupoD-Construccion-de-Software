// Archivo:   Controllers/SoporteController.cs
// Propósito: Módulo 4 · Solicitudes de soporte: listar, registrar y avanzar de estado sin retroceso (RF-21, RF-22, RN-06).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using Microsoft.AspNetCore.Mvc;
using SistemaGestionISP.Models;
using SistemaGestionISP.Servicios;
using SistemaGestionISP.Web.Infraestructura;
using SistemaGestionISP.Web.Models;

namespace SistemaGestionISP.Web.Controllers
{
    /// <summary>Solicitudes de soporte (Módulo 4). Mismos permisos que el estado del servicio.</summary>
    [Permiso(Modulo.Soporte)]
    public class SoporteController : ControladorBase
    {
        private readonly SoporteService soporte;
        private readonly ClienteService clientes;

        /// <summary>Recibe los servicios por constructor (inyección de dependencias).</summary>
        /// <param name="soporte">Servicio de soporte.</param>
        /// <param name="clientes">Servicio de clientes (para elegir el cliente).</param>
        public SoporteController(SoporteService soporte, ClienteService clientes)
        {
            this.soporte = soporte;
            this.clientes = clientes;
        }

        /// <summary>Lista las solicitudes con su estado.</summary>
        /// <returns>La lista.</returns>
        [HttpGet]
        public IActionResult Index() => View(soporte.Listar());

        /// <summary>Formulario de registro (RF-21).</summary>
        /// <returns>El formulario.</returns>
        [HttpGet]
        [Permiso(Modulo.Soporte, Editar = true)]
        public IActionResult Crear() => View(ConClientes(new SolicitudViewModel()));

        /// <summary>RF-21: registra una solicitud Abierta.</summary>
        /// <param name="modelo">Datos del formulario.</param>
        /// <returns>Redirección a la lista o el formulario con los errores.</returns>
        [HttpPost]
        [Permiso(Modulo.Soporte, Editar = true)]
        public IActionResult Crear(SolicitudViewModel modelo)
        {
            string codigo = string.Empty;
            if (ModelState.IsValid && Ejecutar(() => codigo = soporte.Registrar(modelo.IdCliente, modelo.Descripcion), SolicitudViewModel.Campos))
            {
                Confirmar($"Solicitud {codigo} registrada (Abierto).");
                return RedirectToAction(nameof(Index));
            }
            return View(ConClientes(modelo));
        }

        /// <summary>RF-22 y RN-06: avanza la solicitud Abierto → En proceso → Resuelto (no retrocede).</summary>
        /// <param name="id">Solicitud.</param>
        /// <returns>Redirección a la lista con la confirmación o el aviso.</returns>
        [HttpPost]
        [Permiso(Modulo.Soporte, Editar = true)]
        public IActionResult Avanzar(int id)
        {
            EstadoTicket nuevo = default;
            if (Ejecutar(() => nuevo = soporte.Avanzar(id)))
            {
                Confirmar($"Solicitud actualizada a {nuevo.ATexto()}.");
            }
            else
            {
                TempData["Aviso"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            }
            return RedirectToAction(nameof(Index));
        }

        private SolicitudViewModel ConClientes(SolicitudViewModel modelo)
        {
            modelo.Clientes = Opciones.DeClientes(clientes.Listar(), modelo.IdCliente);
            return modelo;
        }
    }
}
