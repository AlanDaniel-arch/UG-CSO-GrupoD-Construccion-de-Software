// Archivo:   Models/LoginViewModel.cs
// Propósito: Formulario de inicio de sesión (RF-01) con validación declarativa.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.ComponentModel.DataAnnotations;

namespace SistemaGestionISP.Web.Models
{
    /// <summary>Datos del formulario de ingreso. Las longitudes siguen la tabla <c>usuarios</c> (V2, Anexo B).</summary>
    public class LoginViewModel
    {
        /// <summary>Nombre de usuario.</summary>
        [Required(ErrorMessage = "Ingrese su usuario.")]
        [StringLength(50, ErrorMessage = "El usuario no puede superar los 50 caracteres.")]
        [Display(Name = "Usuario")]
        public string Usuario { get; set; } = string.Empty;

        /// <summary>Contraseña (nunca se vuelve a mostrar ni se guarda en el log).</summary>
        [Required(ErrorMessage = "Ingrese su contraseña.")]
        [StringLength(100, ErrorMessage = "La contraseña no puede superar los 100 caracteres.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Clave { get; set; } = string.Empty;
    }
}
