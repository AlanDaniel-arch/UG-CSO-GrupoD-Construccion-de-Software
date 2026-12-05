// Archivo:   Models/ClienteFormViewModel.cs
// Propósito: Formulario de alta (RF-04) y edición (RF-07) de un cliente, con validación declarativa.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Web.Models
{
    /// <summary>
    /// Datos del cliente. Las DataAnnotations dan la primera validación (también en el navegador); la definitiva
    /// la hace <c>ValidadorCliente</c> en el servicio (cédula/RUC con dígito verificador, formatos).
    /// </summary>
    public class ClienteFormViewModel
    {
        /// <summary>Traducción de los campos del dominio a las propiedades del formulario (para ubicar cada error).</summary>
        public static readonly IReadOnlyDictionary<string, string> Campos = new Dictionary<string, string>
        {
            ["Cédula o RUC"] = nameof(Identificacion),
            ["Nombres y apellidos"] = nameof(NombresApellidos),
            ["Dirección"] = nameof(Direccion),
            ["Teléfono"] = nameof(Telefono),
            ["Correo"] = nameof(Correo),
            ["Plan"] = nameof(IdPlan)
        };

        /// <summary>Identificador (0 al registrar).</summary>
        public int IdCliente { get; set; }

        /// <summary>Cédula (10 dígitos) o RUC (13 dígitos).</summary>
        [Required(ErrorMessage = "Ingrese la cédula o el RUC.")]
        [RegularExpression(@"^\d{10}(\d{3})?$", ErrorMessage = "La cédula tiene 10 dígitos y el RUC 13.")]
        [Display(Name = "Cédula o RUC")]
        public string Identificacion { get; set; } = string.Empty;

        /// <summary>Nombres y apellidos.</summary>
        [Required(ErrorMessage = "Ingrese los nombres y apellidos.")]
        [StringLength(150, ErrorMessage = "Máximo 150 caracteres.")]
        [Display(Name = "Nombres y apellidos")]
        public string NombresApellidos { get; set; } = string.Empty;

        /// <summary>Dirección de instalación.</summary>
        [Required(ErrorMessage = "Ingrese la dirección.")]
        [StringLength(255, ErrorMessage = "Máximo 255 caracteres.")]
        [Display(Name = "Dirección")]
        public string Direccion { get; set; } = string.Empty;

        /// <summary>Teléfono.</summary>
        [Required(ErrorMessage = "Ingrese el teléfono.")]
        [RegularExpression(@"^\d{7,15}$", ErrorMessage = "Entre 7 y 15 dígitos, sin espacios.")]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = string.Empty;

        /// <summary>Correo electrónico.</summary>
        [Required(ErrorMessage = "Ingrese el correo.")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
        [StringLength(120, ErrorMessage = "Máximo 120 caracteres.")]
        [Display(Name = "Correo")]
        public string Correo { get; set; } = string.Empty;

        /// <summary>Plan del contrato (solo al registrar).</summary>
        [Display(Name = "Plan")]
        public int IdPlan { get; set; }

        /// <summary>Planes activos para elegir (solo al registrar).</summary>
        public IEnumerable<SelectListItem> Planes { get; set; } = Enumerable.Empty<SelectListItem>();

        /// <summary>Crea el formulario de edición a partir del cliente guardado.</summary>
        /// <param name="c">Cliente.</param>
        /// <returns>Formulario con los datos actuales.</returns>
        public static ClienteFormViewModel Desde(Cliente c) => new()
        {
            IdCliente = c.IdCliente,
            Identificacion = c.Identificacion,
            NombresApellidos = c.NombresApellidos,
            Direccion = c.Direccion,
            Telefono = c.Telefono,
            Correo = c.Correo
        };

        /// <summary>Convierte el formulario al modelo del dominio (los textos se recortan).</summary>
        /// <param name="fechaRegistro">Fecha de registro que se conserva (o hoy, si es nuevo).</param>
        /// <returns>Cliente.</returns>
        public Cliente ACliente(DateTime fechaRegistro) => new()
        {
            IdCliente = IdCliente,
            Identificacion = Identificacion.Trim(),
            NombresApellidos = NombresApellidos.Trim(),
            Direccion = Direccion.Trim(),
            Telefono = Telefono.Trim(),
            Correo = Correo.Trim(),
            FechaRegistro = fechaRegistro
        };
    }
}
