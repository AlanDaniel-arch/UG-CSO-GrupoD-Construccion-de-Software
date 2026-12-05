// Archivo:   Models/Equipo.cs
// Propósito: Entidad Equipo (tabla equipos) del Módulo 2.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Models
{
    /// <summary>Equipo CPE/ONT del inventario (tabla <c>equipos</c>, RF-11, RF-12).</summary>
    public class Equipo
    {
        /// <summary>Identificador autoincremental (equipos.id_equipo).</summary>
        public int IdEquipo { get; set; }
        /// <summary>Código visible (EQ-NNN).</summary>
        public string CodigoEquipo { get; set; } = string.Empty;
        /// <summary>Tipo: ONT, router, etc.</summary>
        public string TipoEquipo { get; set; } = string.Empty;
        /// <summary>Marca y modelo.</summary>
        public string MarcaModelo { get; set; } = string.Empty;
        /// <summary>Número de serie; único (RN-03).</summary>
        public string NumeroSerie { get; set; } = string.Empty;
        /// <summary>Contrato al que está asignado; <c>null</c> si está en bodega (RN-03).</summary>
        public int? IdContrato { get; set; }
        /// <summary>Código del contrato asignado (solo lectura, para listados).</summary>
        public string CodigoContrato { get; set; } = string.Empty;
        /// <summary>Estado del equipo.</summary>
        public EstadoEquipo Estado { get; set; } = EstadoEquipo.Disponible;
    }
}
