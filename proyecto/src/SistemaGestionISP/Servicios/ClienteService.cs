// Archivo:   Servicios/ClienteService.cs
// Propósito: Reglas del Módulo 1 (clientes y contratos): validar antes de persistir y delegar el SQL al repositorio.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Repositories;

namespace SistemaGestionISP.Servicios
{
    /// <summary>
    /// Servicio de clientes y contratos (RF-04 a RF-08). Valida antes de persistir (prevención de fallos) y
    /// delega el SQL al repositorio, del que solo conoce la interfaz.
    /// </summary>
    public class ClienteService
    {
        private const int MaxBusqueda = 150; // clientes.nombres_apellidos VARCHAR(150)

        private readonly IClienteRepositorio clientes;

        /// <summary>Recibe el repositorio por constructor (inyección de dependencias).</summary>
        /// <param name="clientes">Repositorio de clientes y contratos.</param>
        public ClienteService(IClienteRepositorio clientes)
        {
            this.clientes = clientes ?? throw new ArgumentNullException(nameof(clientes));
        }

        /// <summary>
        /// RF-04: valida los datos y registra el cliente con su contrato y su servicio en una sola
        /// transacción.
        /// </summary>
        /// <param name="cliente">Datos del cliente.</param>
        /// <param name="idPlan">Plan elegido.</param>
        /// <returns>Código del contrato creado.</returns>
        /// <exception cref="ValidacionException">Algún dato no es válido.</exception>
        /// <exception cref="ClienteDuplicadoException">La identificación ya existe (RN-01).</exception>
        public string Registrar(Cliente cliente, int idPlan)
        {
            ValidadorCliente.Validar(cliente);
            ValidarPlan(idPlan);
            return clientes.RegistrarConContrato(cliente, idPlan);
        }

        /// <summary>RF-05: lista los clientes con su plan y el estado de su contrato.</summary>
        /// <returns>Una fila por cliente y contrato.</returns>
        public List<ClienteResumen> Listar() => clientes.Listar();

        /// <summary>
        /// RF-06: busca por identificación o por nombre. Un texto vacío equivale a listar todos.
        /// </summary>
        /// <param name="texto">Texto buscado.</param>
        /// <returns>Clientes que coinciden.</returns>
        /// <exception cref="ValidacionException">El texto supera la longitud máxima.</exception>
        public List<ClienteResumen> Buscar(string? texto)
        {
            string limpio = (texto ?? string.Empty).Trim();
            if (limpio.Length == 0) return clientes.Listar();
            if (limpio.Length > MaxBusqueda)
            {
                throw new ValidacionException("Búsqueda", $"No puede superar los {MaxBusqueda} caracteres.");
            }
            return clientes.Buscar(limpio);
        }

        /// <summary>Obtiene un cliente para mostrarlo o editarlo.</summary>
        /// <param name="idCliente">Identificador del cliente.</param>
        /// <returns>El cliente.</returns>
        /// <exception cref="RegistroNoEncontradoException">El cliente no existe.</exception>
        public Cliente Obtener(int idCliente) =>
            clientes.Obtener(idCliente) ?? throw new RegistroNoEncontradoException("el cliente", idCliente);

        /// <summary>RF-07: valida y guarda los datos modificados de un cliente.</summary>
        /// <param name="cliente">Cliente con su identificador y los datos nuevos.</param>
        /// <exception cref="ValidacionException">Algún dato no es válido.</exception>
        /// <exception cref="ClienteDuplicadoException">La identificación ya es de otro cliente (RN-01).</exception>
        /// <exception cref="RegistroNoEncontradoException">El cliente no existe.</exception>
        public void Actualizar(Cliente cliente)
        {
            ValidadorCliente.Validar(cliente);
            if (!clientes.Actualizar(cliente))
            {
                throw new RegistroNoEncontradoException("el cliente", cliente.IdCliente);
            }
        }

        /// <summary>RF-08: contratos de un cliente (o de todos si <paramref name="idCliente"/> es <c>null</c>).</summary>
        /// <param name="idCliente">Cliente titular o <c>null</c>.</param>
        /// <returns>Contratos con su plan y el estado de su servicio.</returns>
        public List<ContratoResumen> ListarContratos(int? idCliente = null) => clientes.ListarContratos(idCliente);

        /// <summary>Obtiene un contrato para mostrarlo o editarlo.</summary>
        /// <param name="idContrato">Identificador del contrato.</param>
        /// <returns>El contrato.</returns>
        /// <exception cref="RegistroNoEncontradoException">El contrato no existe.</exception>
        public ContratoResumen ObtenerContrato(int idContrato) =>
            clientes.ObtenerContrato(idContrato) ?? throw new RegistroNoEncontradoException("el contrato", idContrato);

        /// <summary>
        /// RF-07: cambia el plan y el estado de un contrato. El estado del servicio se sincroniza en la misma
        /// transacción (Activo → Activo; Suspendido o Cancelado → Suspendido).
        /// </summary>
        /// <param name="idContrato">Contrato a modificar.</param>
        /// <param name="idPlan">Nuevo plan.</param>
        /// <param name="estado">Nuevo estado del contrato.</param>
        /// <exception cref="ValidacionException">Plan o estado no válidos.</exception>
        /// <exception cref="RegistroNoEncontradoException">El contrato o el plan no existen.</exception>
        public void ActualizarContrato(int idContrato, int idPlan, EstadoContrato estado)
        {
            ValidarPlan(idPlan);
            if (!Enum.IsDefined(estado))
            {
                throw new ValidacionException("Estado del contrato", "Elija Activo, Suspendido o Cancelado.");
            }
            if (!clientes.ActualizarContrato(idContrato, idPlan, estado))
            {
                throw new RegistroNoEncontradoException("el contrato", idContrato);
            }
        }

        private static void ValidarPlan(int idPlan)
        {
            if (idPlan <= 0)
            {
                throw new ValidacionException("Plan", "Seleccione un plan de la lista.");
            }
        }
    }
}
