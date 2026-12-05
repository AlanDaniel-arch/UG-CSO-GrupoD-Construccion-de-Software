// Archivo:   Models/FacturasViewModel.cs
// Propósito: Lista de facturas con sus filtros por estado y por cliente (RF-14).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Web.Models
{
    /// <summary>Facturas filtradas y las opciones de los filtros.</summary>
    public class FacturasViewModel
    {
        /// <summary>Facturas que cumplen el filtro.</summary>
        public List<Factura> Facturas { get; set; } = new();
        /// <summary>Estado filtrado o <c>null</c> para todos.</summary>
        public EstadoFactura? Estado { get; set; }
        /// <summary>Cliente filtrado o <c>null</c> para todos.</summary>
        public int? IdCliente { get; set; }
        /// <summary>Clientes para el filtro.</summary>
        public IEnumerable<SelectListItem> Clientes { get; set; } = Enumerable.Empty<SelectListItem>();
    }
}
