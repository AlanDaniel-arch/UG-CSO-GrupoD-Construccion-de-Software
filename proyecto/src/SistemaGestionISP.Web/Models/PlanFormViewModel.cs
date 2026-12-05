// Archivo:   Models/PlanFormViewModel.cs
// Propósito: Formulario de alta (RF-09) y edición (RF-10) de un plan de Internet.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.ComponentModel.DataAnnotations;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Web.Models
{
    /// <summary>Datos de un plan. El código solo se escribe al registrarlo (después no cambia).</summary>
    public class PlanFormViewModel
    {
        /// <summary>Traducción de los campos del dominio a las propiedades del formulario.</summary>
        public static readonly IReadOnlyDictionary<string, string> Campos = new Dictionary<string, string>
        {
            ["Código"] = nameof(CodigoPlan),
            ["código de plan"] = nameof(CodigoPlan),
            ["Nombre"] = nameof(NombrePlan),
            ["Velocidad"] = nameof(Velocidad),
            ["Precio mensual"] = nameof(PrecioMensual),
            ["Descripción"] = nameof(Descripcion),
            ["Estado"] = nameof(Estado)
        };

        /// <summary>Identificador (0 al registrar).</summary>
        public int IdPlan { get; set; }

        /// <summary>Código PLN-NN.</summary>
        [Required(ErrorMessage = "Ingrese el código.")]
        [RegularExpression(@"^[Pp][Ll][Nn]-\d{2,6}$", ErrorMessage = "Use el formato PLN-NN (por ejemplo PLN-04).")]
        [Display(Name = "Código")]
        public string CodigoPlan { get; set; } = string.Empty;

        /// <summary>Nombre comercial.</summary>
        [Required(ErrorMessage = "Ingrese el nombre.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        [Display(Name = "Nombre")]
        public string NombrePlan { get; set; } = string.Empty;

        /// <summary>Velocidad («300 Mbps»).</summary>
        [Required(ErrorMessage = "Ingrese la velocidad.")]
        [StringLength(40, ErrorMessage = "Máximo 40 caracteres.")]
        [Display(Name = "Velocidad")]
        public string Velocidad { get; set; } = string.Empty;

        /// <summary>Precio mensual en USD.</summary>
        [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "Debe ser mayor que 0.")]
        [Display(Name = "Precio mensual (USD)")]
        public decimal PrecioMensual { get; set; }

        /// <summary>Descripción comercial (opcional).</summary>
        [StringLength(1000, ErrorMessage = "Máximo 1000 caracteres.")]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        /// <summary>Estado (solo al editar).</summary>
        [Display(Name = "Estado")]
        public EstadoPlan Estado { get; set; } = EstadoPlan.Activo;

        /// <summary>Crea el formulario a partir del plan guardado.</summary>
        /// <param name="p">Plan.</param>
        /// <returns>Formulario.</returns>
        public static PlanFormViewModel Desde(PlanInternet p) => new()
        {
            IdPlan = p.IdPlan,
            CodigoPlan = p.CodigoPlan,
            NombrePlan = p.NombrePlan,
            Velocidad = p.Velocidad,
            PrecioMensual = p.PrecioMensual,
            Descripcion = p.Descripcion,
            Estado = p.Estado
        };

        /// <summary>Convierte el formulario al modelo del dominio.</summary>
        /// <returns>Plan.</returns>
        public PlanInternet APlan() => new()
        {
            IdPlan = IdPlan,
            CodigoPlan = CodigoPlan,
            NombrePlan = NombrePlan,
            Velocidad = Velocidad,
            PrecioMensual = PrecioMensual,
            Descripcion = Descripcion ?? string.Empty,
            Estado = Estado
        };
    }
}
