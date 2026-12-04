// Archivo:   Consola/MenuConsola.cs
// Propósito: Menú de la consola de verificación: interacción con el usuario y captura de excepciones por niveles.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
// Autoría:   la cadena de catch por niveles (validación → duplicado → no encontrado → sin conexión →
//            IspException → Exception) viene del Program.cs de Jefferson Olvera (rama
//            jefferson/u1-s6-tolerancia-fallos), ampliada con el inicio de sesión y el log.

using System.Text;
using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Infraestructura;
using SistemaGestionISP.Models;
using SistemaGestionISP.Repositories;
using SistemaGestionISP.Servicios;

namespace SistemaGestionISP.Consola
{
    /// <summary>
    /// Consola de verificación de la capa de negocio y datos, mientras se construye la aplicación
    /// ASP.NET Core MVC (V2 §6.2). Solo interactúa con el usuario: las reglas están en los servicios
    /// y el SQL en los repositorios. Ninguna excepción cierra la aplicación: cada una se captura en el
    /// nivel que sabe qué decirle al usuario y su detalle técnico queda en el log (V2 §9).
    /// </summary>
    public class MenuConsola
    {
        /// <summary>Opciones del menú. Los valores coinciden con los números que se muestran.</summary>
        private enum OpcionMenu
        {
            Invalida = -1,
            Salir = 0,
            RegistrarCliente = 1,      // RF-04
            ListarClientes = 2,        // RF-05
            ConsultarPlanes = 3,       // RF-09 (consulta)
            VerServicios = 4,          // RF-19
            CambiarEstadoServicio = 5, // RF-20 / RN-07
            IniciarSesion = 6,         // RF-01 / RNF-05 (foro S6)
            DesbloquearCuenta = 7,     // solo Administrador
            CerrarSesion = 8           // RF-03
        }

        private const char MarcaBom = (char)0xFEFF;

        private readonly AuthService auth;
        private readonly ClienteServicio clientes;
        private readonly IPlanRepositorio planes;
        private readonly IServicioRepositorio servicios;
        private readonly IRegistroErrores registro;
        private Usuario? sesion;

        /// <summary>Recibe todas sus dependencias por constructor (la raíz de composición es Program).</summary>
        /// <param name="auth">Servicio de autenticación.</param>
        /// <param name="clientes">Servicio de clientes.</param>
        /// <param name="planes">Repositorio de planes.</param>
        /// <param name="servicios">Repositorio de servicios.</param>
        /// <param name="registro">Registro de eventos y errores.</param>
        public MenuConsola(AuthService auth, ClienteServicio clientes, IPlanRepositorio planes,
            IServicioRepositorio servicios, IRegistroErrores registro)
        {
            this.auth = auth;
            this.clientes = clientes;
            this.planes = planes;
            this.servicios = servicios;
            this.registro = registro;
        }

        /// <summary>Bucle principal: muestra el menú y ejecuta opciones hasta que el usuario sale.</summary>
        public void Ejecutar()
        {
            OpcionMenu opcion;
            do
            {
                MostrarMenu();
                opcion = LeerOpcion();
                EjecutarConCaptura(opcion);
                if (opcion != OpcionMenu.Salir)
                {
                    Pausar();
                }
            } while (opcion != OpcionMenu.Salir);
        }

        /// <summary>
        /// Captura por niveles: primero los errores del dominio que el usuario puede corregir, luego
        /// los del entorno y al final cualquier fallo no previsto. Ninguno queda silenciado.
        /// </summary>
        private void EjecutarConCaptura(OpcionMenu opcion)
        {
            try
            {
                Despachar(opcion);
            }
            catch (ValidacionException ex)
            {
                Console.WriteLine($"\n[DATO INVÁLIDO] {ex.Message}");   // error del usuario: qué corregir
            }
            catch (ClienteDuplicadoException ex)
            {
                Console.WriteLine($"\n[DUPLICADO] {ex.Message}");
            }
            catch (RegistroNoEncontradoException ex)
            {
                Console.WriteLine($"\n[NO ENCONTRADO] {ex.Message}");
            }
            catch (AccesoDenegadoException ex)
            {
                registro.Advertencia($"Acceso denegado a {sesion?.NombreUsuario ?? "(sin sesión)"}", ex);
                Console.WriteLine($"\n[ACCESO DENEGADO] {ex.Message}");
            }
            catch (ConexionBDException ex)
            {
                // Degradación aceptable: sin base de datos la aplicación sigue abierta.
                registro.Error("Base de datos no disponible", ex);
                Console.WriteLine($"\n[SIN CONEXIÓN] {ex.Message} La aplicación sigue abierta: puede intentarlo de nuevo.");
            }
            catch (IspException ex)
            {
                registro.Error("Error del dominio no clasificado", ex);
                Console.WriteLine($"\n[ERROR] {ex.Message}");
            }
            catch (Exception ex)
            {
                // Fallo no previsto: se registra con su pila y NO se exponen detalles técnicos al usuario.
                registro.Error("Error inesperado en la consola", ex);
                Console.WriteLine("\n[ERROR INESPERADO] Ocurrió un error no previsto. El detalle quedó registrado en la carpeta logs/.");
            }
        }

        private void Despachar(OpcionMenu opcion)
        {
            switch (opcion)
            {
                case OpcionMenu.RegistrarCliente: RegistrarCliente(); break;
                case OpcionMenu.ListarClientes: ListarClientes(); break;
                case OpcionMenu.ConsultarPlanes: MostrarPlanes(); break;
                case OpcionMenu.VerServicios: MostrarServicios(); break;
                case OpcionMenu.CambiarEstadoServicio: CambiarEstadoServicio(); break;
                case OpcionMenu.IniciarSesion: IniciarSesion(); break;
                case OpcionMenu.DesbloquearCuenta: DesbloquearCuenta(); break;
                case OpcionMenu.CerrarSesion: CerrarSesion(); break;
                case OpcionMenu.Salir: break;
                default: Console.WriteLine("\n[AVISO] Opción no válida. Elija un número del menú."); break;
            }
        }

        /// <summary>
        /// RF-01 y foro de la semana 6: inicio de sesión con las tres excepciones propias. Según la
        /// decisión de seguridad del V2 §9.3, el usuario inexistente y la contraseña incorrecta muestran
        /// el mismo mensaje (no se revela qué cuentas existen); la excepción concreta queda en el log.
        /// La cuenta bloqueada sí se informa, porque el usuario debe pedir el desbloqueo.
        /// </summary>
        private void IniciarSesion()
        {
            string usuario = LeerTexto("\nUsuario: ");
            string clave = LeerClave("Contraseña: ");
            try
            {
                sesion = auth.Autenticar(usuario, clave);
                registro.Informacion($"Ingreso correcto de '{sesion.NombreUsuario}' ({sesion.Rol})");
                Console.WriteLine($"\n[OK] Bienvenido, {sesion.NombreCompleto} ({sesion.Rol}).");
            }
            catch (CuentaBloqueadaException ex)
            {
                registro.Advertencia($"Ingreso rechazado: cuenta bloqueada '{usuario}'", ex);
                Console.WriteLine($"\n[CUENTA BLOQUEADA] {ex.Message} Solicite el desbloqueo al Administrador.");
            }
            catch (AutenticacionException ex) // UsuarioNoExistenteException o ContrasenaIncorrectaException
            {
                registro.Advertencia($"Intento de ingreso fallido para '{usuario}'", ex);
                Console.WriteLine("\n[ERROR] Usuario o contraseña incorrectos.");
            }
        }

        /// <summary>Desbloquea una cuenta; la autorización (solo Administrador) la comprueba AuthService.</summary>
        private void DesbloquearCuenta()
        {
            var actual = ExigirSesion();
            string cuenta = LeerTexto("\nCuenta a desbloquear: ");
            auth.Desbloquear(actual, cuenta);
            registro.Informacion($"'{actual.NombreUsuario}' desbloqueó la cuenta '{cuenta}'");
            Console.WriteLine($"\n[OK] La cuenta '{cuenta}' quedó desbloqueada y su contador en cero.");
        }

        /// <summary>RF-03: cierra la sesión actual.</summary>
        private void CerrarSesion()
        {
            Console.WriteLine(sesion is null ? "\n[AVISO] No hay una sesión iniciada." : $"\n[OK] Sesión de '{sesion.NombreUsuario}' cerrada.");
            sesion = null;
        }

        /// <summary>RF-04: pide los datos del cliente y el plan, y registra el cliente con su contrato.</summary>
        private void RegistrarCliente()
        {
            Permisos.Exigir(ExigirSesion(), Modulo.Clientes, editar: true);
            MostrarPlanes(exigirPermiso: false);

            var cliente = new Cliente
            {
                Identificacion = LeerTexto("\nCédula o RUC: "),
                NombresApellidos = LeerTexto("Nombres y apellidos: "),
                Direccion = LeerTexto("Dirección de instalación: "),
                Telefono = LeerTexto("Teléfono (solo dígitos): "),
                Correo = LeerTexto("Correo electrónico: ")
            };
            if (!int.TryParse(LeerTexto("ID del plan contratado: "), out int idPlan))
            {
                throw new ValidacionException("Plan", "El ID del plan debe ser un número entero.");
            }

            string codigoContrato = clientes.Registrar(cliente, idPlan); // valida (RNF-02) y registra en una transacción
            Console.WriteLine($"\n[OK] Cliente registrado con el contrato {codigoContrato}.");
        }

        /// <summary>RF-05: muestra los clientes con su plan y el estado de su contrato.</summary>
        private void ListarClientes()
        {
            Permisos.Exigir(ExigirSesion(), Modulo.Clientes, editar: false);
            Console.WriteLine("\n--- CLIENTES ---");
            foreach (var c in clientes.Listar())
            {
                Console.WriteLine($"{c.Identificacion} | {c.NombresApellidos} | {c.CodigoContrato} | {c.NombrePlan} | {c.EstadoContrato}");
            }
        }

        /// <summary>Módulo 2: muestra el catálogo de planes de Internet.</summary>
        private void MostrarPlanes(bool exigirPermiso = true)
        {
            if (exigirPermiso)
            {
                Permisos.Exigir(ExigirSesion(), Modulo.PlanesEquipos, editar: false);
            }
            Console.WriteLine("\n--- PLANES DE INTERNET ---");
            foreach (var p in planes.Listar())
            {
                Console.WriteLine($"ID: {p.IdPlan} | {p.CodigoPlan} | {p.NombrePlan} ({p.Velocidad}) - ${p.PrecioMensual} | {p.Estado}");
            }
        }

        /// <summary>RF-19: muestra el estado del servicio de cada contrato.</summary>
        private void MostrarServicios()
        {
            Permisos.Exigir(ExigirSesion(), Modulo.Soporte, editar: false);
            ImprimirServicios();
        }

        /// <summary>RF-20: cambia el estado de un servicio y sincroniza el contrato (RN-07).</summary>
        private void CambiarEstadoServicio()
        {
            Permisos.Exigir(ExigirSesion(), Modulo.Soporte, editar: true);
            ImprimirServicios();

            if (!int.TryParse(LeerTexto("\nID del servicio: "), out int idServicio))
            {
                throw new ValidacionException("Servicio", "El ID del servicio debe ser un número entero.");
            }
            EstadoServicio estado = ValidadorCliente.ValidarEstadoServicio(
                LeerTexto("Nuevo estado (Activo / Suspendido / Pendiente): "));

            if (!servicios.CambiarEstado(idServicio, estado))
            {
                throw new RegistroNoEncontradoException("el servicio", idServicio);
            }
            Console.WriteLine("\n[OK] Estado del servicio actualizado y contrato sincronizado (RN-07).");
        }

        private void ImprimirServicios()
        {
            Console.WriteLine("\n--- ESTADO DE LOS SERVICIOS ---");
            foreach (var s in servicios.Listar())
            {
                Console.WriteLine($"ID: {s.IdServicio} | {s.CodigoServicio} | {s.NombreCliente} | {s.CodigoContrato} | {s.EstadoServicio} | {s.FechaActualizacion:yyyy-MM-dd}");
            }
        }

        /// <summary>V2 §4.6: todo usuario debe autenticarse antes de operar el sistema.</summary>
        private Usuario ExigirSesion()
        {
            return sesion ?? throw new AccesoDenegadoException("Inicie sesión primero (opción 6).");
        }

        /// <summary>Limpia la pantalla (solo en una consola real) y dibuja el menú principal.</summary>
        private void MostrarMenu()
        {
            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }
            Console.WriteLine("================================================");
            Console.WriteLine("   ISP MANAGER - GRUPO D (consola de verificación)");
            Console.WriteLine("================================================");
            Console.WriteLine(sesion is null ? "Sesión: (ninguna)" : $"Sesión: {sesion.NombreUsuario} ({sesion.Rol})");
            Console.WriteLine("1. [M1] Registrar cliente con contrato");
            Console.WriteLine("2. [M1] Listar clientes");
            Console.WriteLine("3. [M2] Consultar planes de Internet");
            Console.WriteLine("4. [M4] Ver estado de los servicios");
            Console.WriteLine("5. [M4] Cambiar estado de un servicio");
            Console.WriteLine("6. Iniciar sesión");
            Console.WriteLine("7. Desbloquear cuenta (Administrador)");
            Console.WriteLine("8. Cerrar sesión");
            Console.WriteLine("0. Salir");
            Console.Write("\nSeleccione una opción: ");
        }

        /// <summary>
        /// Lee la opción escrita. Fin de la entrada (ejecución redirigida) equivale a Salir, para no
        /// quedar en un bucle infinito; un texto que no es una opción devuelve Invalida.
        /// </summary>
        private static OpcionMenu LeerOpcion()
        {
            string? linea = Console.ReadLine();
            if (linea is null)
            {
                return OpcionMenu.Salir;
            }
            bool esNumero = int.TryParse(Normalizar(linea), out int valor);
            return esNumero && Enum.IsDefined(typeof(OpcionMenu), valor) && valor != (int)OpcionMenu.Invalida
                ? (OpcionMenu)valor
                : OpcionMenu.Invalida;
        }

        /// <summary>Espera una tecla (solo con teclado real; con entrada redirigida ReadKey lanzaría excepción).</summary>
        private static void Pausar()
        {
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            if (!Console.IsInputRedirected)
            {
                Console.ReadKey(intercept: true);
            }
        }

        /// <summary>Muestra un mensaje y devuelve lo que el usuario escribe (nunca nulo).</summary>
        private static string LeerTexto(string mensaje)
        {
            Console.Write(mensaje);
            return Normalizar(Console.ReadLine() ?? string.Empty);
        }

        /// <summary>Lee la contraseña mostrando asteriscos; con la entrada redirigida la lee como texto.</summary>
        private static string LeerClave(string mensaje)
        {
            Console.Write(mensaje);
            if (Console.IsInputRedirected)
            {
                return Console.ReadLine() ?? string.Empty;
            }

            var clave = new StringBuilder();
            ConsoleKeyInfo tecla;
            while ((tecla = Console.ReadKey(intercept: true)).Key != ConsoleKey.Enter)
            {
                if (tecla.Key == ConsoleKey.Backspace && clave.Length > 0)
                {
                    clave.Length--;
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(tecla.KeyChar))
                {
                    clave.Append(tecla.KeyChar);
                    Console.Write('*');
                }
            }
            Console.WriteLine();
            return clave.ToString();
        }

        /// <summary>Quita espacios y la marca BOM que algunas consolas anteponen a la entrada redirigida.</summary>
        private static string Normalizar(string texto) => texto.Trim().Trim(MarcaBom).Trim();
    }
}
