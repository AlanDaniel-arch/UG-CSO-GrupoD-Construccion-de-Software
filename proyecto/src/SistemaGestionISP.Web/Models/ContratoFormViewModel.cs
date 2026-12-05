// Archivo:   Models/ContratoFormViewModel.cs
// Propósito: Formulario de edición de un contrato: plan y estado (RF-07), con el servicio sincronizado.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Web.Models
{
    /// <summary>Plan y estado del contrato; el código y el titular solo se muestran.</summary>
    public class ContratoFormViewModel
    {
        /// <summary>Traducción de los campos del dominio a las propiedades del formulario.</summary>
        public static readonly IReadOnlyDictionary<string, string> Campos = new Dictionary<string, string>
        {
            ["Plan"] = nameof(IdPlan),
            ["Estado del contrato"] = nameof(Estado)
        };

        /// <summary>Identificador del contrato.</summary>
        public int IdContrato { get; set; }
        /// <summary>Titular (para volver a su lista de contratos).</summary>
        public int IdCliente { get; set; }
        /// <summary>Código visible (solo lectura).</summary>
        public string CodigoContrato { get; set; } = string.Empty;
        /// <summary>Nombre del titular (solo lectura).</summary>
        public string NombreCliente { get; set; } = string.Empty;

        /// <summary>Nuevo plan.</summary>
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un plan.")]
        [Display(Name = "Plan")]
        public int IdPlan { get; set; }

        /// <summary>Nuevo estado del contrato.</summary>
        [Display(Name = "Estado del contrato")]
        public EstadoContrato Estado { get; set; }

        /// <summary>Planes para elegir.</summary>
        public IEnumerable<SelectListItem> Planes { get; set; } = Enumerable.Empty<SelectListItem>();

        /// <summary>Crea el formulario a partir del contrato guardado.</summary>
        /// <param name="c">Contrato.</param>
        /// <returns>Formulario.</returns>
        public static ContratoFormViewModel Desde(ContratoResumen c) => new()
        {
            IdContrato = c.IdContrato,
            IdCliente = c.IdCliente,
            CodigoContrato = c.CodigoContrato,
            NombreCliente = c.NombreCliente,
            IdPlan = c.IdPlan,
            Estado = c.EstadoContrato
        };
    }
}
