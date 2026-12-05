// Archivo:   Dobles/RepositoriosEnMemoria.cs
// Propósito: Dobles de prueba (fakes) en memoria de las interfaces de repositorio, para probar los
//            servicios sin MySQL (principio de sustitución de Liskov, V2 §7.2).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Repositories;

namespace SistemaGestionISP.Tests.Dobles
{
    /// <summary>Repositorio de usuarios en memoria; cuenta cuántas veces se guardó cada cuenta.</summary>
    public class UsuarioRepositorioEnMemoria : IUsuarioRepositorio
    {
        private readonly Dictionary<string, Usuario> cuentas = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Número de llamadas a <see cref="Actualizar"/>.</summary>
        public int Actualizaciones { get; private set; }

        /// <summary>Agrega una cuenta de prueba.</summary>
        public UsuarioRepositorioEnMemoria Con(Usuario usuario)
        {
            cuentas[usuario.NombreUsuario] = usuario;
            return this;
        }

        /// <inheritdoc />
        public Usuario? BuscarPorNombre(string usuario) => cuentas.TryGetValue(usuario, out var u) ? u : null;

        /// <inheritdoc />
        public void Actualizar(Usuario usuario)
        {
            Actualizaciones++;
            cuentas[usuario.NombreUsuario] = usuario;
        }
    }

    /// <summary>
    /// Repositorio de clientes en memoria que reproduce RN-01 (identificación única), la relación 1:1 contrato–servicio
    /// (RN-02) y la sincronización del servicio al editar el contrato.
    /// </summary>
    public class ClienteRepositorioEnMemoria : IClienteRepositorio
    {
        /// <summary>Clientes guardados.</summary>
        public List<Cliente> Clientes { get; } = new();

        /// <summary>Contratos guardados (con el estado de su servicio).</summary>
        public List<ContratoResumen> Contratos { get; } = new();

        /// <summary>Planes que «existen» en la base simulada.</summary>
        public HashSet<int> PlanesExistentes { get; } = new() { 1, 2, 3 };

        /// <summary>Número de llamadas a <see cref="RegistrarConContrato"/>.</summary>
        public int LlamadasRegistrar { get; private set; }

        /// <summary>Último texto recibido por <see cref="Buscar"/>.</summary>
        public string? UltimaBusqueda { get; private set; }

        /// <inheritdoc />
        public string RegistrarConContrato(Cliente cliente, int idPlan)
        {
            LlamadasRegistrar++;
            if (Clientes.Any(c => c.Identificacion == cliente.Identificacion))
                throw new ClienteDuplicadoException(cliente.Identificacion);
            if (!PlanesExistentes.Contains(idPlan))
                throw new RegistroNoEncontradoException("el plan", idPlan);

            cliente.IdCliente = Clientes.Count + 1;
            Clientes.Add(cliente);
            var contrato = new ContratoResumen
            {
                IdContrato = Contratos.Count + 1,
                CodigoContrato = $"CTR-2026-{Contratos.Count + 1:000}",
                IdCliente = cliente.IdCliente,
                NombreCliente = cliente.NombresApellidos,
                IdPlan = idPlan,
                EstadoContrato = EstadoContrato.Activo,
                EstadoServicio = EstadoServicio.Activo
            };
            Contratos.Add(contrato);
            return contrato.CodigoContrato;
        }

        /// <inheritdoc />
        public List<ClienteResumen> Listar() => Clientes.Select(Resumir).ToList();

        /// <inheritdoc />
        public List<ClienteResumen> Buscar(string texto)
        {
            UltimaBusqueda = texto;
            return Clientes
                .Where(c => c.Identificacion.Contains(texto, StringComparison.OrdinalIgnoreCase)
                         || c.NombresApellidos.Contains(texto, StringComparison.OrdinalIgnoreCase))
                .Select(Resumir).ToList();
        }

        /// <inheritdoc />
        public Cliente? Obtener(int idCliente)
        {
            // Copia, como una base de datos real: modificar el objeto devuelto no cambia lo guardado.
            var c = Clientes.FirstOrDefault(x => x.IdCliente == idCliente);
            return c is null ? null : new Cliente
            {
                IdCliente = c.IdCliente, Identificacion = c.Identificacion, NombresApellidos = c.NombresApellidos,
                Direccion = c.Direccion, Telefono = c.Telefono, Correo = c.Correo, FechaRegistro = c.FechaRegistro
            };
        }

        /// <inheritdoc />
        public bool Actualizar(Cliente cliente)
        {
            int i = Clientes.FindIndex(c => c.IdCliente == cliente.IdCliente);
            if (i < 0) return false;
            if (Clientes.Any(c => c.IdCliente != cliente.IdCliente && c.Identificacion == cliente.Identificacion))
                throw new ClienteDuplicadoException(cliente.Identificacion);
            Clientes[i] = cliente;
            return true;
        }

        /// <inheritdoc />
        public List<ContratoResumen> ListarContratos(int? idCliente = null) =>
            Contratos.Where(c => idCliente is null || c.IdCliente == idCliente).ToList();

        /// <inheritdoc />
        public ContratoResumen? ObtenerContrato(int idContrato) => Contratos.FirstOrDefault(c => c.IdContrato == idContrato);

        /// <inheritdoc />
        public bool ActualizarContrato(int idContrato, int idPlan, EstadoContrato estado)
        {
            var contrato = ObtenerContrato(idContrato);
            if (contrato is null) return false;
            if (!PlanesExistentes.Contains(idPlan)) throw new RegistroNoEncontradoException("el plan", idPlan);
            contrato.IdPlan = idPlan;
            contrato.EstadoContrato = estado;
            contrato.EstadoServicio = estado.AEstadoServicio();
            return true;
        }

        private ClienteResumen Resumir(Cliente c)
        {
            var contrato = Contratos.FirstOrDefault(x => x.IdCliente == c.IdCliente);
            return new ClienteResumen
            {
                IdCliente = c.IdCliente,
                Identificacion = c.Identificacion,
                NombresApellidos = c.NombresApellidos,
                IdContrato = contrato?.IdContrato,
                CodigoContrato = contrato?.CodigoContrato ?? "Sin contrato"
            };
        }
    }

    /// <summary>Configuración de contacto en memoria (RF-23).</summary>
    public class ContactoEnMemoria : IContactoRepositorio
    {
        /// <summary>Configuración devuelta; <c>null</c> simula la tabla vacía.</summary>
        public ConfiguracionContacto? Configuracion { get; set; } = new()
        {
            TelefonoVisible = "099 000 0000",
            WhatsappNumero = "593990000000",
            CorreoSoporte = "soporte@ispmanager.ec",
            HorarioAtencion = "Lunes a viernes",
            MensajeWhatsapp = "Hola, necesito ayuda con mi servicio"
        };

        /// <inheritdoc />
        public ConfiguracionContacto? Obtener() => Configuracion;
    }

    /// <summary>Indicadores en memoria (RF-24); cuenta las consultas.</summary>
    public class PanelEnMemoria : IPanelRepositorio
    {
        /// <summary>Indicadores devueltos.</summary>
        public IndicadoresNegocio Indicadores { get; set; } = new() { ClientesRegistrados = 3, ClientesActivos = 2 };

        /// <summary>Número de consultas realizadas.</summary>
        public int Consultas { get; private set; }

        /// <inheritdoc />
        public IndicadoresNegocio ObtenerIndicadores()
        {
            Consultas++;
            return Indicadores;
        }
    }
}
