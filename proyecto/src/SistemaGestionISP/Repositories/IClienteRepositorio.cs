// Archivo:   Repositories/IClienteRepositorio.cs
// Propósito: Contrato (interfaz) del repositorio de clientes y contratos del Módulo 1.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Collections.Generic;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>Persistencia de clientes y contratos (Módulo 1 · RF-04 a RF-08).</summary>
    public interface IClienteRepositorio
    {
        /// <summary>
        /// RF-04: registra un cliente junto con su contrato y el servicio asociado, todo en una
        /// sola transacción (si algo falla no queda nada a medias). Devuelve el código del contrato creado.
        /// </summary>
        /// <param name="cliente">Datos del cliente, ya validados por la capa de servicios.</param>
        /// <param name="idPlan">Plan contratado.</param>
        /// <returns>Código del contrato creado (CTR-AAAA-NNN).</returns>
        /// <exception cref="Excepciones.ClienteDuplicadoException">Identificación repetida (RN-01).</exception>
        /// <exception cref="Excepciones.RegistroNoEncontradoException">El plan no existe.</exception>
        /// <exception cref="Excepciones.ConexionBDException">MySQL no responde tras los reintentos.</exception>
        string RegistrarConContrato(Cliente cliente, int idPlan);

        /// <summary>RF-05: lista los clientes con su plan y el estado de su contrato.</summary>
        /// <returns>Una fila por cliente y contrato (los clientes sin contrato también aparecen).</returns>
        List<ClienteResumen> Listar();

        /// <summary>RF-06: busca clientes cuya identificación o cuyo nombre contengan el texto.</summary>
        /// <param name="texto">Texto buscado (sin distinguir mayúsculas); se toma literalmente, sin comodines.</param>
        /// <returns>Mismas columnas que <see cref="Listar"/>.</returns>
        List<ClienteResumen> Buscar(string texto);

        /// <summary>Obtiene los datos completos de un cliente.</summary>
        /// <param name="idCliente">Identificador del cliente.</param>
        /// <returns>El cliente o <c>null</c> si no existe.</returns>
        Cliente? Obtener(int idCliente);

        /// <summary>RF-07: guarda los datos modificados de un cliente.</summary>
        /// <param name="cliente">Cliente con su identificador y los datos nuevos, ya validados.</param>
        /// <returns><c>false</c> si el cliente no existe.</returns>
        /// <exception cref="Excepciones.ClienteDuplicadoException">La nueva identificación ya es de otro cliente (RN-01).</exception>
        bool Actualizar(Cliente cliente);

        /// <summary>RF-08: contratos de un cliente o, si <paramref name="idCliente"/> es <c>null</c>, de todos.</summary>
        /// <param name="idCliente">Cliente titular o <c>null</c>.</param>
        /// <returns>Contratos con su plan y el estado de su servicio.</returns>
        List<ContratoResumen> ListarContratos(int? idCliente = null);

        /// <summary>Obtiene un contrato con su plan y el estado de su servicio.</summary>
        /// <param name="idContrato">Identificador del contrato.</param>
        /// <returns>El contrato o <c>null</c> si no existe.</returns>
        ContratoResumen? ObtenerContrato(int idContrato);

        /// <summary>
        /// RF-07: cambia el plan y el estado de un contrato y, en la misma transacción, sincroniza el estado
        /// de su servicio (<see cref="EstadoContratoExtensiones.AEstadoServicio"/>).
        /// </summary>
        /// <param name="idContrato">Contrato a modificar.</param>
        /// <param name="idPlan">Nuevo plan.</param>
        /// <param name="estado">Nuevo estado del contrato.</param>
        /// <returns><c>false</c> si el contrato no existe.</returns>
        /// <exception cref="Excepciones.RegistroNoEncontradoException">El plan no existe.</exception>
        bool ActualizarContrato(int idContrato, int idPlan, EstadoContrato estado);
    }
}
