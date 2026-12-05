// Archivo:   Controllers/ServiciosController.cs
// Propósito: Módulo 4 · Estado del servicio de cada contrato y su cambio con el contrato sincronizado (RF-19, RF-20).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using Microsoft.AspNetCore.Mvc;
using SistemaGestionISP.Models;
using SistemaGestionISP.Servicios;
using SistemaGestionISP.Web.Infraestructura;

namespace SistemaGestionISP.Web.Controllers
{
    /// <summary>
    /// Estado del servicio (Módulo 4). Consultan el Administrador, el Gerente, el Secretario y el Técnico; editan
    /// todos ellos salvo el Gerente (V2 Tabla 10). RN-07 la aplica el repositorio en una transacción.
    /// </summary>
    [Permiso(Modulo.Soporte)]
    public class ServiciosController : ControladorBase
    {
        private readonly CatalogoService catalogo;

        /// <summary>Recibe el servicio por constructor (inyección de dependencias).</summary>
        /// <param name="catalogo">Servicio que expone el estado del servicio.</param>
        public ServiciosController(CatalogoService catalogo)
        {
            this.catalogo = catalogo;
        }

        /// <summary>RF-19: estado del servicio de cada contrato.</summary>
        /// <returns>La lista.</returns>
        [HttpGet]
        public IActionResult Index() => View(catalogo.ListarServicios());

        /// <summary>RF-20 y RN-07: cambia el estado del servicio; el contrato se actualiza en consecuencia.</summary>
        /// <param name="id">Servicio.</param>
        /// <param name="estado">Nuevo estado.</param>
        /// <returns>Redirección a la lista con la confirmación.</returns>
        [HttpPost]
        [Permiso(Modulo.Soporte, Editar = true)]
        public IActionResult CambiarEstado(int id, EstadoServicio estado)
        {
            if (!Enum.IsDefined(estado))
            {
                TempData["Aviso"] = "Estado no válido.";
                return RedirectToAction(nameof(Index));
            }
            catalogo.CambiarEstadoServicio(id, estado);
            Confirmar($"Servicio actualizado a {estado.ATexto()}; el contrato quedó {estado.AEstadoContrato().ATexto()} (RN-07).");
            return RedirectToAction(nameof(Index));
        }
    }
}
