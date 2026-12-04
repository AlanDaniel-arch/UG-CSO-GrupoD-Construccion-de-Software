// Archivo:   Models/ServicioResumen.cs
// Propósito: Vista de solo lectura del estado del servicio de un contrato (RF-19).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System;

namespace SistemaGestionISP.Models
{
    /// <summary>
    /// Fila del listado de servicios (RF-19): estado del servicio de cada contrato con el
    /// nombre del cliente. Es una vista de lectura de las tablas <c>servicios</c>,
    /// <c>contratos</c> y <c>clientes</c>.
    /// </summary>
    public class ServicioResumen
    {
        /// <summary>Identificador autoincremental (servicios.id_servicio).</summary>
        public int IdServicio { get; set; }
        /// <summary>Código visible del servicio (SRV-NNN).</summary>
        public string CodigoServicio { get; set; } = string.Empty;
        /// <summary>Nombres y apellidos del titular del servicio.</summary>
        public string NombreCliente { get; set; } = string.Empty;
        /// <summary>Identificador del contrato (contratos.id_contrato), para facturar o asignar equipos.</summary>
        public int IdContrato { get; set; }
        /// <summary>Código visible del contrato (CTR-AAAA-NNN).</summary>
        public string CodigoContrato { get; set; } = string.Empty;
        /// <summary>Estado operativo actual del servicio.</summary>
        public EstadoServicio EstadoServicio { get; set; }
        /// <summary>Fecha del último cambio de estado.</summary>
        public DateTime FechaActualizacion { get; set; }
    }
}
