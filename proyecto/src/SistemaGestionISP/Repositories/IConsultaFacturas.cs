// Archivo:   Repositories/IConsultaFacturas.cs
// Propósito: Consultas de facturación de solo lectura (segregación de interfaces, V2 §7.2 «I»).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>
    /// Lectura de facturas y pagos (RF-14, RF-17). La usa, por ejemplo, el Gerente, que solo consulta:
    /// así ningún cliente de la interfaz depende de métodos de escritura que no usa (V2 Tabla 19).
    /// </summary>
    public interface IConsultaFacturas
    {
        /// <summary>RF-14: lista las facturas, opcionalmente filtradas por estado y por cliente.</summary>
        /// <param name="estado">Estado buscado o <c>null</c> para todos.</param>
        /// <param name="idCliente">Cliente buscado o <c>null</c> para todos.</param>
        /// <returns>Facturas ordenadas por emisión.</returns>
        List<Factura> ListarFacturas(EstadoFactura? estado = null, int? idCliente = null);

        /// <summary>Busca una factura por su identificador.</summary>
        /// <param name="idFactura">Identificador de la factura.</param>
        /// <returns>La factura o <c>null</c> si no existe.</returns>
        Factura? ObtenerFactura(int idFactura);

        /// <summary>RF-17: historial de pagos, del más reciente al más antiguo.</summary>
        /// <returns>Pagos registrados.</returns>
        List<Pago> HistorialPagos();
    }
}
