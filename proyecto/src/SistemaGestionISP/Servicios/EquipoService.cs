// Archivo:   Servicios/EquipoService.cs
// Propósito: Reglas de negocio del inventario de equipos (Módulo 2, RN-03).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Repositories;

namespace SistemaGestionISP.Servicios
{
    /// <summary>Servicio de equipos CPE/ONT (RF-11, RF-12).</summary>
    public class EquipoService
    {
        private readonly IEquipoRepositorio equipos;

        /// <summary>Recibe el repositorio por constructor (inyección de dependencias).</summary>
        /// <param name="equipos">Repositorio de equipos.</param>
        public EquipoService(IEquipoRepositorio equipos)
        {
            this.equipos = equipos ?? throw new ArgumentNullException(nameof(equipos));
        }

        /// <summary>RF-12: lista el inventario.</summary>
        /// <returns>Equipos con su contrato.</returns>
        public List<Equipo> Listar() => equipos.Listar();

        /// <summary>Obtiene un equipo para mostrarlo o cambiar su estado.</summary>
        /// <param name="idEquipo">Identificador del equipo.</param>
        /// <returns>El equipo.</returns>
        /// <exception cref="RegistroNoEncontradoException">El equipo no existe.</exception>
        public Equipo Obtener(int idEquipo) =>
            equipos.Listar().FirstOrDefault(e => e.IdEquipo == idEquipo)
            ?? throw new RegistroNoEncontradoException("el equipo", idEquipo);

        /// <summary>RF-11: valida y registra un equipo.</summary>
        /// <param name="equipo">Datos del equipo.</param>
        /// <returns>Código asignado (EQ-NNN).</returns>
        /// <exception cref="ValidacionException">Faltan datos o superan la longitud de la columna.</exception>
        /// <exception cref="ReglaNegocioException">Equipo Asignado sin contrato (RN-03).</exception>
        public string Registrar(Equipo equipo)
        {
            ArgumentNullException.ThrowIfNull(equipo);
            Texto("Tipo de equipo", equipo.TipoEquipo, 60);
            Texto("Marca y modelo", equipo.MarcaModelo, 100);
            Texto("Número de serie", equipo.NumeroSerie, 80);
            VerificarRn03(equipo.Estado, equipo.IdContrato);
            equipo.NumeroSerie = equipo.NumeroSerie.Trim();
            return equipos.Registrar(equipo);
        }

        /// <summary>RF-12: cambia el estado y el contrato de un equipo.</summary>
        /// <param name="idEquipo">Equipo.</param>
        /// <param name="estado">Nuevo estado.</param>
        /// <param name="idContrato">Contrato asignado o <c>null</c>.</param>
        /// <exception cref="ReglaNegocioException">Equipo Asignado sin contrato (RN-03).</exception>
        /// <exception cref="RegistroNoEncontradoException">El equipo no existe.</exception>
        public void CambiarEstado(int idEquipo, EstadoEquipo estado, int? idContrato)
        {
            VerificarRn03(estado, idContrato);
            if (!equipos.ActualizarEstado(idEquipo, estado, idContrato))
            {
                throw new RegistroNoEncontradoException("el equipo", idEquipo);
            }
        }

        /// <summary>RN-03: un equipo sin contrato no puede estar Asignado (queda Disponible o en mantenimiento).</summary>
        private static void VerificarRn03(EstadoEquipo estado, int? idContrato)
        {
            if (idContrato is null && estado == EstadoEquipo.Asignado)
            {
                throw new ReglaNegocioException("RN-03", "un equipo sin contrato no puede estar Asignado; debe quedar Disponible.");
            }
        }

        private static void Texto(string campo, string? valor, int max)
        {
            if (string.IsNullOrWhiteSpace(valor)) throw new ValidacionException(campo, "Es un campo obligatorio.");
            if (valor.Length > max) throw new ValidacionException(campo, $"No puede superar los {max} caracteres.");
        }
    }
}
