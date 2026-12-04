// Archivo:   Consola/MenuConsola.cs
// Propósito: Menú de la consola de verificación: coordina las opciones y captura las excepciones por niveles.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
// Autoría:   la cadena de catch por niveles (validación → duplicado → no encontrado → sin conexión →
//            IspException → Exception) viene del Program.cs de Jefferson Olvera (rama
//            jefferson/u1-s6-tolerancia-fallos), ampliada con el inicio de sesión, las reglas de negocio y el log.

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Infraestructura;
using SistemaGestionISP.Models;
using SistemaGestionISP.Servicios;
using static SistemaGestionISP.Consola.EntradaConsola;

namespace SistemaGestionISP.Consola
{
    /// <summary>
    /// Consola de verificación de las capas de negocio y datos, mientras se construye la aplicación
    /// ASP.NET Core MVC (V2 §6.2). Solo habla con servicios: las reglas están en <c>Servicios/</c> y el SQL
    /// en <c>Repositories/</c>. Ninguna excepción cierra la aplicación: cada una se captura en el nivel
    /// que sabe qué decirle al usuario y su detalle técnico queda en el log (V2 §9).
    /// </summary>
    public class MenuConsola
    {
        /// <summary>Opciones del menú. Los valores coinciden con los números que se muestran.</summary>
        private enum OpcionMenu
        {
            Invalida = -1, Salir = 0,
            RegistrarCliente = 1, ListarClientes = 2, ConsultarPlanes = 3, VerServicios = 4, CambiarEstadoServicio = 5,
            IniciarSesion = 6, DesbloquearCuenta = 7, CerrarSesion = 8,
            VerFacturas = 9, EmitirFactura = 10, RegistrarPago = 11, HistorialPagos = 12,
            VerEquipos = 13, RegistrarEquipo = 14,
            VerSolicitudes = 15, RegistrarSolicitud = 16, AvanzarSolicitud = 17
        }

        private readonly AuthService auth;
        private readonly ClienteService clientes;
        private readonly CatalogoService catalogo;
        private readonly FacturaService facturas;
        private readonly EquipoService equipos;
        private readonly SoporteService soporte;
        private readonly IRegistroErrores registro;
        private readonly Dictionary<OpcionMenu, Action> acciones;
        private Usuario? sesion;

        /// <summary>Recibe todas sus dependencias por constructor (la raíz de composición es Program).</summary>
        /// <param name="auth">Servicio de autenticación.</param>
        /// <param name="clientes">Servicio de clientes (M1).</param>
        /// <param name="catalogo">Planes (M2) y estado del servicio (M4).</param>
        /// <param name="facturas">Servicio de facturación (M3).</param>
        /// <param name="equipos">Servicio de equipos (M2).</param>
        /// <param name="soporte">Servicio de soporte técnico (M4).</param>
        /// <param name="registro">Registro de eventos y errores.</param>
        public MenuConsola(AuthService auth, ClienteService clientes, CatalogoService catalogo, FacturaService facturas,
            EquipoService equipos, SoporteService soporte, IRegistroErrores registro)
        {
            this.auth = auth;
            this.clientes = clientes;
            this.catalogo = catalogo;
            this.facturas = facturas;
            this.equipos = equipos;
            this.soporte = soporte;
            this.registro = registro;
            // Tabla de despacho: reemplaza un switch largo (Replace Conditional with Polymorphism, Fowler).
            acciones = new()
            {
                [OpcionMenu.RegistrarCliente] = RegistrarCliente, [OpcionMenu.ListarClientes] = ListarClientes,
                [OpcionMenu.ConsultarPlanes] = MostrarPlanes, [OpcionMenu.VerServicios] = MostrarServicios,
                [OpcionMenu.CambiarEstadoServicio] = CambiarEstadoServicio, [OpcionMenu.IniciarSesion] = IniciarSesion,
                [OpcionMenu.DesbloquearCuenta] = DesbloquearCuenta, [OpcionMenu.CerrarSesion] = CerrarSesion,
                [OpcionMenu.VerFacturas] = VerFacturas, [OpcionMenu.EmitirFactura] = EmitirFactura,
                [OpcionMenu.RegistrarPago] = RegistrarPago, [OpcionMenu.HistorialPagos] = HistorialPagos,
                [OpcionMenu.VerEquipos] = VerEquipos, [OpcionMenu.RegistrarEquipo] = RegistrarEquipo,
                [OpcionMenu.VerSolicitudes] = VerSolicitudes, [OpcionMenu.RegistrarSolicitud] = RegistrarSolicitud,
                [OpcionMenu.AvanzarSolicitud] = AvanzarSolicitud,
                [OpcionMenu.Salir] = () => { }
            };
        }

        /// <summary>Bucle principal: muestra el menú y ejecuta opciones hasta que el usuario sale.</summary>
        public void Ejecutar()
        {
            OpcionMenu opcion;
            do
            {
                MostrarMenu();
                int? leida = LineaDeOpcion();
                opcion = leida is null ? OpcionMenu.Salir
                    : Enum.IsDefined(typeof(OpcionMenu), leida.Value) ? (OpcionMenu)leida.Value : OpcionMenu.Invalida;
                EjecutarConCaptura(opcion);
                if (opcion != OpcionMenu.Salir)
                {
                    Pausar();
                }
            } while (opcion != OpcionMenu.Salir);
        }

        /// <summary>
        /// Captura por niveles: primero los errores del dominio que el usuario puede corregir, luego los
        /// del entorno y al final cualquier fallo no previsto. Ninguno queda silenciado.
        /// </summary>
        private void EjecutarConCaptura(OpcionMenu opcion)
        {
            try
            {
                if (acciones.TryGetValue(opcion, out var accion)) accion();
                else Console.WriteLine("\n[AVISO] Opción no válida. Elija un número del menú.");
            }
            catch (ValidacionException ex)
            {
                Console.WriteLine($"\n[DATO INVÁLIDO] {ex.Message}");   // error del usuario: qué corregir
            }
            catch (ClienteDuplicadoException ex)
            {
                Console.WriteLine($"\n[DUPLICADO] {ex.Message}");
            }
            catch (RegistroDuplicadoException ex)
            {
                Console.WriteLine($"\n[DUPLICADO] {ex.Message}");
            }
            catch (RegistroNoEncontradoException ex)
            {
                Console.WriteLine($"\n[NO ENCONTRADO] {ex.Message}");
            }
            catch (ReglaNegocioException ex)
            {
                Console.WriteLine($"\n[REGLA DE NEGOCIO] {ex.Message}");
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

        // ------------------------------------------------------------------ acceso
        /// <summary>
        /// RF-01 y foro de la semana 6: inicio de sesión con las tres excepciones propias. Según la decisión
        /// de seguridad del V2 §9.3, el usuario inexistente y la contraseña incorrecta muestran el mismo
        /// mensaje (no se revela qué cuentas existen); la excepción concreta queda en el log. La cuenta
        /// bloqueada sí se informa, porque el usuario debe pedir el desbloqueo.
        /// </summary>
        private void IniciarSesion()
        {
            string usuario = Texto("\nUsuario: ");
            string clave = Clave("Contraseña: ");
            try
            {
                sesion = auth.Autenticar(usuario, clave);
                registro.Informacion($"Ingreso correcto de '{sesion.NombreUsuario}' ({sesion.Rol.ABaseDeDatos()})");
                Console.WriteLine($"\n[OK] Bienvenido, {sesion.NombreCompleto} ({sesion.Rol.ABaseDeDatos()}).");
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
            string cuenta = Texto("\nCuenta a desbloquear: ");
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

        // ------------------------------------------------------------------ M1 y M4 (servicio)
        /// <summary>RF-04: pide los datos del cliente y el plan, y registra el cliente con su contrato.</summary>
        private void RegistrarCliente()
        {
            Exigir(Modulo.Clientes, editar: true);
            ImprimirPlanes();
            var cliente = new Cliente
            {
                Identificacion = Texto("\nCédula o RUC: "),
                NombresApellidos = Texto("Nombres y apellidos: "),
                Direccion = Texto("Dirección de instalación: "),
                Telefono = Texto("Teléfono (solo dígitos): "),
                Correo = Texto("Correo electrónico: ")
            };
            int idPlan = Entero("ID del plan contratado: ", "Plan");
            string codigoContrato = clientes.Registrar(cliente, idPlan); // valida (RNF-02) y registra en una transacción
            Console.WriteLine($"\n[OK] Cliente registrado con el contrato {codigoContrato}.");
        }

        /// <summary>RF-05: muestra los clientes con su plan y el estado de su contrato.</summary>
        private void ListarClientes()
        {
            Exigir(Modulo.Clientes, editar: false);
            Console.WriteLine("\n--- CLIENTES ---");
            foreach (var c in clientes.Listar())
            {
                Console.WriteLine($"{c.Identificacion} | {c.NombresApellidos} | {c.CodigoContrato} | {c.NombrePlan} | {c.EstadoContrato}");
            }
        }

        /// <summary>Módulo 2: muestra el catálogo de planes de Internet.</summary>
        private void MostrarPlanes()
        {
            Exigir(Modulo.PlanesEquipos, editar: false);
            ImprimirPlanes();
        }

        /// <summary>RF-19: muestra el estado del servicio de cada contrato.</summary>
        private void MostrarServicios()
        {
            Exigir(Modulo.Soporte, editar: false);
            ImprimirServicios();
        }

        /// <summary>RF-20: cambia el estado de un servicio y sincroniza el contrato (RN-07).</summary>
        private void CambiarEstadoServicio()
        {
            Exigir(Modulo.Soporte, editar: true);
            ImprimirServicios();
            int idServicio = Entero("\nID del servicio: ", "Servicio");
            EstadoServicio estado = ValidadorCliente.ValidarEstadoServicio(Texto("Nuevo estado (Activo / Suspendido / Pendiente): "));
            catalogo.CambiarEstadoServicio(idServicio, estado);
            Console.WriteLine("\n[OK] Estado del servicio actualizado y contrato sincronizado (RN-07).");
        }

        // ------------------------------------------------------------------ M3 facturación
        /// <summary>RF-14: lista las facturas (con el vencimiento RN-04 ya aplicado).</summary>
        private void VerFacturas()
        {
            Exigir(Modulo.Facturacion, editar: false);
            Console.WriteLine("\n--- FACTURAS ---");
            foreach (var f in facturas.Listar())
            {
                Console.WriteLine($"ID: {f.IdFactura} | {f.CodigoFactura} | {f.NombreCliente} | {f.CodigoContrato} | emisión {f.FechaEmision:yyyy-MM-dd} | vence {f.FechaVencimiento:yyyy-MM-dd} | ${f.ValorTotal} | {f.Estado.ATexto()}");
            }
        }

        /// <summary>RF-13: emite una factura Pendiente para un contrato.</summary>
        private void EmitirFactura()
        {
            Exigir(Modulo.Facturacion, editar: true);
            ImprimirServicios(); // muestra los contratos vigentes
            int idContrato = Entero("\nID del contrato (ver «contrato ID» en la lista): ", "Contrato");
            decimal valor = Decimal("Valor total (USD): ", "Valor");
            DateTime emision = Fecha("Fecha de emisión AAAA-MM-DD (vacío = hoy): ", "Emisión", DateTime.Today);
            DateTime vencimiento = Fecha("Fecha de vencimiento AAAA-MM-DD (vacío = 15 días): ", "Vencimiento", emision.AddDays(15));
            string codigo = facturas.Emitir(idContrato, valor, emision, vencimiento);
            Console.WriteLine($"\n[OK] Factura {codigo} emitida en estado Pendiente.");
        }

        /// <summary>RF-15 y RF-16: registra el pago total de una factura.</summary>
        private void RegistrarPago()
        {
            Exigir(Modulo.Facturacion, editar: true);
            int idFactura = Entero("\nID de la factura: ", "Factura");
            DateTime fecha = Fecha("Fecha del pago AAAA-MM-DD (vacío = hoy): ", "Fecha de pago", DateTime.Today);
            MetodoPago metodo = Opcion<MetodoPago>("Método (Efectivo / Transferencia / Tarjeta / Depósito): ", "Método de pago");
            string codigo = facturas.RegistrarPago(idFactura, fecha, metodo);
            Console.WriteLine($"\n[OK] Pago {codigo} registrado; la factura quedó Pagada.");
        }

        /// <summary>RF-17: historial de pagos.</summary>
        private void HistorialPagos()
        {
            Exigir(Modulo.Facturacion, editar: false);
            Console.WriteLine("\n--- HISTORIAL DE PAGOS ---");
            foreach (var p in facturas.HistorialPagos())
            {
                Console.WriteLine($"{p.CodigoPago} | {p.CodigoFactura} | {p.NombreCliente} | {p.FechaPago:yyyy-MM-dd} | ${p.ValorPagado} | {p.Metodo.ATexto()}");
            }
        }

        // ------------------------------------------------------------------ M2 equipos
        /// <summary>RF-12: inventario de equipos.</summary>
        private void VerEquipos()
        {
            Exigir(Modulo.PlanesEquipos, editar: false);
            Console.WriteLine("\n--- EQUIPOS ---");
            foreach (var e in equipos.Listar())
            {
                Console.WriteLine($"ID: {e.IdEquipo} | {e.CodigoEquipo} | {e.TipoEquipo} | {e.MarcaModelo} | serie {e.NumeroSerie} | {e.CodigoContrato} | {e.Estado.ATexto()}");
            }
        }

        /// <summary>RF-11: registra un equipo (RN-03: sin contrato no puede estar Asignado).</summary>
        private void RegistrarEquipo()
        {
            Exigir(Modulo.PlanesEquipos, editar: true);
            var equipo = new Equipo
            {
                TipoEquipo = Texto("\nTipo (ONT, router…): "),
                MarcaModelo = Texto("Marca y modelo: "),
                NumeroSerie = Texto("Número de serie: "),
                IdContrato = EnteroOpcional("ID del contrato (vacío = en bodega): ", "Contrato")
            };
            equipo.Estado = Opcion<EstadoEquipo>("Estado (Asignado / Disponible / En mantenimiento): ", "Estado");
            Console.WriteLine($"\n[OK] Equipo {equipos.Registrar(equipo)} registrado.");
        }

        // ------------------------------------------------------------------ M4 soporte
        /// <summary>RF-22: lista las solicitudes de soporte.</summary>
        private void VerSolicitudes()
        {
            Exigir(Modulo.Soporte, editar: false);
            Console.WriteLine("\n--- SOLICITUDES DE SOPORTE ---");
            foreach (var s in soporte.Listar())
            {
                Console.WriteLine($"ID: {s.IdSoporte} | {s.CodigoSolicitud} | {s.NombreCliente} | {s.FechaRegistro:yyyy-MM-dd} | {s.Estado.ATexto()} | {s.Descripcion}");
            }
        }

        /// <summary>RF-21: registra una solicitud de soporte Abierta.</summary>
        private void RegistrarSolicitud()
        {
            Exigir(Modulo.Soporte, editar: true);
            int idCliente = Entero("\nID del cliente: ", "Cliente");
            string descripcion = Texto("Descripción del problema: ");
            Console.WriteLine($"\n[OK] Solicitud {soporte.Registrar(idCliente, descripcion)} registrada en estado Abierto.");
        }

        /// <summary>RF-22 y RN-06: avanza una solicitud al estado siguiente.</summary>
        private void AvanzarSolicitud()
        {
            Exigir(Modulo.Soporte, editar: true);
            int idSoporte = Entero("\nID de la solicitud: ", "Solicitud");
            Console.WriteLine($"\n[OK] La solicitud pasó a «{soporte.Avanzar(idSoporte).ATexto()}».");
        }

        // ------------------------------------------------------------------ apoyo
        private void ImprimirPlanes()
        {
            Console.WriteLine("\n--- PLANES DE INTERNET ---");
            foreach (var p in catalogo.ListarPlanes())
            {
                Console.WriteLine($"ID: {p.IdPlan} | {p.CodigoPlan} | {p.NombrePlan} ({p.Velocidad}) - ${p.PrecioMensual} | {p.Estado}");
            }
        }

        private void ImprimirServicios()
        {
            Console.WriteLine("\n--- ESTADO DE LOS SERVICIOS ---");
            foreach (var s in catalogo.ListarServicios())
            {
                Console.WriteLine($"ID: {s.IdServicio} | {s.CodigoServicio} | {s.NombreCliente} | contrato ID {s.IdContrato} {s.CodigoContrato} | {s.EstadoServicio} | {s.FechaActualizacion:yyyy-MM-dd}");
            }
        }

        /// <summary>V2 §4.6: hay que iniciar sesión, y el rol debe tener el permiso (Tabla 10, RNF-04).</summary>
        private void Exigir(Modulo modulo, bool editar) => Permisos.Exigir(ExigirSesion(), modulo, editar);

        private Usuario ExigirSesion() => sesion ?? throw new AccesoDenegadoException("Inicie sesión primero (opción 6).");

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
            Console.WriteLine(sesion is null ? "Sesión: (ninguna)" : $"Sesión: {sesion.NombreUsuario} ({sesion.Rol.ABaseDeDatos()})");
            Console.WriteLine(" M1  1. Registrar cliente con contrato    2. Listar clientes");
            Console.WriteLine(" M2  3. Consultar planes                  13. Ver equipos      14. Registrar equipo");
            Console.WriteLine(" M3  9. Ver facturas   10. Emitir factura   11. Registrar pago   12. Historial de pagos");
            Console.WriteLine(" M4  4. Ver servicios   5. Cambiar estado del servicio");
            Console.WriteLine("    15. Ver solicitudes de soporte   16. Registrar solicitud   17. Avanzar solicitud");
            Console.WriteLine(" Acceso  6. Iniciar sesión   7. Desbloquear cuenta (Administrador)   8. Cerrar sesión");
            Console.WriteLine("  0. Salir");
            Console.Write("\nSeleccione una opción: ");
        }
    }
}
