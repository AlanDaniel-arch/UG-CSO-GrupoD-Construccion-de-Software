// Archivo:   Repositories/IContactoRepositorio.cs
// Propósito: Contrato (interfaz) de la lectura del canal de contacto publicado (RF-23).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>Lectura de la configuración de contacto (tabla <c>configuracion_contacto</c>, RF-23).</summary>
    public interface IContactoRepositorio
    {
        /// <summary>Devuelve la configuración vigente (la primera fila).</summary>
        /// <returns>La configuración o <c>null</c> si la tabla está vacía.</returns>
        ConfiguracionContacto? Obtener();
    }
}
