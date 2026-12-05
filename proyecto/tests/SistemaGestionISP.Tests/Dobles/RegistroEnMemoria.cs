// Archivo:   Dobles/RegistroEnMemoria.cs
// Propósito: Doble del registro de errores que guarda los eventos en memoria, para comprobar qué se registró.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Collections.Concurrent;
using SistemaGestionISP.Infraestructura;

namespace SistemaGestionISP.Tests.Dobles
{
    /// <summary>Un evento registrado: nivel, mensaje y excepción.</summary>
    /// <param name="Nivel">INFO, ADVERTENCIA o ERROR.</param>
    /// <param name="Mensaje">Mensaje.</param>
    /// <param name="Excepcion">Excepción asociada o <c>null</c>.</param>
    public sealed record EventoRegistrado(string Nivel, string Mensaje, Exception? Excepcion);

    /// <summary>Registro de errores en memoria (seguro entre hilos, porque la web atiende peticiones en paralelo).</summary>
    public class RegistroEnMemoria : IRegistroErrores
    {
        /// <summary>Eventos en el orden en que llegaron.</summary>
        public ConcurrentQueue<EventoRegistrado> Eventos { get; } = new();

        /// <inheritdoc />
        public void Informacion(string mensaje) => Eventos.Enqueue(new("INFO", mensaje, null));

        /// <inheritdoc />
        public void Advertencia(string mensaje, Exception? excepcion = null) => Eventos.Enqueue(new("ADVERTENCIA", mensaje, excepcion));

        /// <inheritdoc />
        public void Error(string mensaje, Exception? excepcion = null) => Eventos.Enqueue(new("ERROR", mensaje, excepcion));

        /// <summary>Indica si se registró alguna excepción del tipo indicado.</summary>
        /// <typeparam name="T">Tipo de excepción.</typeparam>
        /// <returns><c>true</c> si hay al menos una.</returns>
        public bool Contiene<T>() where T : Exception => Eventos.Any(e => e.Excepcion is T);
    }
}
