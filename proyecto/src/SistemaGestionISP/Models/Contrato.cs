// Archivo:   Models/Contrato.cs
// Propósito: Entidad Contrato (tabla contratos) del módulo M1.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System;

namespace SistemaGestionISP.Models
{
    /// <summary>
    /// Acuerdo de servicio entre el ISP y un cliente (tabla <c>contratos</c>, Módulo 1).
    /// Cada contrato pertenece a un cliente y a un plan (RN-02).
    /// </summary>
    public class Contrato
    {
        /// <summary>Identificador autoincremental (contratos.id_contrato).</summary>
        public int IdContrato { get; set; }

        /// <summary>Código legible (CTR-AAAA-NNN); lo genera la base a partir del identificador.</summary>
        public string CodigoContrato { get; set; } = string.Empty;

        /// <summary>Identificador autoincremental (clientes.id_cliente).</summary>
        public int IdCliente { get; set; }
        /// <summary>Identificador del plan (planes.id_plan).</summary>
        public int IdPlan { get; set; }
        /// <summary>Fecha de inicio del contrato.</summary>
        public DateTime FechaInicio { get; set; } = DateTime.Today;
        /// <summary>Estado del contrato.</summary>
        public EstadoContrato EstadoContrato { get; set; } = EstadoContrato.Activo;
    }
}
