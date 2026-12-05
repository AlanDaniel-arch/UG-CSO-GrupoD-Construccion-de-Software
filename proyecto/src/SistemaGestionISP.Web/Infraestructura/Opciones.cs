// Archivo:   Infraestructura/Opciones.cs
// Propósito: Listas desplegables de los formularios (estados con su texto de la base, planes, contratos, clientes).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Globalization;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Web.Infraestructura
{
    /// <summary>
    /// Construye las opciones de las listas desplegables. Para los enums, el valor enviado es el nombre del miembro
    /// (lo entiende el model binding) y el texto visible es el de la base («En mantenimiento», «Depósito»).
    /// </summary>
    public static class Opciones
    {
        /// <summary>Cultura de la aplicación: español de Ecuador con punto decimal (montos en USD).</summary>
        public static CultureInfo Cultura { get; } = CrearCultura();

        /// <summary>Opciones de un enum.</summary>
        /// <typeparam name="T">Tipo enum.</typeparam>
        /// <param name="seleccionado">Valor seleccionado.</param>
        /// <returns>Opciones en el orden del enum.</returns>
        public static IEnumerable<SelectListItem> DeEnum<T>(T seleccionado) where T : struct, Enum =>
            Enum.GetValues<T>().Select(v => new SelectListItem(v.ATexto(), v.ToString(), v.Equals(seleccionado)));

        /// <summary>Planes para elegir en un contrato.</summary>
        /// <param name="planes">Planes disponibles.</param>
        /// <param name="seleccionado">Plan seleccionado.</param>
        /// <returns>Opciones «nombre — $precio».</returns>
        public static IEnumerable<SelectListItem> DePlanes(IEnumerable<PlanInternet> planes, int? seleccionado = null) =>
            planes.Select(p => new SelectListItem(
                $"{p.NombrePlan} — {Moneda(p.PrecioMensual)}{(p.Estado == EstadoPlan.Inactivo ? " (inactivo)" : string.Empty)}",
                p.IdPlan.ToString(CultureInfo.InvariantCulture), p.IdPlan == seleccionado));

        /// <summary>Contratos (para facturar o asignar un equipo).</summary>
        /// <param name="contratos">Contratos.</param>
        /// <param name="seleccionado">Contrato seleccionado.</param>
        /// <returns>Opciones «código — cliente».</returns>
        public static IEnumerable<SelectListItem> DeContratos(IEnumerable<ContratoResumen> contratos, int? seleccionado = null) =>
            contratos.Select(c => new SelectListItem($"{c.CodigoContrato} — {c.NombreCliente}",
                c.IdContrato.ToString(CultureInfo.InvariantCulture), c.IdContrato == seleccionado));

        /// <summary>Clientes (una opción por cliente, aunque tenga varios contratos).</summary>
        /// <param name="clientes">Filas del listado de clientes.</param>
        /// <param name="seleccionado">Cliente seleccionado.</param>
        /// <returns>Opciones «nombre — identificación».</returns>
        public static IEnumerable<SelectListItem> DeClientes(IEnumerable<ClienteResumen> clientes, int? seleccionado = null) =>
            clientes.GroupBy(c => c.IdCliente).Select(g => g.First())
                .OrderBy(c => c.NombresApellidos, StringComparer.Create(Cultura, ignoreCase: true))
                .Select(c => new SelectListItem($"{c.NombresApellidos} — {c.Identificacion}",
                    c.IdCliente.ToString(CultureInfo.InvariantCulture), c.IdCliente == seleccionado));

        /// <summary>Formatea un valor en dólares con la cultura de la aplicación.</summary>
        /// <param name="valor">Valor en USD.</param>
        /// <returns>Texto como «$ 1,234.50».</returns>
        public static string Moneda(decimal valor) => "$ " + valor.ToString("N2", Cultura);

        /// <summary>Formatea una fecha (dd/MM/aaaa).</summary>
        /// <param name="fecha">Fecha.</param>
        /// <returns>Texto de la fecha.</returns>
        public static string Fecha(DateTime fecha) => fecha.ToString("dd/MM/yyyy", Cultura);

        private static CultureInfo CrearCultura()
        {
            CultureInfo base_;
            try
            {
                base_ = CultureInfo.GetCultureInfo("es-EC");
            }
            catch (CultureNotFoundException)
            {
                base_ = CultureInfo.InvariantCulture; // sistemas sin datos de culturas (modo invariante)
            }
            var cultura = (CultureInfo)base_.Clone();
            cultura.NumberFormat.NumberDecimalSeparator = ".";
            cultura.NumberFormat.NumberGroupSeparator = ",";
            cultura.NumberFormat.CurrencyDecimalSeparator = ".";
            cultura.NumberFormat.CurrencyGroupSeparator = ",";
            return cultura;
        }
    }
}
