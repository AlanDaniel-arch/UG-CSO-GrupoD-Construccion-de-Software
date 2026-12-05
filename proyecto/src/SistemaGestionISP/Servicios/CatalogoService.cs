// Archivo:   Servicios/CatalogoService.cs
// Propósito: Catálogo de planes (alta, edición y estado) y estado del servicio de cada contrato.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using System.Text.RegularExpressions;
using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Repositories;

namespace SistemaGestionISP.Servicios
{
    /// <summary>
    /// Planes de Internet y estado del servicio de cada contrato (RF-09, RF-10, RF-19, RF-20). Así la capa de
    /// presentación solo habla con servicios y nunca con repositorios (V2 §6.2: el controlador no
    /// contiene reglas de negocio ni SQL).
    /// </summary>
    public class CatalogoService
    {
        private const decimal PrecioMaximo = 99_999_999.99m; // planes.precio_mensual DECIMAL(10,2)
        private static readonly Regex FormatoCodigoPlan = new(@"^PLN-\d{2,6}$", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

        private readonly IPlanRepositorio planes;
        private readonly IServicioRepositorio servicios;

        /// <summary>Recibe los repositorios por constructor (inyección de dependencias).</summary>
        /// <param name="planes">Repositorio de planes.</param>
        /// <param name="servicios">Repositorio del estado del servicio.</param>
        public CatalogoService(IPlanRepositorio planes, IServicioRepositorio servicios)
        {
            this.planes = planes ?? throw new ArgumentNullException(nameof(planes));
            this.servicios = servicios ?? throw new ArgumentNullException(nameof(servicios));
        }

        /// <summary>Catálogo de planes (activos e inactivos).</summary>
        /// <returns>Planes ordenados por identificador.</returns>
        public List<PlanInternet> ListarPlanes() => planes.Listar();

        /// <summary>Planes Activos: los únicos que se ofrecen en un contrato nuevo.</summary>
        /// <returns>Planes con estado Activo.</returns>
        public List<PlanInternet> ListarPlanesActivos() => planes.Listar().Where(p => p.Estado == EstadoPlan.Activo).ToList();

        /// <summary>Obtiene un plan para mostrarlo o editarlo.</summary>
        /// <param name="idPlan">Identificador del plan.</param>
        /// <returns>El plan.</returns>
        /// <exception cref="RegistroNoEncontradoException">El plan no existe.</exception>
        public PlanInternet ObtenerPlan(int idPlan) =>
            planes.Obtener(idPlan) ?? throw new RegistroNoEncontradoException("el plan", idPlan);

        /// <summary>
        /// Propone el código del siguiente plan (PLN-NN), como hace el prototipo. El usuario puede cambiarlo;
        /// la unicidad la garantiza la base de datos.
        /// </summary>
        /// <returns>Código sugerido.</returns>
        public string SugerirCodigoPlan()
        {
            int mayor = planes.Listar()
                .Select(p => p.CodigoPlan.StartsWith("PLN-", StringComparison.Ordinal) && int.TryParse(p.CodigoPlan[4..], out int n) ? n : 0)
                .DefaultIfEmpty(0)
                .Max();
            return $"PLN-{mayor + 1:00}";
        }

        /// <summary>RF-09: valida y registra un plan nuevo (nace Activo).</summary>
        /// <param name="plan">Datos del plan, con su código.</param>
        /// <returns>Identificador asignado.</returns>
        /// <exception cref="ValidacionException">Algún dato no es válido.</exception>
        /// <exception cref="RegistroDuplicadoException">El código ya existe.</exception>
        public int RegistrarPlan(PlanInternet plan)
        {
            ArgumentNullException.ThrowIfNull(plan);
            plan.CodigoPlan = (plan.CodigoPlan ?? string.Empty).Trim().ToUpperInvariant();
            if (!FormatoCodigoPlan.IsMatch(plan.CodigoPlan))
            {
                throw new ValidacionException("Código", "Use el formato PLN-NN (por ejemplo PLN-04).");
            }
            ValidarDatos(plan);
            plan.Estado = EstadoPlan.Activo;
            return planes.Registrar(plan);
        }

        /// <summary>RF-10: valida y guarda los cambios de un plan (nombre, velocidad, precio, descripción y estado).</summary>
        /// <param name="plan">Plan con su identificador y los datos nuevos; el código no se modifica.</param>
        /// <exception cref="ValidacionException">Algún dato no es válido.</exception>
        /// <exception cref="RegistroNoEncontradoException">El plan no existe.</exception>
        public void ActualizarPlan(PlanInternet plan)
        {
            ArgumentNullException.ThrowIfNull(plan);
            ValidarDatos(plan);
            if (!Enum.IsDefined(plan.Estado))
            {
                throw new ValidacionException("Estado", "Elija Activo o Inactivo.");
            }
            if (!planes.Actualizar(plan))
            {
                throw new RegistroNoEncontradoException("el plan", plan.IdPlan);
            }
        }

        /// <summary>RF-10: alterna el estado del plan entre Activo e Inactivo, como el botón del prototipo.</summary>
        /// <param name="idPlan">Plan a cambiar.</param>
        /// <returns>El nuevo estado.</returns>
        /// <exception cref="RegistroNoEncontradoException">El plan no existe.</exception>
        public EstadoPlan AlternarEstadoPlan(int idPlan)
        {
            var plan = ObtenerPlan(idPlan);
            plan.Estado = plan.Estado == EstadoPlan.Activo ? EstadoPlan.Inactivo : EstadoPlan.Activo;
            if (!planes.Actualizar(plan))
            {
                throw new RegistroNoEncontradoException("el plan", idPlan);
            }
            return plan.Estado;
        }

        /// <summary>RF-19: estado del servicio de cada contrato.</summary>
        /// <returns>Servicios con su cliente y contrato.</returns>
        public List<ServicioResumen> ListarServicios() => servicios.Listar();

        /// <summary>RF-20 y RN-07: cambia el estado del servicio; el contrato se sincroniza en la misma transacción.</summary>
        /// <param name="idServicio">Servicio a cambiar.</param>
        /// <param name="estado">Nuevo estado.</param>
        /// <exception cref="RegistroNoEncontradoException">El servicio no existe.</exception>
        public void CambiarEstadoServicio(int idServicio, EstadoServicio estado)
        {
            if (!servicios.CambiarEstado(idServicio, estado))
            {
                throw new RegistroNoEncontradoException("el servicio", idServicio);
            }
        }

        /// <summary>Validación defensiva común al alta y a la edición (RNF-02: campos obligatorios).</summary>
        private static void ValidarDatos(PlanInternet plan)
        {
            plan.NombrePlan = Obligatorio("Nombre", plan.NombrePlan, 100);
            plan.Velocidad = Obligatorio("Velocidad", plan.Velocidad, 40);
            plan.Descripcion = (plan.Descripcion ?? string.Empty).Trim();
            if (plan.Descripcion.Length > 1000)
            {
                throw new ValidacionException("Descripción", "No puede superar los 1000 caracteres.");
            }
            if (plan.PrecioMensual <= 0 || plan.PrecioMensual > PrecioMaximo)
            {
                throw new ValidacionException("Precio mensual", "Debe ser mayor que 0 y menor que 100 000 000.");
            }
            if (decimal.Round(plan.PrecioMensual, 2) != plan.PrecioMensual)
            {
                throw new ValidacionException("Precio mensual", "Admite como máximo dos decimales.");
            }
        }

        private static string Obligatorio(string campo, string? valor, int maximo)
        {
            string limpio = (valor ?? string.Empty).Trim();
            if (limpio.Length == 0) throw new ValidacionException(campo, "Es un campo obligatorio.");
            if (limpio.Length > maximo) throw new ValidacionException(campo, $"No puede superar los {maximo} caracteres.");
            return limpio;
        }
    }
}
