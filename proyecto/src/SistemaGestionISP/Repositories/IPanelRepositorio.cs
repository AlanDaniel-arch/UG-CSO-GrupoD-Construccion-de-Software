// Archivo:   Repositories/IPanelRepositorio.cs
// Propósito: Contrato (interfaz) de la consulta de indicadores del panel general (RF-24).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>Consulta de solo lectura de los indicadores del negocio (RF-24).</summary>
    public interface IPanelRepositorio
    {
        /// <summary>Calcula los indicadores con consultas de agregación.</summary>
        /// <returns>Indicadores del momento.</returns>
        IndicadoresNegocio ObtenerIndicadores();
    }
}
