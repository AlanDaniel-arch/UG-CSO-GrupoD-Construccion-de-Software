// Archivo:   Repositories/ContactoRepositorioMySql.cs
// Propósito: Implementación MySQL de la lectura del canal de contacto (RF-23).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Data;
using SistemaGestionISP.Models;

namespace SistemaGestionISP.Repositories
{
    /// <summary>Implementación MySQL de <see cref="IContactoRepositorio"/> (tabla configuracion_contacto).</summary>
    public class ContactoRepositorioMySql : IContactoRepositorio
    {
        private readonly IConexionBD db;

        /// <summary>Recibe el proveedor de conexiones por constructor (inyección de dependencias).</summary>
        /// <param name="db">Proveedor de conexiones a la base de datos.</param>
        public ContactoRepositorioMySql(IConexionBD db)
        {
            this.db = db;
        }

        /// <inheritdoc />
        public ConfiguracionContacto? Obtener()
        {
            using var conn = db.AbrirConexion(); // reintentos + tiempo límite (tolerancia a fallos)
            using var cmd = AyudanteSql.Crear(conn, null,
                @"SELECT telefono_visible, whatsapp_numero, correo_soporte, horario_atencion, mensaje_whatsapp
                  FROM configuracion_contacto ORDER BY id_config LIMIT 1");
            using var lector = cmd.ExecuteReader();
            if (!lector.Read()) return null;
            return new ConfiguracionContacto
            {
                TelefonoVisible = lector.LeerTexto("telefono_visible"),
                WhatsappNumero = lector.LeerTexto("whatsapp_numero"),
                CorreoSoporte = lector.LeerTexto("correo_soporte"),
                HorarioAtencion = lector.LeerTexto("horario_atencion"),
                MensajeWhatsapp = lector.LeerTexto("mensaje_whatsapp")
            };
        }
    }
}
