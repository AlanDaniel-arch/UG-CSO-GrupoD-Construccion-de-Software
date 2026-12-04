// Archivo:   Data/PoliticaReintentos.cs
// Propósito: Técnica de tolerancia a fallos: reintentos con espera exponencial ante fallos transitorios.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
// Autoría:   Jefferson Olvera (algoritmo original, rama jefferson/u1-s6-tolerancia-fallos);
//            se agregan la espera inyectable (pruebas sin dormir), el aviso de cada reintento y la
//            validación de argumentos.

using SistemaGestionISP.Excepciones;

namespace SistemaGestionISP.Data
{
    /// <summary>
    /// Reintentos con espera exponencial (retry con backoff).
    /// <para>
    /// Controla fallos transitorios: MySQL arrancando, un corte breve de red o demasiadas conexiones.
    /// Es recuperación hacia adelante por reintento: se repite la operación. El grado de tolerancia
    /// es degradación aceptable (fail-soft): si el fallo no desaparece, se lanza
    /// <see cref="ConexionBDException"/> y la aplicación sigue abierta.
    /// </para>
    /// <para>
    /// La operación se ejecuta hasta <see cref="MaxIntentos"/> veces y entre intentos espera
    /// 1×, 2×, 4×… <see cref="EsperaBaseMs"/>. Los fallos que no son transitorios (SQL incorrecto,
    /// dato duplicado, acceso denegado) se propagan al instante, sin reintentar.
    /// </para>
    /// </summary>
    public class PoliticaReintentos
    {
        /// <summary>Número máximo de intentos (incluye el primero).</summary>
        public int MaxIntentos { get; }

        /// <summary>Espera antes del segundo intento, en milisegundos; se duplica en cada intento.</summary>
        public int EsperaBaseMs { get; }

        private readonly Func<Exception, bool> esTransitoria;
        private readonly Action<int> esperar;
        private readonly Action<int, Exception>? alReintentar;

        /// <summary>Crea la política.</summary>
        /// <param name="maxIntentos">Intentos totales; mínimo 1.</param>
        /// <param name="esperaBaseMs">Espera base en milisegundos; mínimo 0.</param>
        /// <param name="esTransitoria">Decide si una excepción merece reintento.</param>
        /// <param name="esperar">Cómo esperar (por defecto <see cref="Thread.Sleep(int)"/>); las pruebas
        /// pasan una función que solo registra la espera.</param>
        /// <param name="alReintentar">Se invoca con el número de intento fallido y su error, para
        /// registrarlo en el log.</param>
        public PoliticaReintentos(int maxIntentos, int esperaBaseMs, Func<Exception, bool> esTransitoria,
            Action<int>? esperar = null, Action<int, Exception>? alReintentar = null)
        {
            if (maxIntentos < 1) throw new ArgumentOutOfRangeException(nameof(maxIntentos), "Debe haber al menos un intento.");
            if (esperaBaseMs < 0) throw new ArgumentOutOfRangeException(nameof(esperaBaseMs), "La espera no puede ser negativa.");

            MaxIntentos = maxIntentos;
            EsperaBaseMs = esperaBaseMs;
            this.esTransitoria = esTransitoria ?? throw new ArgumentNullException(nameof(esTransitoria));
            this.esperar = esperar ?? Thread.Sleep;
            this.alReintentar = alReintentar;
        }

        /// <summary>Espera que se aplica después del intento fallido número <paramref name="intento"/>.</summary>
        /// <param name="intento">Intento fallido (1, 2, …).</param>
        /// <returns>Milisegundos: base × 2^(intento − 1).</returns>
        public int CalcularEspera(int intento) => EsperaBaseMs * (1 << (intento - 1));

        /// <summary>
        /// Ejecuta la acción con la política. Devuelve su resultado si algún intento funciona.
        /// </summary>
        /// <typeparam name="T">Tipo del resultado.</typeparam>
        /// <param name="accion">Operación que puede fallar de forma transitoria.</param>
        /// <returns>El resultado del primer intento exitoso.</returns>
        /// <exception cref="ConexionBDException">Si todos los intentos fallan con errores transitorios.</exception>
        public T Ejecutar<T>(Func<T> accion)
        {
            ArgumentNullException.ThrowIfNull(accion);
            Exception? ultimo = null;

            for (int intento = 1; intento <= MaxIntentos; intento++)
            {
                try
                {
                    return accion();
                }
                catch (Exception ex) when (esTransitoria(ex))
                {
                    ultimo = ex;
                    alReintentar?.Invoke(intento, ex);
                    if (intento < MaxIntentos)
                    {
                        esperar(CalcularEspera(intento));
                    }
                }
            }

            throw new ConexionBDException(MaxIntentos, ultimo);
        }
    }
}
