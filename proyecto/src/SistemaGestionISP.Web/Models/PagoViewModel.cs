// Archivo:   Models/PagoViewModel.cs
// Propósito: Formulario de registro del pago de una factura (RF-15, RF-16, RN-05).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.ComponentModel.DataAnnotations;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Web.Models
{
    /// <summary>Fecha y método del pago; el valor es siempre el total de la factura (RN-05).</summary>
    public class PagoViewModel
    {
        /// <summary>Traducción de los campos del dominio a las propiedades del formulario.</summary>
        public static readonly IReadOnlyDictionary<string, string> Campos = new Dictionary<string, string>
        {
            ["Fecha de pago"] = nameof(FechaPago),
            ["Método de pago"] = nameof(Metodo)
        };

        /// <summary>Factura que se paga.</summary>
        public int IdFactura { get; set; }
        /// <summary>Código de la factura (solo lectura).</summary>
        public string CodigoFactura { get; set; } = string.Empty;
        /// <summary>Cliente (solo lectura).</summary>
        public string NombreCliente { get; set; } = string.Empty;
        /// <summary>Valor total (solo lectura).</summary>
        public decimal Valor { get; set; }

        /// <summary>Fecha del pago (no puede ser futura).</summary>
        [Required(ErrorMessage = "Ingrese la fecha del pago.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de pago")]
        public DateTime? FechaPago { get; set; } = DateTime.Today;

        /// <summary>Medio de pago.</summary>
        [Display(Name = "Método de pago")]
        public MetodoPago Metodo { get; set; } = MetodoPago.Efectivo;

        /// <summary>Crea el formulario para la factura.</summary>
        /// <param name="f">Factura.</param>
        /// <returns>Formulario.</returns>
        public static PagoViewModel Desde(Factura f) => new()
        {
            IdFactura = f.IdFactura,
            CodigoFactura = f.CodigoFactura,
            NombreCliente = f.NombreCliente,
            Valor = f.ValorTotal
        };
    }
}
