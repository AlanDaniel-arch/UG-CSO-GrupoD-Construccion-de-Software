// Archivo:   Servicios/AuthService.cs
// Propósito: Inicio de sesión con bloqueo tras tres intentos fallidos; crea y lanza las excepciones propias (V2 §9.3).
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Repositories;

namespace SistemaGestionISP.Servicios
{
    /// <summary>
    /// Servicio de autenticación (RF-01, RNF-03, RNF-05). Sigue el diseño del V2 §9.3: depende de
    /// abstracciones (<see cref="IUsuarioRepositorio"/>, <see cref="IVerificadorClave"/>), crea y lanza
    /// las excepciones del dominio y deja a la capa de presentación la decisión de qué mostrar.
    /// </summary>
    public class AuthService
    {
        /// <summary>Intentos fallidos consecutivos que bloquean la cuenta (RNF-05).</summary>
        public const int MaxIntentos = 3;

        private readonly IUsuarioRepositorio usuarios;
        private readonly IVerificadorClave hasher;

        /// <summary>Recibe sus dependencias por constructor (inyección de dependencias).</summary>
        /// <param name="usuarios">Repositorio de cuentas.</param>
        /// <param name="hasher">Verificador de contraseñas.</param>
        public AuthService(IUsuarioRepositorio usuarios, IVerificadorClave hasher)
        {
            this.usuarios = usuarios ?? throw new ArgumentNullException(nameof(usuarios));
            this.hasher = hasher ?? throw new ArgumentNullException(nameof(hasher));
        }

        /// <summary>
        /// Autentica al usuario. Cada contraseña incorrecta suma un intento; al tercero la cuenta se
        /// bloquea. Un ingreso correcto reinicia el contador.
        /// </summary>
        /// <param name="usuario">Nombre de usuario.</param>
        /// <param name="clave">Contraseña en texto plano (no se guarda ni se registra).</param>
        /// <returns>La cuenta autenticada.</returns>
        /// <exception cref="UsuarioNoExistenteException">El usuario no está registrado.</exception>
        /// <exception cref="CuentaBloqueadaException">La cuenta ya estaba bloqueada o se bloquea en este intento.</exception>
        /// <exception cref="ContrasenaIncorrectaException">Contraseña incorrecta; quedan intentos.</exception>
        /// <exception cref="AccesoDenegadoException">La cuenta está desactivada (estado Inactivo).</exception>
        public Usuario Autenticar(string usuario, string clave)
        {
            string nombre = (usuario ?? string.Empty).Trim();
            var u = usuarios.BuscarPorNombre(nombre)
                    ?? throw new UsuarioNoExistenteException(nombre);

            if (u.Bloqueada) throw new CuentaBloqueadaException(nombre);
            if (!u.Activo) throw new AccesoDenegadoException($"La cuenta '{nombre}' está desactivada. Consulte al Administrador.");

            if (!hasher.Verificar(clave ?? string.Empty, u.ClaveHash))
            {
                u.IntentosFallidos++;
                u.Bloqueada = u.IntentosFallidos >= MaxIntentos;
                usuarios.Actualizar(u);
                if (u.Bloqueada) throw new CuentaBloqueadaException(nombre);
                throw new ContrasenaIncorrectaException(MaxIntentos - u.IntentosFallidos);
            }

            if (u.IntentosFallidos != 0)
            {
                u.IntentosFallidos = 0; // ingreso correcto: se reinicia el contador
                usuarios.Actualizar(u);
            }
            return u;
        }

        /// <summary>
        /// Desbloquea una cuenta y reinicia su contador. Solo lo puede hacer un Administrador
        /// (la autorización se comprueba aquí, no solo en la interfaz: RNF-04).
        /// </summary>
        /// <param name="solicitante">Usuario con sesión iniciada que pide el desbloqueo.</param>
        /// <param name="usuario">Cuenta a desbloquear.</param>
        /// <exception cref="AccesoDenegadoException">El solicitante no es Administrador.</exception>
        /// <exception cref="UsuarioNoExistenteException">La cuenta no existe.</exception>
        public void Desbloquear(Usuario solicitante, string usuario)
        {
            ArgumentNullException.ThrowIfNull(solicitante);
            if (solicitante.Rol != RolUsuario.Administrador)
            {
                throw new AccesoDenegadoException("Solo el Administrador puede desbloquear cuentas.");
            }

            string nombre = (usuario ?? string.Empty).Trim();
            var cuenta = usuarios.BuscarPorNombre(nombre)
                         ?? throw new UsuarioNoExistenteException(nombre);
            cuenta.IntentosFallidos = 0;
            cuenta.Bloqueada = false;
            usuarios.Actualizar(cuenta);
        }
    }
}
