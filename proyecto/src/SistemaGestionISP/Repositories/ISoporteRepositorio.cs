// Archivo:   Repositories/ISoporteRepositorio.cs
// Propósito: Contrato de acceso a datos de las solicitudes de soporte técnico (Módulo 4).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>Persistencia de solicitudes de soporte (RF-21, RF-22).</summary>
    public interface ISoporteRepositorio
    {
        /// <summary>Lista las solicitudes con el nombre del cliente.</summary>
        /// <returns>Solicitudes ordenadas por fecha de registro.</returns>
        List<SolicitudSoporte> Listar();

        /// <summary>Busca una solicitud por su identificador.</summary>
        /// <param name="idSoporte">Identificador.</param>
        /// <returns>La solicitud o <c>null</c>.</returns>
        SolicitudSoporte? Obtener(int idSoporte);

        /// <summary>RF-21: registra una solicitud Abierta y devuelve su código (SOP-NNN).</summary>
        /// <param name="solicitud">Solicitud ya validada.</param>
        /// <returns>Código asignado.</returns>
        /// <exception cref="Excepciones.RegistroNoEncontradoException">El cliente o el técnico no existen.</exception>
        string Registrar(SolicitudSoporte solicitud);

        /// <summary>RF-22: guarda el nuevo estado de una solicitud.</summary>
        /// <param name="idSoporte">Solicitud.</param>
        /// <param name="estado">Nuevo estado.</param>
        void ActualizarEstado(int idSoporte, EstadoTicket estado);
    }
}
