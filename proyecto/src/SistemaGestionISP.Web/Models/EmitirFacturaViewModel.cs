// Archivo:   Models/EmitirFacturaViewModel.cs
// Propósito: Formulario de emisión de una factura vinculada a un contrato (RF-13).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SistemaGestionISP.Web.Models
{
    /// <summary>Contrato, valor y fechas de la factura (nace Pendiente, RN-04).</summary>
    public class EmitirFacturaViewModel
    {
        /// <summary>Traducción de los campos del dominio a las propiedades del formulario.</summary>
        public static readonly IReadOnlyDictionary<string, string> Campos = new Dictionary<string, string>
        {
            ["Contrato"] = nameof(IdContrato),
            ["Valor"] = nameof(Valor),
            ["Vencimiento"] = nameof(FechaVencimiento)
        };

        /// <summary>Contrato facturado.</summary>
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un contrato.")]
        [Display(Name = "Contrato")]
        public int IdContrato { get; set; }

        /// <summary>Valor total en USD.</summary>
        [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "Debe ser mayor que 0.")]
        [Display(Name = "Valor (USD)")]
        public decimal Valor { get; set; }

        /// <summary>Fecha de emisión.</summary>
        [DataType(DataType.Date)]
        [Display(Name = "Emisión")]
        public DateTime FechaEmision { get; set; } = DateTime.Today;

        /// <summary>Fecha de vencimiento.</summary>
        [DataType(DataType.Date)]
        [Display(Name = "Vencimiento")]
        public DateTime FechaVencimiento { get; set; } = DateTime.Today.AddDays(15);

        /// <summary>Contratos para elegir.</summary>
        public IEnumerable<SelectListItem> Contratos { get; set; } = Enumerable.Empty<SelectListItem>();
    }
}
