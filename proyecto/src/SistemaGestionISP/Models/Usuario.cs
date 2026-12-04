// Archivo:   Models/Usuario.cs
// Propósito: Entidad Usuario (tabla usuarios), con las columnas del cambio CC-01 para el bloqueo de cuentas.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Models
{
    /// <summary>Cuenta del personal del ISP que inicia sesión en el sistema (componente transversal de acceso).</summary>
    public class Usuario
    {
        /// <summary>Identificador autoincremental (usuarios.id_usuario).</summary>
        public int IdUsuario { get; set; }

        /// <summary>Nombre de usuario para iniciar sesión; único.</summary>
        public string NombreUsuario { get; set; } = string.Empty;

        /// <summary>Nombre completo de la persona.</summary>
        public string NombreCompleto { get; set; } = string.Empty;

        /// <summary>Correo institucional; único.</summary>
        public string Correo { get; set; } = string.Empty;

        /// <summary>Hash PBKDF2 de la contraseña (RNF-03: nunca se guarda en texto plano).</summary>
        public string ClaveHash { get; set; } = string.Empty;

        /// <summary>Rol operativo, que determina los módulos permitidos.</summary>
        public RolUsuario Rol { get; set; }

        /// <summary>Si es <c>false</c>, la cuenta está desactivada (usuarios.estado = 'Inactivo').</summary>
        public bool Activo { get; set; } = true;

        /// <summary>Intentos fallidos consecutivos (CC-01: usuarios.intentos_fallidos).</summary>
        public int IntentosFallidos { get; set; }

        /// <summary>Cuenta bloqueada tras tres intentos fallidos (CC-01: usuarios.bloqueada).</summary>
        public bool Bloqueada { get; set; }
    }
}
