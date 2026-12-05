// Archivo:   Controllers/ClientesController.cs
// Propósito: Módulo 1 · Clientes y Contratos: listar, buscar, registrar, editar y consultar contratos (RF-04 a RF-08).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using Microsoft.AspNetCore.Mvc;
using SistemaGestionISP.Models;
using SistemaGestionISP.Servicios;
using SistemaGestionISP.Web.Infraestructura;
using SistemaGestionISP.Web.Models;

namespace SistemaGestionISP.Web.Controllers
{
    /// <summary>
    /// Controlador del Módulo 1 (V2 Tabla 21: <c>forms.js</c> → <c>ClientesController</c>). No contiene reglas de
    /// negocio ni SQL: delega en <see cref="ClienteService"/> y <see cref="CatalogoService"/>. Consultan el
    /// Administrador, el Gerente y el Secretario; editan el Administrador y el Secretario (V2 Tabla 10).
    /// </summary>
    [Permiso(Modulo.Clientes)]
    public class ClientesController : ControladorBase
    {
        private readonly ClienteService clientes;
        private readonly CatalogoService catalogo;

        /// <summary>Recibe los servicios por constructor (inyección de dependencias).</summary>
        /// <param name="clientes">Servicio de clientes y contratos.</param>
        /// <param name="catalogo">Servicio del catálogo de planes.</param>
        public ClientesController(ClienteService clientes, CatalogoService catalogo)
        {
            this.clientes = clientes;
            this.catalogo = catalogo;
        }

        /// <summary>RF-05 y RF-06: lista los clientes o busca por identificación o nombre.</summary>
        /// <param name="q">Texto buscado (opcional).</param>
        /// <returns>La lista.</returns>
        [HttpGet]
        public IActionResult Index(string? q)
        {
            ViewData["Busqueda"] = q;
            List<ClienteResumen> lista = new();
            if (!Ejecutar(() => lista = clientes.Buscar(q)))
            {
                lista = clientes.Listar(); // búsqueda no válida (demasiado larga): se muestra todo con el aviso
            }
            return View(lista);
        }

        /// <summary>Formulario de registro (RF-04).</summary>
        /// <returns>El formulario vacío.</returns>
        [HttpGet]
        [Permiso(Modulo.Clientes, Editar = true)]
        public IActionResult Crear() => View(new ClienteFormViewModel { Planes = Opciones.DePlanes(catalogo.ListarPlanesActivos()) });

        /// <summary>RF-04: registra el cliente con su contrato y su servicio (una transacción).</summary>
        /// <param name="modelo">Datos del formulario.</param>
        /// <returns>Redirección a la lista con la confirmación, o el formulario con los errores.</returns>
        [HttpPost]
        [Permiso(Modulo.Clientes, Editar = true)]
        public IActionResult Crear(ClienteFormViewModel modelo)
        {
            string codigo = string.Empty;
            if (ModelState.IsValid && Ejecutar(() => codigo = clientes.Registrar(modelo.ACliente(DateTime.Today), modelo.IdPlan), ClienteFormViewModel.Campos))
            {
                Confirmar($"Cliente registrado con el contrato {codigo}.");
                return RedirectToAction(nameof(Index));
            }
            modelo.Planes = Opciones.DePlanes(catalogo.ListarPlanesActivos(), modelo.IdPlan);
            return View(modelo);
        }

        /// <summary>Formulario de edición de los datos del cliente (RF-07).</summary>
        /// <param name="id">Cliente.</param>
        /// <returns>El formulario con los datos actuales.</returns>
        [HttpGet]
        [Permiso(Modulo.Clientes, Editar = true)]
        public IActionResult Editar(int id) => View(ClienteFormViewModel.Desde(clientes.Obtener(id)));

        /// <summary>RF-07: guarda los datos del cliente.</summary>
        /// <param name="id">Cliente.</param>
        /// <param name="modelo">Datos del formulario.</param>
        /// <returns>Redirección a la lista o el formulario con los errores.</returns>
        [HttpPost]
        [Permiso(Modulo.Clientes, Editar = true)]
        public IActionResult Editar(int id, ClienteFormViewModel modelo)
        {
            modelo.IdCliente = id;
            ModelState.Remove(nameof(ClienteFormViewModel.IdPlan)); // el plan se cambia en el contrato
            var actual = clientes.Obtener(id);
            if (ModelState.IsValid && Ejecutar(() => clientes.Actualizar(modelo.ACliente(actual.FechaRegistro)), ClienteFormViewModel.Campos))
            {
                Confirmar($"Datos de {modelo.NombresApellidos.Trim()} actualizados.");
                return RedirectToAction(nameof(Index));
            }
            return View(modelo);
        }

        /// <summary>RF-08: contratos del cliente con su plan y el estado de su servicio.</summary>
        /// <param name="id">Cliente.</param>
        /// <returns>La lista de contratos.</returns>
        [HttpGet]
        public IActionResult Contratos(int id)
        {
            ViewData["Cliente"] = clientes.Obtener(id);
            return View(clientes.ListarContratos(id));
        }

        /// <summary>Formulario de edición del contrato: plan y estado (RF-07).</summary>
        /// <param name="id">Contrato.</param>
        /// <returns>El formulario.</returns>
        [HttpGet]
        [Permiso(Modulo.Clientes, Editar = true)]
        public IActionResult EditarContrato(int id)
        {
            var modelo = ContratoFormViewModel.Desde(clientes.ObtenerContrato(id));
            modelo.Planes = Opciones.DePlanes(catalogo.ListarPlanes(), modelo.IdPlan);
            return View(modelo);
        }

        /// <summary>RF-07: cambia el plan y el estado del contrato; el servicio se sincroniza (misma transacción).</summary>
        /// <param name="id">Contrato.</param>
        /// <param name="modelo">Datos del formulario.</param>
        /// <returns>Redirección a los contratos del cliente o el formulario con los errores.</returns>
        [HttpPost]
        [Permiso(Modulo.Clientes, Editar = true)]
        public IActionResult EditarContrato(int id, ContratoFormViewModel modelo)
        {
            var actual = clientes.ObtenerContrato(id);
            if (ModelState.IsValid && Ejecutar(() => clientes.ActualizarContrato(id, modelo.IdPlan, modelo.Estado), ContratoFormViewModel.Campos))
            {
                Confirmar($"Contrato {actual.CodigoContrato} actualizado: {modelo.Estado.ATexto()}; servicio {modelo.Estado.AEstadoServicio().ATexto()}.");
                return RedirectToAction(nameof(Contratos), new { id = actual.IdCliente });
            }
            var datos = ContratoFormViewModel.Desde(actual);
            modelo.IdContrato = id;
            modelo.IdCliente = datos.IdCliente;
            modelo.CodigoContrato = datos.CodigoContrato;
            modelo.NombreCliente = datos.NombreCliente;
            modelo.Planes = Opciones.DePlanes(catalogo.ListarPlanes(), modelo.IdPlan);
            return View(modelo);
        }
    }
}
