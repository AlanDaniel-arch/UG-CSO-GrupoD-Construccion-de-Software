// Archivo:   Models/EquipoFormViewModel.cs
// Propósito: Formulario de registro de un equipo (RF-11) y de cambio de estado y asignación (RF-12).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Web.Models
{
    /// <summary>Datos de un equipo CPE/ONT. Al cambiar el estado, los datos del equipo solo se muestran.</summary>
    public class EquipoFormViewModel
    {
        /// <summary>Traducción de los campos del dominio a las propiedades del formulario.</summary>
        public static readonly IReadOnlyDictionary<string, string> Campos = new Dictionary<string, string>
        {
            ["Tipo de equipo"] = nameof(TipoEquipo),
            ["Marca y modelo"] = nameof(MarcaModelo),
            ["Número de serie"] = nameof(NumeroSerie),
            ["número de serie"] = nameof(NumeroSerie)
        };

        /// <summary>Identificador (0 al registrar).</summary>
        public int IdEquipo { get; set; }
        /// <summary>Código visible (solo lectura al editar).</summary>
        public string CodigoEquipo { get; set; } = string.Empty;

        /// <summary>Tipo (ONT, router…).</summary>
        [Required(ErrorMessage = "Ingrese el tipo de equipo.")]
        [StringLength(60, ErrorMessage = "Máximo 60 caracteres.")]
        [Display(Name = "Tipo de equipo")]
        public string TipoEquipo { get; set; } = string.Empty;

        /// <summary>Marca y modelo.</summary>
        [Required(ErrorMessage = "Ingrese la marca y el modelo.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        [Display(Name = "Marca y modelo")]
        public string MarcaModelo { get; set; } = string.Empty;

        /// <summary>Número de serie (único, RN-03).</summary>
        [Required(ErrorMessage = "Ingrese el número de serie.")]
        [StringLength(80, ErrorMessage = "Máximo 80 caracteres.")]
        [Display(Name = "Número de serie")]
        public string NumeroSerie { get; set; } = string.Empty;

        /// <summary>Contrato asignado (vacío = en bodega).</summary>
        [Display(Name = "Contrato asignado")]
        public int? IdContrato { get; set; }

        /// <summary>Estado del equipo.</summary>
        [Display(Name = "Estado")]
        public EstadoEquipo Estado { get; set; } = EstadoEquipo.Disponible;

        /// <summary>Contratos para elegir.</summary>
        public IEnumerable<SelectListItem> Contratos { get; set; } = Enumerable.Empty<SelectListItem>();

        /// <summary>Crea el formulario a partir del equipo guardado.</summary>
        /// <param name="e">Equipo.</param>
        /// <returns>Formulario.</returns>
        public static EquipoFormViewModel Desde(Equipo e) => new()
        {
            IdEquipo = e.IdEquipo,
            CodigoEquipo = e.CodigoEquipo,
            TipoEquipo = e.TipoEquipo,
            MarcaModelo = e.MarcaModelo,
            NumeroSerie = e.NumeroSerie,
            IdContrato = e.IdContrato,
            Estado = e.Estado
        };

        /// <summary>Convierte el formulario al modelo del dominio.</summary>
        /// <returns>Equipo.</returns>
        public Equipo AEquipo() => new()
        {
            TipoEquipo = TipoEquipo.Trim(),
            MarcaModelo = MarcaModelo.Trim(),
            NumeroSerie = NumeroSerie.Trim(),
            IdContrato = IdContrato,
            Estado = Estado
        };
    }
}
