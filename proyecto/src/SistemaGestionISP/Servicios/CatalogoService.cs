// Archivo:   Servicios/CatalogoService.cs
// Propósito: Consultas del catálogo de planes (M2) y del estado del servicio (M4) a través de la capa de servicios.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Repositories;

namespace SistemaGestionISP.Servicios
{
    /// <summary>
    /// Planes de Internet y estado del servicio de cada contrato (RF-09, RF-19, RF-20). Así la capa de
    /// presentación solo habla con servicios y nunca con repositorios (V2 §6.2: el controlador no
    /// contiene reglas de negocio ni SQL).
    /// </summary>
    public class CatalogoService
    {
        private readonly IPlanRepositorio planes;
        private readonly IServicioRepositorio servicios;

        /// <summary>Recibe los repositorios por constructor (inyección de dependencias).</summary>
        /// <param name="planes">Repositorio de planes.</param>
        /// <param name="servicios">Repositorio del estado del servicio.</param>
        public CatalogoService(IPlanRepositorio planes, IServicioRepositorio servicios)
        {
            this.planes = planes ?? throw new ArgumentNullException(nameof(planes));
            this.servicios = servicios ?? throw new ArgumentNullException(nameof(servicios));
        }

        /// <summary>Catálogo de planes (RF-09, consulta).</summary>
        /// <returns>Planes registrados.</returns>
        public List<PlanInternet> ListarPlanes() => planes.Listar();

        /// <summary>RF-19: estado del servicio de cada contrato.</summary>
        /// <returns>Servicios con su cliente y contrato.</returns>
        public List<ServicioResumen> ListarServicios() => servicios.Listar();

        /// <summary>RF-20 y RN-07: cambia el estado del servicio; el contrato se sincroniza en la misma transacción.</summary>
        /// <param name="idServicio">Servicio.</param>
        /// <param name="estado">Nuevo estado.</param>
        /// <exception cref="RegistroNoEncontradoException">El servicio no existe.</exception>
        public void CambiarEstadoServicio(int idServicio, EstadoServicio estado)
        {
            if (!servicios.CambiarEstado(idServicio, estado))
            {
                throw new RegistroNoEncontradoException("el servicio", idServicio);
            }
        }
    }
}
