// Archivo:   Models/ErrorViewModel.cs
// Propósito: Datos de la página de error amigable (sin detalles internos).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Web.Models
{
    /// <summary>Lo que ve el usuario cuando algo falla: código, título, mensaje y referencia para el log.</summary>
    public class ErrorViewModel
    {
        /// <summary>Código HTTP de la respuesta.</summary>
        public int CodigoEstado { get; set; } = 500;
        /// <summary>Título corto.</summary>
        public string Titulo { get; set; } = "Error inesperado";
        /// <summary>Mensaje para el usuario (nunca la traza ni datos internos).</summary>
        public string Mensaje { get; set; } = string.Empty;
        /// <summary>Identificador de la petición, que también queda en el log, para ubicar el detalle.</summary>
        public string? Referencia { get; set; }
    }
}
