// Archivo:   Reportes/ReporteFacturacionPdf.cs
// Propósito: Exporta la información de facturación a PDF (RF-18): resumen, facturas y pagos.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SistemaGestionISP.Models;
using SistemaGestionISP.Web.Infraestructura;

namespace SistemaGestionISP.Web.Reportes
{
    /// <summary>
    /// Genera el PDF de facturación con QuestPDF (licencia Community, gratuita para uso académico). Es el
    /// equivalente en el servidor del botón «Exportar PDF» del prototipo (<c>app.js</c>, jsPDF), limitado a la
    /// información del Módulo 3. Solo da formato: los datos ya vienen filtrados por <c>FacturaService</c>.
    /// </summary>
    public static class ReporteFacturacionPdf
    {
        static ReporteFacturacionPdf()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        /// <summary>Crea el PDF.</summary>
        /// <param name="facturas">Facturas a incluir (con el filtro aplicado).</param>
        /// <param name="pagos">Historial de pagos.</param>
        /// <param name="filtro">Descripción del filtro aplicado (para el encabezado).</param>
        /// <param name="generadoPor">Usuario que exporta.</param>
        /// <param name="fecha">Fecha y hora de generación.</param>
        /// <returns>El documento PDF.</returns>
        public static byte[] Generar(IReadOnlyList<Factura> facturas, IReadOnlyList<Pago> pagos, string filtro, string generadoPor, DateTime fecha)
        {
            ArgumentNullException.ThrowIfNull(facturas);
            ArgumentNullException.ThrowIfNull(pagos);
            return Document.Create(documento =>
            {
                documento.Page(pagina =>
                {
                    pagina.Size(PageSizes.A4);
                    pagina.Margin(36);
                    pagina.DefaultTextStyle(t => t.FontSize(9));

                    pagina.Header().Column(c =>
                    {
                        c.Item().Text("ISP Manager · Reporte de facturación").FontSize(16).SemiBold().FontColor("#0b2447");
                        c.Item().Text($"Filtro: {filtro} · Generado por {generadoPor} el {fecha.ToString("dd/MM/yyyy HH:mm", Opciones.Cultura)}")
                            .FontColor(Colors.Grey.Darken1);
                    });

                    pagina.Content().PaddingVertical(12).Column(c =>
                    {
                        c.Spacing(14);
                        c.Item().Element(e => Resumen(e, facturas, pagos));
                        c.Item().Text("Facturas").FontSize(12).SemiBold();
                        c.Item().Element(e => TablaFacturas(e, facturas));
                        c.Item().Text("Historial de pagos").FontSize(12).SemiBold();
                        c.Item().Element(e => TablaPagos(e, pagos));
                    });

                    pagina.Footer().AlignCenter().Text(t =>
                    {
                        t.Span("Grupo D · Construcción de Software · Universidad de Guayaquil · Página ");
                        t.CurrentPageNumber();
                        t.Span(" de ");
                        t.TotalPages();
                    });
                });
            }).GeneratePdf();
        }

        private static void Resumen(IContainer contenedor, IReadOnlyList<Factura> facturas, IReadOnlyList<Pago> pagos)
        {
            decimal porCobrar = facturas.Where(f => f.Estado != EstadoFactura.Pagada).Sum(f => f.ValorTotal);
            contenedor.Row(fila =>
            {
                Indicador(fila.RelativeItem(), "Facturas", facturas.Count.ToString(Opciones.Cultura));
                Indicador(fila.RelativeItem(), "Pendientes", facturas.Count(f => f.Estado == EstadoFactura.Pendiente).ToString(Opciones.Cultura));
                Indicador(fila.RelativeItem(), "Vencidas", facturas.Count(f => f.Estado == EstadoFactura.Vencida).ToString(Opciones.Cultura));
                Indicador(fila.RelativeItem(), "Por cobrar", Opciones.Moneda(porCobrar));
                Indicador(fila.RelativeItem(), "Recaudado", Opciones.Moneda(pagos.Sum(p => p.ValorPagado)));
            });
        }

        private static void Indicador(IContainer celda, string titulo, string valor) =>
            celda.Padding(4).Border(0.5f).BorderColor(Colors.Grey.Lighten1).Padding(6).Column(c =>
            {
                c.Item().Text(titulo).FontColor(Colors.Grey.Darken1);
                c.Item().Text(valor).FontSize(12).SemiBold();
            });

        private static void TablaFacturas(IContainer contenedor, IReadOnlyList<Factura> facturas)
        {
            contenedor.Table(tabla =>
            {
                tabla.ColumnsDefinition(c =>
                {
                    c.ConstantColumn(80); c.RelativeColumn(2); c.ConstantColumn(80);
                    c.ConstantColumn(58); c.ConstantColumn(58); c.ConstantColumn(62); c.ConstantColumn(54);
                });
                Encabezado(tabla, "Factura", "Cliente", "Contrato", "Emisión", "Vence", "Valor", "Estado");
                foreach (var f in facturas)
                {
                    Celda(tabla, f.CodigoFactura); Celda(tabla, f.NombreCliente); Celda(tabla, f.CodigoContrato);
                    Celda(tabla, Opciones.Fecha(f.FechaEmision)); Celda(tabla, Opciones.Fecha(f.FechaVencimiento));
                    Celda(tabla, Opciones.Moneda(f.ValorTotal)); Celda(tabla, f.Estado.ATexto());
                }
                if (facturas.Count == 0) tabla.Cell().ColumnSpan(7).Padding(4).Text("Sin facturas para este filtro.").Italic();
            });
        }

        private static void TablaPagos(IContainer contenedor, IReadOnlyList<Pago> pagos)
        {
            contenedor.Table(tabla =>
            {
                tabla.ColumnsDefinition(c =>
                {
                    c.ConstantColumn(80); c.ConstantColumn(80); c.RelativeColumn(2); c.ConstantColumn(60); c.ConstantColumn(64); c.ConstantColumn(70);
                });
                Encabezado(tabla, "Pago", "Factura", "Cliente", "Fecha", "Valor", "Método");
                foreach (var p in pagos)
                {
                    Celda(tabla, p.CodigoPago); Celda(tabla, p.CodigoFactura); Celda(tabla, p.NombreCliente);
                    Celda(tabla, Opciones.Fecha(p.FechaPago)); Celda(tabla, Opciones.Moneda(p.ValorPagado)); Celda(tabla, p.Metodo.ATexto());
                }
                if (pagos.Count == 0) tabla.Cell().ColumnSpan(6).Padding(4).Text("Sin pagos registrados.").Italic();
            });
        }

        private static void Encabezado(TableDescriptor tabla, params string[] titulos)
        {
            tabla.Header(h =>
            {
                foreach (var t in titulos)
                {
                    h.Cell().Background("#0b2447").Padding(4).Text(t).FontColor(Colors.White).SemiBold();
                }
            });
        }

        private static void Celda(TableDescriptor tabla, string texto) =>
            tabla.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(texto);
    }
}
