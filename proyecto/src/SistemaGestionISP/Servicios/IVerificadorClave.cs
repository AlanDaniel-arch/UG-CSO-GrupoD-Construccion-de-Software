// Archivo:   Servicios/IVerificadorClave.cs
// Propósito: Abstracción del algoritmo de hash de contraseñas (V2 §9.3), para poder cambiarlo sin tocar AuthService.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Servicios
{
    /// <summary>Genera y verifica hashes de contraseñas con sal (RNF-03).</summary>
    public interface IVerificadorClave
    {
        /// <summary>Genera el hash con sal aleatoria de una contraseña.</summary>
        /// <param name="clave">Contraseña en texto plano.</param>
        /// <returns>Hash listo para guardar en <c>usuarios.clave_hash</c>.</returns>
        string GenerarHash(string clave);

        /// <summary>Comprueba si la contraseña corresponde al hash almacenado.</summary>
        /// <param name="clave">Contraseña escrita por el usuario.</param>
        /// <param name="hashAlmacenado">Valor de <c>usuarios.clave_hash</c>.</param>
        /// <returns><c>true</c> si coinciden.</returns>
        bool Verificar(string clave, string hashAlmacenado);
    }
}
