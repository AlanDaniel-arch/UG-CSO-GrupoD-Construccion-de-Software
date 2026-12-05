// Archivo:   Models/Cliente.cs
// Propósito: Entidad Cliente (tabla clientes) del módulo M1.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System;

namespace SistemaGestionISP.Models
{
    /// <summary>Abonado del ISP (tabla <c>clientes</c>, Módulo 1). Diccionario de datos: V2, Anexo B.</summary>
    public class Cliente
    {
        /// <summary>Identificador autoincremental (clientes.id_cliente).</summary>
        public int IdCliente { get; set; }

        /// <summary>Cédula o RUC; es único (RN-01).</summary>
        public string Identificacion { get; set; } = string.Empty;

        /// <summary>Nombres y apellidos del cliente.</summary>
        public string NombresApellidos { get; set; } = string.Empty;
        /// <summary>Dirección de instalación del servicio.</summary>
        public string Direccion { get; set; } = string.Empty;
        /// <summary>Teléfono de contacto.</summary>
        public string Telefono { get; set; } = string.Empty;
        /// <summary>Correo electrónico de contacto.</summary>
        public string Correo { get; set; } = string.Empty;
        /// <summary>Fecha en que se registró el cliente.</summary>
        public DateTime FechaRegistro { get; set; } = DateTime.Today;
    }
}
