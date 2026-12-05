// Archivo:   Models/SolicitudViewModel.cs
// Propósito: Formulario de registro de una solicitud de soporte (RF-21).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SistemaGestionISP.Web.Models
{
    /// <summary>Cliente y descripción del inconveniente; la solicitud nace Abierta (RN-06).</summary>
    public class SolicitudViewModel
    {
        /// <summary>Traducción de los campos del dominio a las propiedades del formulario.</summary>
        public static readonly IReadOnlyDictionary<string, string> Campos = new Dictionary<string, string>
        {
            ["Cliente"] = nameof(IdCliente),
            ["Descripción"] = nameof(Descripcion)
        };

        /// <summary>Cliente que reporta.</summary>
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente.")]
        [Display(Name = "Cliente")]
        public int IdCliente { get; set; }

        /// <summary>Descripción del problema.</summary>
        [Required(ErrorMessage = "Describa el problema.")]
        [StringLength(1000, ErrorMessage = "Máximo 1000 caracteres.")]
        [Display(Name = "Descripción del inconveniente")]
        public string Descripcion { get; set; } = string.Empty;

        /// <summary>Clientes para elegir.</summary>
        public IEnumerable<SelectListItem> Clientes { get; set; } = Enumerable.Empty<SelectListItem>();
    }
}
