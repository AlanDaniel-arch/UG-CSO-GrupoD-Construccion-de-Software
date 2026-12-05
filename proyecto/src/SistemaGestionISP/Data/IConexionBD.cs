// Archivo:   Data/IConexionBD.cs
// Propósito: Abstracción del proveedor de conexiones (DIP): permite sustituir MySQL por un doble en las pruebas.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using MySql.Data.MySqlClient;

namespace SistemaGestionISP.Data
{
    /// <summary>
    /// Abstracción del acceso a la base de datos (principio de inversión de dependencias, V2 §7.2).
    /// Los repositorios dependen de esta interfaz y no de la clase concreta <see cref="ConexionBD"/>.
    /// </summary>
    public interface IConexionBD
    {
        /// <summary>Crea una conexión nueva sin abrirla.</summary>
        /// <returns>Conexión cerrada; quien la usa debe liberarla.</returns>
        MySqlConnection ObtenerConexion();

        /// <summary>
        /// Crea y abre una conexión aplicando la política de reintentos y el tiempo límite
        /// (tolerancia a fallos, V2 §9.4: «pérdida de conexión con MySQL»).
        /// </summary>
        /// <returns>Conexión abierta; quien la usa debe liberarla.</returns>
        /// <exception cref="Excepciones.ConexionBDException">Si MySQL no responde tras los reintentos.</exception>
        MySqlConnection AbrirConexion();
    }
}
