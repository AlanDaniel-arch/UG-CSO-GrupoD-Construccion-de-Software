// Archivo:   Dobles/ModulosEnMemoria.cs
// Propósito: Dobles en memoria de facturación (M3), equipos (M2), soporte y catálogo (M4) para probar los servicios.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Repositories;

namespace SistemaGestionISP.Tests.Dobles
{
    /// <summary>Facturación en memoria: implementa las dos interfaces segregadas, como el repositorio MySQL.</summary>
    public class FacturasEnMemoria : IConsultaFacturas, IRegistroFacturas
    {
        /// <summary>Facturas guardadas.</summary>
        public List<Factura> Facturas { get; } = new();
        /// <summary>Pagos guardados.</summary>
        public List<Pago> Pagos { get; } = new();
        /// <summary>Contratos que «existen».</summary>
        public HashSet<int> Contratos { get; } = new() { 1, 2, 3 };
        /// <summary>Última fecha recibida por <see cref="MarcarVencidas"/>.</summary>
        public DateTime? UltimoMarcado { get; private set; }

        /// <inheritdoc />
        public List<Factura> ListarFacturas(EstadoFactura? estado = null, int? idCliente = null) =>
            Facturas.Where(f => (estado is null || f.Estado == estado) && (idCliente is null || f.IdCliente == idCliente)).ToList();

        /// <inheritdoc />
        public Factura? ObtenerFactura(int idFactura) => Facturas.FirstOrDefault(f => f.IdFactura == idFactura);

        /// <inheritdoc />
        public List<Pago> HistorialPagos() => Pagos.ToList();

        /// <inheritdoc />
        public string EmitirFactura(Factura factura)
        {
            if (!Contratos.Contains(factura.IdContrato)) throw new RegistroNoEncontradoException("el contrato", factura.IdContrato);
            factura.IdFactura = Facturas.Count + 1;
            factura.CodigoFactura = $"FAC-2026-{factura.IdFactura:000}";
            Facturas.Add(factura);
            return factura.CodigoFactura;
        }

        /// <inheritdoc />
        public string RegistrarPago(int idFactura, DateTime fechaPago, MetodoPago metodo)
        {
            var f = ObtenerFactura(idFactura) ?? throw new RegistroNoEncontradoException("la factura", idFactura);
            f.Estado = EstadoFactura.Pagada;
            var pago = new Pago { IdPago = Pagos.Count + 1, IdFactura = idFactura, FechaPago = fechaPago, Metodo = metodo, ValorPagado = f.ValorTotal };
            pago.CodigoPago = $"PAG-2026-{pago.IdPago:000}";
            Pagos.Add(pago);
            return pago.CodigoPago;
        }

        /// <inheritdoc />
        public int MarcarVencidas(DateTime hoy)
        {
            UltimoMarcado = hoy;
            var vencidas = Facturas.Where(f => f.Estado == EstadoFactura.Pendiente && f.FechaVencimiento < hoy).ToList();
            vencidas.ForEach(f => f.Estado = EstadoFactura.Vencida);
            return vencidas.Count;
        }
    }

    /// <summary>Inventario de equipos en memoria.</summary>
    public class EquiposEnMemoria : IEquipoRepositorio
    {
        /// <summary>Equipos guardados.</summary>
        public List<Equipo> Equipos { get; } = new();

        /// <inheritdoc />
        public List<Equipo> Listar() => Equipos.ToList();

        /// <inheritdoc />
        public string Registrar(Equipo equipo)
        {
            if (Equipos.Any(e => e.NumeroSerie == equipo.NumeroSerie))
                throw new RegistroDuplicadoException("número de serie", equipo.NumeroSerie, null);
            equipo.IdEquipo = Equipos.Count + 1;
            equipo.CodigoEquipo = $"EQ-{equipo.IdEquipo:000}";
            Equipos.Add(equipo);
            return equipo.CodigoEquipo;
        }

        /// <inheritdoc />
        public bool ActualizarEstado(int idEquipo, EstadoEquipo estado, int? idContrato)
        {
            var e = Equipos.FirstOrDefault(x => x.IdEquipo == idEquipo);
            if (e is null) return false;
            e.Estado = estado;
            e.IdContrato = idContrato;
            return true;
        }
    }

    /// <summary>Solicitudes de soporte en memoria.</summary>
    public class SoporteEnMemoria : ISoporteRepositorio
    {
        /// <summary>Solicitudes guardadas.</summary>
        public List<SolicitudSoporte> Solicitudes { get; } = new();

        /// <inheritdoc />
        public List<SolicitudSoporte> Listar() => Solicitudes.ToList();

        /// <inheritdoc />
        public SolicitudSoporte? Obtener(int idSoporte) => Solicitudes.FirstOrDefault(s => s.IdSoporte == idSoporte);

        /// <inheritdoc />
        public string Registrar(SolicitudSoporte solicitud)
        {
            solicitud.IdSoporte = Solicitudes.Count + 1;
            solicitud.CodigoSolicitud = $"SOP-{solicitud.IdSoporte:000}";
            Solicitudes.Add(solicitud);
            return solicitud.CodigoSolicitud;
        }

        /// <inheritdoc />
        public void ActualizarEstado(int idSoporte, EstadoTicket estado) => Obtener(idSoporte)!.Estado = estado;
    }

    /// <summary>Planes y servicios en memoria (para <c>CatalogoService</c>).</summary>
    public class CatalogoEnMemoria : IPlanRepositorio, IServicioRepositorio
    {
        /// <summary>Servicios guardados.</summary>
        public List<ServicioResumen> Servicios { get; } = new() { new ServicioResumen { IdServicio = 1, EstadoServicio = EstadoServicio.Activo } };

        /// <summary>Planes guardados.</summary>
        public List<PlanInternet> Planes { get; } = new()
        {
            new PlanInternet { IdPlan = 1, CodigoPlan = "PLN-01", NombrePlan = "Fibra Hogar 100", Velocidad = "100 Mbps", PrecioMensual = 25m },
            new PlanInternet { IdPlan = 2, CodigoPlan = "PLN-02", NombrePlan = "Fibra Plus 250", Velocidad = "250 Mbps", PrecioMensual = 35m, Estado = EstadoPlan.Inactivo }
        };

        /// <inheritdoc />
        public List<PlanInternet> Listar() => Planes.ToList();

        /// <inheritdoc />
        public PlanInternet? Obtener(int idPlan)
        {
            // Copia, como una base de datos real: modificar el objeto devuelto no cambia lo guardado.
            var p = Planes.FirstOrDefault(x => x.IdPlan == idPlan);
            return p is null ? null : new PlanInternet
            {
                IdPlan = p.IdPlan, CodigoPlan = p.CodigoPlan, NombrePlan = p.NombrePlan, Velocidad = p.Velocidad,
                PrecioMensual = p.PrecioMensual, Descripcion = p.Descripcion, Estado = p.Estado
            };
        }

        /// <inheritdoc />
        public int Registrar(PlanInternet plan)
        {
            if (Planes.Any(p => p.CodigoPlan == plan.CodigoPlan))
                throw new RegistroDuplicadoException("código de plan", plan.CodigoPlan, null);
            plan.IdPlan = Planes.Max(p => p.IdPlan) + 1;
            Planes.Add(plan);
            return plan.IdPlan;
        }

        /// <inheritdoc />
        public bool Actualizar(PlanInternet plan)
        {
            int i = Planes.FindIndex(p => p.IdPlan == plan.IdPlan);
            if (i < 0) return false;
            plan.CodigoPlan = Planes[i].CodigoPlan; // el código no se modifica
            Planes[i] = plan;
            return true;
        }

        /// <inheritdoc />
        List<ServicioResumen> IServicioRepositorio.Listar() => Servicios.ToList();

        /// <inheritdoc />
        public bool CambiarEstado(int idServicio, EstadoServicio nuevoEstado)
        {
            var s = Servicios.FirstOrDefault(x => x.IdServicio == idServicio);
            if (s is null) return false;
            s.EstadoServicio = nuevoEstado;
            return true;
        }
    }
}
