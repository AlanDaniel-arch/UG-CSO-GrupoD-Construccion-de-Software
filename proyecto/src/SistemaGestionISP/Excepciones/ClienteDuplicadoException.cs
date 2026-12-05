// Archivo:   Excepciones/ClienteDuplicadoException.cs
// Propósito: Violación de la regla RN-01 (identificación única del cliente).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
// Autoría:   Jefferson Olvera (rama jefferson/u1-s6-tolerancia-fallos); adaptada a «Identificacion» (cédula o RUC).

namespace SistemaGestionISP.Excepciones
{
    /// <summary>
    /// Se lanza al registrar un cliente cuya cédula o RUC ya existe (restricción UNIQUE de
    /// <c>clientes.identificacion</c>, regla RN-01). Traduce el error 1062 de MySQL a un concepto
    /// del dominio, para que las capas superiores no dependan de los códigos de MySQL.
    /// </summary>
    public class ClienteDuplicadoException : IspException
    {
        /// <summary>Identificación repetida.</summary>
        public string Identificacion { get; } = string.Empty;

        /// <summary>Crea la excepción con un mensaje genérico.</summary>
        public ClienteDuplicadoException()
            : base("Ya existe un cliente con esa identificación (RN-01).")
        {
        }

        /// <summary>Crea la excepción para la identificación indicada.</summary>
        /// <param name="identificacion">Cédula o RUC repetido.</param>
        public ClienteDuplicadoException(string identificacion)
            : this(identificacion, null)
        {
        }

        /// <summary>Crea la excepción conservando el error original de la base de datos.</summary>
        /// <param name="identificacion">Cédula o RUC repetido.</param>
        /// <param name="interna">Error de MySQL (número 1062).</param>
        public ClienteDuplicadoException(string identificacion, Exception? interna)
            : base($"Ya existe un cliente registrado con la identificación {identificacion} (RN-01).", interna)
        {
            Identificacion = identificacion;
        }
    }
}
