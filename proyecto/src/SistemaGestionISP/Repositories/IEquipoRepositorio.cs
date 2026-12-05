// Archivo:   Repositories/IEquipoRepositorio.cs
// Propósito: Contrato de acceso a datos del inventario de equipos (Módulo 2).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>Persistencia de equipos CPE/ONT (RF-11, RF-12, RN-03).</summary>
    public interface IEquipoRepositorio
    {
        /// <summary>RF-12: lista los equipos con el contrato al que están asignados.</summary>
        /// <returns>Equipos ordenados por código.</returns>
        List<Equipo> Listar();

        /// <summary>RF-11: registra un equipo y devuelve su código (EQ-NNN).</summary>
        /// <param name="equipo">Equipo ya validado.</param>
        /// <returns>Código asignado.</returns>
        /// <exception cref="Excepciones.RegistroDuplicadoException">El número de serie ya existe (RN-03).</exception>
        /// <exception cref="Excepciones.RegistroNoEncontradoException">El contrato no existe.</exception>
        string Registrar(Equipo equipo);

        /// <summary>RF-12: cambia el estado y el contrato asignado de un equipo.</summary>
        /// <param name="idEquipo">Equipo a actualizar.</param>
        /// <param name="estado">Nuevo estado.</param>
        /// <param name="idContrato">Contrato asignado o <c>null</c>.</param>
        /// <returns><c>false</c> si el equipo no existe.</returns>
        bool ActualizarEstado(int idEquipo, EstadoEquipo estado, int? idContrato);
    }
}
