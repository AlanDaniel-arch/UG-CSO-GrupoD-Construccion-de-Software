// Archivo:   Repositories/IClienteRepositorio.cs
// Propósito: Contrato de acceso a datos de clientes y contratos (M1).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Collections.Generic;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>Persistencia de clientes y contratos (Módulo 1 · RF-04, RF-05).</summary>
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
        List<ClienteResumen> Listar();
    }
}
