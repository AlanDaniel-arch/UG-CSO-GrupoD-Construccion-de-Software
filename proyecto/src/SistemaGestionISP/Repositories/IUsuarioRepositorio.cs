// Archivo:   Repositories/IUsuarioRepositorio.cs
// Propósito: Contrato de acceso a datos de las cuentas de usuario (componente transversal de acceso).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>
    /// Persistencia de las cuentas de usuario (V2 §9.3). <c>AuthService</c> depende de esta interfaz,
    /// por lo que las pruebas pueden usar una implementación en memoria (principio L, V2 §7.2).
    /// </summary>
    public interface IUsuarioRepositorio
    {
        /// <summary>Busca una cuenta por su nombre de usuario.</summary>
        /// <param name="usuario">Nombre de usuario (sin distinguir mayúsculas).</param>
        /// <returns>La cuenta o <c>null</c> si no existe.</returns>
        Usuario? BuscarPorNombre(string usuario);

        /// <summary>
        /// Guarda el estado de acceso de la cuenta: intentos fallidos y bloqueo (columnas del CC-01).
        /// </summary>
        /// <param name="usuario">Cuenta con los valores actualizados.</param>
        void Actualizar(Usuario usuario);
    }
}
