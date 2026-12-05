// Archivo:   Data/FormatoCodigo.cs
// Propósito: Describe cómo se forma el código visible de cada tabla (CTR-AAAA-NNN, SRV-NNN, FAC-AAAA-NNN…).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

namespace SistemaGestionISP.Data
{
    /// <summary>
    /// Objeto de parámetros (*Introduce Parameter Object*, Fowler) para <see cref="AyudanteSql.AsignarCodigo"/>:
    /// reemplaza una lista de cinco cadenas que se repetía en cada repositorio. Los nombres de tabla y
    /// columna son constantes del código, nunca datos del usuario (no hay riesgo de inyección SQL).
    /// </summary>
    /// <param name="Tabla">Tabla del registro.</param>
    /// <param name="ColumnaId">Columna AUTO_INCREMENT.</param>
    /// <param name="ColumnaCodigo">Columna del código visible.</param>
    /// <param name="Prefijo">Prefijo del código (CTR, FAC…).</param>
    /// <param name="ColumnaFecha">Si se indica, el año de esa fecha forma parte del código.</param>
    public sealed record FormatoCodigo(string Tabla, string ColumnaId, string ColumnaCodigo, string Prefijo, string? ColumnaFecha = null)
    {
        /// <summary>Contratos: CTR-AAAA-NNN.</summary>
        public static readonly FormatoCodigo Contrato = new("contratos", "id_contrato", "codigo_contrato", "CTR", "fecha_inicio");
        /// <summary>Servicios: SRV-NNN.</summary>
        public static readonly FormatoCodigo Servicio = new("servicios", "id_servicio", "codigo_servicio", "SRV");
        /// <summary>Facturas: FAC-AAAA-NNN.</summary>
        public static readonly FormatoCodigo Factura = new("facturas", "id_factura", "codigo_factura", "FAC", "fecha_emision");
        /// <summary>Pagos: PAG-AAAA-NNN.</summary>
        public static readonly FormatoCodigo Pago = new("pagos", "id_pago", "codigo_pago", "PAG", "fecha_pago");
        /// <summary>Equipos: EQ-NNN.</summary>
        public static readonly FormatoCodigo Equipo = new("equipos", "id_equipo", "codigo_equipo", "EQ");
        /// <summary>Solicitudes de soporte: SOP-NNN.</summary>
        public static readonly FormatoCodigo Solicitud = new("soporte_tecnico", "id_soporte", "codigo_solicitud", "SOP");
    }
}
