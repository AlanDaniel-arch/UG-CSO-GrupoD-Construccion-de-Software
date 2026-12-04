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

    /// <summary>Repositorio de clientes en memoria que reproduce la regla RN-01 (identificación única).</summary>
    public class ClienteRepositorioEnMemoria : IClienteRepositorio
    {
        private readonly List<(Cliente Cliente, int IdPlan, string Contrato)> registros = new();

        /// <summary>Planes que «existen» en la base simulada.</summary>
        public HashSet<int> PlanesExistentes { get; } = new() { 1, 2, 3 };

        /// <summary>Número de llamadas a <see cref="RegistrarConContrato"/>.</summary>
        public int LlamadasRegistrar { get; private set; }

        /// <inheritdoc />
        public string RegistrarConContrato(Cliente cliente, int idPlan)
        {
            LlamadasRegistrar++;
            if (registros.Any(r => r.Cliente.Identificacion == cliente.Identificacion))
                throw new ClienteDuplicadoException(cliente.Identificacion);
            if (!PlanesExistentes.Contains(idPlan))
                throw new RegistroNoEncontradoException("el plan", idPlan);

            string contrato = $"CTR-2026-{registros.Count + 1:000}";
            registros.Add((cliente, idPlan, contrato));
            return contrato;
        }

        /// <inheritdoc />
        public List<ClienteResumen> Listar() => registros
            .Select(r => new ClienteResumen
            {
                Identificacion = r.Cliente.Identificacion,
                NombresApellidos = r.Cliente.NombresApellidos,
                CodigoContrato = r.Contrato
            })
            .ToList();
    }
}
