// Archivo:   Repositories/IPlanRepositorio.cs
// Propósito: Contrato (interfaz) del repositorio del catálogo de planes del Módulo 2.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Collections.Generic;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>Persistencia del catálogo de planes (Módulo 2 · RF-09, RF-10).</summary>
    public interface IPlanRepositorio
    {
        /// <summary>Devuelve todos los planes de Internet, activos e inactivos.</summary>
        /// <returns>Planes ordenados por identificador.</returns>
        List<PlanInternet> Listar();

        /// <summary>Busca un plan por su identificador.</summary>
        /// <param name="idPlan">Identificador del plan.</param>
        /// <returns>El plan o <c>null</c> si no existe.</returns>
        PlanInternet? Obtener(int idPlan);

        /// <summary>RF-09: registra un plan nuevo y devuelve su identificador.</summary>
        /// <param name="plan">Plan ya validado, con su código.</param>
        /// <returns>Identificador asignado.</returns>
        /// <exception cref="Excepciones.RegistroDuplicadoException">El código del plan ya existe.</exception>
        int Registrar(PlanInternet plan);

        /// <summary>RF-10: guarda nombre, velocidad, precio, descripción y estado de un plan (el código no cambia).</summary>
        /// <param name="plan">Plan con su identificador y los datos nuevos.</param>
        /// <returns><c>false</c> si el plan no existe.</returns>
        bool Actualizar(PlanInternet plan);
    }
}
