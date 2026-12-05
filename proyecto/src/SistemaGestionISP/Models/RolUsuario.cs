// Archivo:   Models/RolUsuario.cs
// Propósito: Los cinco roles operativos del V2 (§2.4, Tabla 10) y su conversión desde/hacia la base de datos.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Models
{
    /// <summary>Roles del personal del ISP (columna <c>usuarios.rol</c>).</summary>
    public enum RolUsuario
    {
        /// <summary>Gestión integral; edita los cuatro módulos y restaura datos.</summary>
        Administrador,
        /// <summary>Consulta los cuatro módulos en solo lectura.</summary>
        Gerente,
        /// <summary>Gestiona clientes y contratos y registra solicitudes de soporte.</summary>
        Secretario,
        /// <summary>Emite facturas y registra pagos.</summary>
        Cajero,
        /// <summary>Administra planes y equipos y atiende el soporte (en la base: «Técnico»).</summary>
        Tecnico
    }

    /// <summary>Conversión entre <see cref="RolUsuario"/> y el texto del ENUM de MySQL.</summary>
    public static class RolUsuarioTexto
    {
        private const string TecnicoEnBaseDeDatos = "Técnico";

        /// <summary>Convierte el texto almacenado en la base de datos al enum.</summary>
        /// <param name="texto">Valor de <c>usuarios.rol</c>.</param>
        /// <returns>Rol equivalente.</returns>
        /// <exception cref="ArgumentException">Si el texto no corresponde a ningún rol.</exception>
        public static RolUsuario DesdeBaseDeDatos(string texto)
        {
            if (string.Equals(texto, TecnicoEnBaseDeDatos, StringComparison.OrdinalIgnoreCase))
                return RolUsuario.Tecnico;
            if (Enum.TryParse(texto, ignoreCase: true, out RolUsuario rol) && Enum.IsDefined(rol))
                return rol;
            throw new ArgumentException($"Rol desconocido en la base de datos: '{texto}'.", nameof(texto));
        }

        /// <summary>Texto que se guarda en la base de datos para el rol.</summary>
        /// <param name="rol">Rol del usuario.</param>
        /// <returns>Valor del ENUM de MySQL.</returns>
        public static string ABaseDeDatos(this RolUsuario rol)
        {
            return rol == RolUsuario.Tecnico ? TecnicoEnBaseDeDatos : rol.ToString();
        }
    }
}
