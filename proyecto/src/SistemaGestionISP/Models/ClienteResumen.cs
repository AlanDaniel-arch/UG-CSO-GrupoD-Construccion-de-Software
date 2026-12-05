// Archivo:   Models/ClienteResumen.cs
// Propósito: Vista de solo lectura de un cliente con su contrato y plan, usada en los listados (RF-05).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Models
{
    /// <summary>
    /// Fila del listado de clientes (RF-05): datos del cliente con el plan y el estado de su
    /// contrato. Es una vista de lectura, no una tabla de la base de datos.
    /// </summary>
    public class ClienteResumen
    {
        /// <summary>Identificador autoincremental (clientes.id_cliente).</summary>
        public int IdCliente { get; set; }
        /// <summary>Cédula o RUC del cliente; única (RN-01).</summary>
        public string Identificacion { get; set; } = string.Empty;
        /// <summary>Nombres y apellidos del cliente.</summary>
        public string NombresApellidos { get; set; } = string.Empty;
        /// <summary>Teléfono de contacto.</summary>
        public string Telefono { get; set; } = string.Empty;
        /// <summary>Correo electrónico de contacto.</summary>
        public string Correo { get; set; } = string.Empty;
        /// <summary>Identificador del contrato o <c>null</c> si el cliente no tiene contrato.</summary>
        public int? IdContrato { get; set; }
        /// <summary>Código visible del contrato (CTR-AAAA-NNN).</summary>
        public string CodigoContrato { get; set; } = "Sin contrato";
        /// <summary>Nombre comercial del plan.</summary>
        public string NombrePlan { get; set; } = "—";
        /// <summary>Estado del contrato.</summary>
        public string EstadoContrato { get; set; } = "—";
    }
}
