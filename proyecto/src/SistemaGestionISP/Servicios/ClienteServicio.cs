// Archivo:   Servicios/ClienteServicio.cs
// Propósito: Reglas de negocio del Módulo 1 (clientes y contratos), separadas del acceso a datos (SRP y DIP).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
// Autoría:   la secuencia «validar → registrar → traducir el duplicado» viene del GestionISPService de
//            Jefferson Olvera (rama jefferson/u1-s6-tolerancia-fallos), adaptada a la capa de repositorios.

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Repositories;

namespace SistemaGestionISP.Servicios
{
    /// <summary>
    /// Servicio de clientes (RF-04, RF-05). Valida antes de persistir (prevención de fallos) y
    /// delega el SQL al repositorio, del que solo conoce la interfaz.
    /// </summary>
    public class ClienteServicio
    {
        private readonly IClienteRepositorio clientes;

        /// <summary>Recibe el repositorio por constructor (inyección de dependencias).</summary>
        /// <param name="clientes">Repositorio de clientes.</param>
        public ClienteServicio(IClienteRepositorio clientes)
        {
            this.clientes = clientes ?? throw new ArgumentNullException(nameof(clientes));
        }

        /// <summary>
        /// RF-04: valida los datos y registra el cliente con su contrato y su servicio en una sola
        /// transacción.
        /// </summary>
        /// <param name="cliente">Datos del cliente.</param>
        /// <param name="idPlan">Plan contratado.</param>
        /// <returns>Código del contrato creado.</returns>
        /// <exception cref="ValidacionException">Algún dato no es válido (no se toca la base).</exception>
        /// <exception cref="ClienteDuplicadoException">La identificación ya existe (RN-01).</exception>
        /// <exception cref="RegistroNoEncontradoException">El plan no existe.</exception>
        public string Registrar(Cliente cliente, int idPlan)
        {
            ValidadorCliente.Validar(cliente);
            if (idPlan <= 0)
            {
                throw new ValidacionException("Plan", "Seleccione un plan de la lista.");
            }
            return clientes.RegistrarConContrato(cliente, idPlan);
        }

        /// <summary>RF-05: lista los clientes con su plan y el estado de su contrato.</summary>
        /// <returns>Resumen de cada cliente.</returns>
        public List<ClienteResumen> Listar() => clientes.Listar();
    }
}
