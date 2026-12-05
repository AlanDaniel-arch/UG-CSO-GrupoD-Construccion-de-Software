// Archivo:   Servicios/PanelService.cs
// Propósito: Indicadores del panel general (RF-24), con las facturas vencidas ya actualizadas (RN-04).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Models;
using SistemaGestionISP.Repositories;

namespace SistemaGestionISP.Servicios
{
    /// <summary>
    /// Servicio del panel general (RF-24). Antes de calcular, aplica RN-04 (marca como Vencidas las facturas
    /// Pendientes cuyo vencimiento pasó), para que «valores por cobrar» y «facturas vencidas» coincidan con lo
    /// que muestra el módulo de facturación.
    /// </summary>
    public class PanelService
    {
        private readonly IPanelRepositorio panel;
        private readonly IRegistroFacturas facturas;
        private readonly Func<DateTime> hoy;

        /// <summary>Recibe sus dependencias por constructor (inyección de dependencias).</summary>
        /// <param name="panel">Consulta de indicadores.</param>
        /// <param name="facturas">Escritura de facturas, para aplicar RN-04.</param>
        /// <param name="hoy">Reloj inyectable (para las pruebas); por defecto, la fecha del sistema.</param>
        public PanelService(IPanelRepositorio panel, IRegistroFacturas facturas, Func<DateTime>? hoy = null)
        {
            this.panel = panel ?? throw new ArgumentNullException(nameof(panel));
            this.facturas = facturas ?? throw new ArgumentNullException(nameof(facturas));
            this.hoy = hoy ?? (() => DateTime.Today);
        }

        /// <summary>RF-24: indicadores del negocio.</summary>
        /// <returns>Clientes, recaudación, cartera, soporte y catálogo.</returns>
        public IndicadoresNegocio Obtener()
        {
            facturas.MarcarVencidas(hoy());
            return panel.ObtenerIndicadores();
        }
    }
}
