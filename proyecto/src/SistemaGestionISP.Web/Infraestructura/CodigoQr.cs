// Archivo:   Infraestructura/CodigoQr.cs
// Propósito: Dibuja el código QR del canal de WhatsApp (RF-23) como imagen PNG embebida.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using QRCoder;

namespace SistemaGestionISP.Web.Infraestructura
{
    /// <summary>
    /// Genera el QR en el servidor con QRCoder (licencia MIT), sin depender de una librería JavaScript de un CDN
    /// como hacía el prototipo (<c>qrcode.min.js</c>): si no hay Internet, el QR igual se muestra.
    /// </summary>
    public static class CodigoQr
    {
        /// <summary>Crea la imagen del QR como URI de datos (<c>data:image/png;base64,…</c>) para un &lt;img&gt;.</summary>
        /// <param name="texto">Texto o URL que codifica el QR.</param>
        /// <param name="pixelesPorModulo">Tamaño de cada módulo del QR en píxeles.</param>
        /// <returns>URI de datos de la imagen PNG.</returns>
        public static string ComoDataUri(string texto, int pixelesPorModulo = 6)
        {
            ArgumentException.ThrowIfNullOrEmpty(texto);
            using var generador = new QRCodeGenerator();
            using var datos = generador.CreateQrCode(texto, QRCodeGenerator.ECCLevel.M);
            byte[] png = new PngByteQRCode(datos).GetGraphic(pixelesPorModulo);
            return "data:image/png;base64," + Convert.ToBase64String(png);
        }
    }
}
