// Archivo:   Excepciones/RegistroNoEncontradoException.cs
// Propósito: Operación sobre un registro que no existe (detección de referencias inválidas).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
// Autoría:   Jefferson Olvera (rama jefferson/u1-s6-tolerancia-fallos).

namespace SistemaGestionISP.Excepciones
{
    /// <summary>
    /// Se lanza al consultar o modificar un registro que no existe, por ejemplo un plan inexistente
    /// al registrar un contrato (error 1452 de clave foránea en MySQL).
    /// </summary>
    public class RegistroNoEncontradoException : IspException
    {
        /// <summary>Entidad buscada (por ejemplo, «plan»).</summary>
        public string Entidad { get; } = string.Empty;

        /// <summary>Identificador buscado.</summary>
        public int Id { get; }

        /// <summary>Crea la excepción con un mensaje genérico.</summary>
        public RegistroNoEncontradoException()
            : base("No se encontró el registro solicitado.")
        {
        }

        /// <summary>Crea la excepción con un mensaje libre.</summary>
        /// <param name="mensaje">Descripción del problema.</param>
        public RegistroNoEncontradoException(string mensaje)
            : base(mensaje)
        {
        }

        /// <summary>Crea la excepción conservando la causa original.</summary>
        /// <param name="mensaje">Descripción del problema.</param>
        /// <param name="interna">Excepción que originó el problema.</param>
        public RegistroNoEncontradoException(string mensaje, Exception? interna)
            : base(mensaje, interna)
        {
        }

        /// <summary>Crea la excepción para una entidad y un identificador concretos.</summary>
        /// <param name="entidad">Entidad buscada.</param>
        /// <param name="id">Identificador buscado.</param>
        /// <param name="interna">Causa original, si la hay.</param>
        public RegistroNoEncontradoException(string entidad, int id, Exception? interna = null)
            : base($"No se encontró {entidad} con ID {id}.", interna)
        {
            Entidad = entidad;
            Id = id;
        }
    }
}
