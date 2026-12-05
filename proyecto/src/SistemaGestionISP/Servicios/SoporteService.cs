// Archivo:   Servicios/SoporteService.cs
// Propósito: Reglas de negocio de las solicitudes de soporte (Módulo 4, RN-06).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Repositories;

namespace SistemaGestionISP.Servicios
{
    /// <summary>Servicio de soporte técnico (RF-21, RF-22).</summary>
    public class SoporteService
    {
        private const int MaxDescripcion = 1000;
        private readonly ISoporteRepositorio solicitudes;
        private readonly Func<DateTime> hoy;

        /// <summary>Recibe sus dependencias por constructor (inyección de dependencias).</summary>
        /// <param name="solicitudes">Repositorio de solicitudes.</param>
        /// <param name="hoy">Reloj; por defecto <see cref="DateTime.Today"/>.</param>
        public SoporteService(ISoporteRepositorio solicitudes, Func<DateTime>? hoy = null)
        {
            this.solicitudes = solicitudes ?? throw new ArgumentNullException(nameof(solicitudes));
            this.hoy = hoy ?? (() => DateTime.Today);
        }

        /// <summary>Lista las solicitudes de soporte.</summary>
        /// <returns>Solicitudes con el nombre del cliente.</returns>
        public List<SolicitudSoporte> Listar() => solicitudes.Listar();

        /// <summary>RF-21: registra una solicitud Abierta para el cliente.</summary>
        /// <param name="idCliente">Cliente que reporta.</param>
        /// <param name="descripcion">Descripción del problema.</param>
        /// <param name="idTecnico">Técnico asignado, si ya se conoce.</param>
        /// <returns>Código de la solicitud (SOP-NNN).</returns>
        /// <exception cref="ValidacionException">Cliente o descripción no válidos.</exception>
        public string Registrar(int idCliente, string descripcion, int? idTecnico = null)
        {
            if (idCliente <= 0) throw new ValidacionException("Cliente", "Seleccione un cliente.");
            string texto = (descripcion ?? string.Empty).Trim();
            if (texto.Length == 0) throw new ValidacionException("Descripción", "Describa el problema.");
            if (texto.Length > MaxDescripcion) throw new ValidacionException("Descripción", $"No puede superar los {MaxDescripcion} caracteres.");

            return solicitudes.Registrar(new SolicitudSoporte
            {
                IdCliente = idCliente,
                Descripcion = texto,
                FechaRegistro = hoy(),
                Estado = EstadoTicket.Abierto,
                IdTecnicoAsignado = idTecnico
            });
        }

        /// <summary>
        /// RF-22 y RN-06: avanza la solicitud al estado siguiente (Abierto → En proceso → Resuelto).
        /// Una solicitud resuelta no avanza ni retrocede.
        /// </summary>
        /// <param name="idSoporte">Solicitud.</param>
        /// <returns>El nuevo estado.</returns>
        /// <exception cref="RegistroNoEncontradoException">La solicitud no existe.</exception>
        /// <exception cref="ReglaNegocioException">La solicitud ya está resuelta (RN-06).</exception>
        public EstadoTicket Avanzar(int idSoporte)
        {
            var solicitud = solicitudes.Obtener(idSoporte)
                            ?? throw new RegistroNoEncontradoException("la solicitud de soporte", idSoporte);
            var siguiente = solicitud.Estado.Siguiente()
                            ?? throw new ReglaNegocioException("RN-06", $"la solicitud {solicitud.CodigoSolicitud} ya está resuelta y no cambia de estado.");
            solicitudes.ActualizarEstado(idSoporte, siguiente);
            return siguiente;
        }
    }
}
