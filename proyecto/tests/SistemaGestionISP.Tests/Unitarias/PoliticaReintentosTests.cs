// Archivo:   Unitarias/PoliticaReintentosTests.cs
// Propósito: Pruebas de los reintentos con espera exponencial (técnica T3) sin dormir: la espera se inyecta.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Net.Sockets;
using SistemaGestionISP.Data;
using SistemaGestionISP.Excepciones;

namespace SistemaGestionISP.Tests.Unitarias
{
    /// <summary>Pruebas de <see cref="PoliticaReintentos"/> y de la clasificación de errores de <see cref="ConexionBD"/>.</summary>
    public class PoliticaReintentosTests
    {
        private readonly List<int> esperas = new();
        private readonly List<int> avisos = new();

        private PoliticaReintentos Politica(int intentos = 3, int esperaMs = 500) =>
            new(intentos, esperaMs, ex => ex is TimeoutException, esperas.Add, (intento, _) => avisos.Add(intento));

        [Fact]
        public void Ejecutar_PrimerIntentoCorrecto_NoEsperaNiReintenta()
        {
            int llamadas = 0;

            int resultado = Politica().Ejecutar(() => { llamadas++; return 42; });

            Assert.Equal(42, resultado);
            Assert.Equal(1, llamadas);
            Assert.Empty(esperas);
        }

        [Fact]
        public void Ejecutar_FalloTransitorioQueSeRecupera_DevuelveElResultadoConEsperaExponencial()
        {
            int llamadas = 0;

            string resultado = Politica().Ejecutar(() =>
            {
                llamadas++;
                if (llamadas < 3) throw new TimeoutException("MySQL no responde");
                return "conectado";
            });

            Assert.Equal("conectado", resultado);
            Assert.Equal(3, llamadas);
            Assert.Equal(new[] { 500, 1000 }, esperas);   // base, base×2
            Assert.Equal(new[] { 1, 2 }, avisos);
        }

        [Fact]
        public void Ejecutar_FalloTransitorioPersistente_LanzaConexionBDExceptionTrasAgotarLosIntentos()
        {
            int llamadas = 0;
            var ultimo = new TimeoutException("tercer intento");

            var ex = Assert.Throws<ConexionBDException>(() => Politica().Ejecutar<int>(() =>
            {
                llamadas++;
                throw llamadas == 3 ? ultimo : new TimeoutException("intento " + llamadas);
            }));

            Assert.Equal(3, llamadas);
            Assert.Equal(3, ex.Intentos);
            Assert.Same(ultimo, ex.InnerException);
            Assert.Equal(new[] { 500, 1000 }, esperas);   // no se espera después del último intento
            Assert.Equal(new[] { 1, 2, 3 }, avisos);
        }

        [Fact]
        public void Ejecutar_FalloNoTransitorio_SePropagaSinReintentar()
        {
            int llamadas = 0;

            Assert.Throws<InvalidOperationException>(() => Politica().Ejecutar<int>(() =>
            {
                llamadas++;
                throw new InvalidOperationException("SQL incorrecto");
            }));

            Assert.Equal(1, llamadas);
            Assert.Empty(esperas);
        }

        [Theory]
        [InlineData(1, 500)]
        [InlineData(2, 1000)]
        [InlineData(3, 2000)]
        public void CalcularEspera_DuplicaLaEsperaEnCadaIntento(int intento, int esperado)
        {
            Assert.Equal(esperado, Politica().CalcularEspera(intento));
        }

        [Fact]
        public void Constructor_ArgumentosInvalidos_SeRechazan()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new PoliticaReintentos(0, 100, _ => true));
            Assert.Throws<ArgumentOutOfRangeException>(() => new PoliticaReintentos(3, -1, _ => true));
            Assert.Throws<ArgumentNullException>(() => new PoliticaReintentos(3, 100, null!));
        }

        [Fact]
        public void EsErrorDeConexion_ClasificaLosErroresTransitorios()
        {
            Assert.True(ConexionBD.EsErrorDeConexion(new TimeoutException()));
            Assert.True(ConexionBD.EsErrorDeConexion(new SocketException()));
            Assert.False(ConexionBD.EsErrorDeConexion(new InvalidOperationException()));
            Assert.False(ConexionBD.EsErrorDeConexion(new ArgumentException()));
        }
    }
}
