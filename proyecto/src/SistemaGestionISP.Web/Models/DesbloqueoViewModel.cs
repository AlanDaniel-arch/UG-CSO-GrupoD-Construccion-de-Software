// Archivo:   Models/DesbloqueoViewModel.cs
// Propósito: Formulario con el que el Administrador desbloquea una cuenta (RNF-05, V2 §9.3).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.ComponentModel.DataAnnotations;

namespace SistemaGestionISP.Web.Models
{
    /// <summary>Cuenta que se quiere desbloquear.</summary>
    public class DesbloqueoViewModel
    {
        /// <summary>Nombre de usuario de la cuenta bloqueada.</summary>
        [Required(ErrorMessage = "Ingrese el usuario que desea desbloquear.")]
        [StringLength(50, ErrorMessage = "El usuario no puede superar los 50 caracteres.")]
        [Display(Name = "Usuario")]
        public string Usuario { get; set; } = string.Empty;
    }
}
