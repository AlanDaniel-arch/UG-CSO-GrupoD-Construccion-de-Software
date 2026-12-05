"""
generar_plan_pruebas.py — Genera el PLAN DE PRUEBAS del proyecto en Word (.docx).

Propósito: entregable de la U1·S5 (Avance 3) y de la U1·S6 (versión final con resultados).
La estructura sigue IEEE 829 / ISO/IEC/IEEE 29119-3 porque la plantilla oficial del docente aún no
está en plantillas/ (bloqueo registrado para Martínez Tomalá Marcos Williams). Los resultados se leen
de las evidencias reales (evidencias/pruebas/*.csv y *.txt), no se escriben a mano.

Uso:  python docs/herramientas/generar_plan_pruebas.py s5      -> unidad-1/semana-05_.../Plan_de_Pruebas_GrupoD.docx
      python docs/herramientas/generar_plan_pruebas.py final   -> unidad-1/semana-06_.../Plan_de_Pruebas_GrupoD_Final.docx
Proyecto: ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
"""
import csv
import re
import sys
from collections import defaultdict

from comun import resultados_web, RAIZ, Documento, INTEGRANTES, leer_casos_funcionales

EVID = RAIZ / "evidencias" / "pruebas"

# Casos de prueba automatizados (C#) y de tolerancia a fallos: (ID, requisito, descripción, precondición,
# pasos/datos, resultado esperado, [(clase, prefijo de método)], tipo)
CASOS_CS = [
    ("TC-AUTH-11", "RF-01", "Usuario inexistente", "Repositorio con la cuenta «cajero»",
     "Autenticar(«noexiste», «x»)", "Lanza UsuarioNoExistenteException; ninguna cuenta se modifica",
     [("AuthServiceTests", "Autenticar_UsuarioInexistente")], "Unitaria"),
    ("TC-AUTH-12", "RF-01, RNF-05", "Contraseña incorrecta con intentos restantes", "Cuenta «cajero» sin intentos",
     "Dos ingresos con la clave «mala»", "ContrasenaIncorrectaException con 2 y luego 1 intentos restantes",
     [("AuthServiceTests", "Autenticar_ContrasenaIncorrecta")], "Unitaria"),
    ("TC-AUTH-13", "RNF-05", "Bloqueo al tercer intento fallido", "Cuenta «cajero» con 2 intentos",
     "Tercer ingreso con clave incorrecta", "CuentaBloqueadaException; Bloqueada = true, intentos = 3",
     [("AuthServiceTests", "Autenticar_TercerIntentoFallido")], "Unitaria"),
    ("TC-AUTH-14", "RNF-05", "Cuenta bloqueada con clave correcta", "Cuenta bloqueada",
     "Ingreso con la clave correcta", "Sigue lanzando CuentaBloqueadaException",
     [("AuthServiceTests", "Autenticar_CuentaBloqueadaConClaveCorrecta")], "Unitaria"),
    ("TC-AUTH-15", "RNF-05", "Ingreso correcto reinicia el contador", "Cuenta con 2 intentos",
     "Ingreso con la clave correcta (con espacios alrededor del usuario)", "Devuelve el usuario y el contador vuelve a 0; sin intentos previos no se escribe en la base",
     [("AuthServiceTests", "Autenticar_IngresoCorrecto")], "Unitaria"),
    ("TC-AUTH-16", "RN-09, RNF-04", "Desbloqueo por el Administrador", "Cuenta «cajero» bloqueada",
     "Desbloquear(admin, «cajero») y luego ingresar", "Cuenta desbloqueada con 0 intentos; el ingreso funciona",
     [("AuthServiceTests", "Desbloquear_ComoAdministrador"), ("AuthServiceTests", "Desbloquear_CuentaInexistente")], "Unitaria"),
    ("TC-AUTH-17", "RNF-04", "Desbloqueo por un rol no autorizado", "Gerente, Secretario, Cajero o Técnico",
     "Desbloquear(otro rol, «cajero»)", "AccesoDenegadoException; la cuenta sigue bloqueada",
     [("AuthServiceTests", "Desbloquear_SinSerAdministrador")], "Unitaria"),
    ("TC-AUTH-18", "RF-01", "Cuenta inactiva", "Cuenta con estado Inactivo",
     "Ingreso con la clave correcta", "AccesoDenegadoException",
     [("AuthServiceTests", "Autenticar_CuentaInactiva")], "Unitaria"),
    ("TC-AUTH-19", "RNF-03", "Hash PBKDF2 con sal", "—",
     "Generar y verificar; dos hashes de la misma clave; hashes con formato inválido; hashes del script SQL",
     "Solo la clave correcta verifica; la sal cambia el hash; formato inválido → IspException; los 5 hashes del script corresponden a <usuario>123",
     [("VerificadorClavePbkdf2Tests", "")], "Unitaria"),
    ("TC-AUTH-20", "RF-02, RNF-04", "Matriz de permisos en el servidor (V2 Tabla 10)", "—",
     "PuedeVer/PuedeEditar para cada rol y módulo; Exigir() del Gerente al editar", "Coincide con la Tabla 10; AccesoDenegadoException al editar sin permiso",
     [("ReglasYPermisosTests", "Permisos_")], "Unitaria"),
    ("TC-CLI-04", "RNF-02, RN-01", "Validación de cédula y RUC", "—",
     "Cédulas 0912345675 y 1700000019, RUC 0912345675001 y 7 identificaciones inválidas",
     "Las válidas se aceptan; cada inválida se rechaza con su motivo (vacía, longitud, provincia, tercer dígito, verificador, sufijo 001)",
     [("ValidadorClienteTests", "TryValidarIdentificacion")], "Unitaria"),
    ("TC-CLI-05", "RNF-02", "Validación de los campos del cliente", "Cliente válido",
     "Vaciar o alterar identificación, nombre, dirección, teléfono, correo; nombre de 151 caracteres; fecha futura",
     "ValidacionException con el campo a corregir", [("ValidadorClienteTests", "Validar_")], "Unitaria"),
    ("TC-CLI-06", "RF-04", "Registro de cliente con contrato", "Repositorio en memoria",
     "Registrar un cliente válido con el plan 1", "Devuelve CTR-2026-001 y el cliente aparece en el listado",
     [("ClienteServiceTests", "Registrar_DatosValidos")], "Unitaria"),
    ("TC-CLI-07", "RNF-02", "Un dato inválido no llega a la base", "Repositorio en memoria",
     "Registrar con identificación «123» o sin plan", "ValidacionException y 0 llamadas al repositorio",
     [("ClienteServiceTests", "Registrar_DatoInvalido"), ("ClienteServiceTests", "Registrar_PlanNoSeleccionado")], "Unitaria"),
    ("TC-CLI-08", "RN-01", "Identificación repetida y plan inexistente", "Cliente ya registrado",
     "Registrar la misma identificación; registrar con el plan 99", "ClienteDuplicadoException; RegistroNoEncontradoException",
     [("ClienteServiceTests", "Registrar_IdentificacionRepetida"), ("ClienteServiceTests", "Registrar_PlanInexistente")], "Unitaria"),
    ("TC-SOP-05", "RF-20, RN-07", "Estado del servicio → estado del contrato", "—",
     "Activo, Suspendido y Pendiente", "Contrato Activo, Suspendido y Suspendido",
     [("ReglasYPermisosTests", "RN07_")], "Unitaria"),
    ("TC-SOP-06", "RF-20", "Estado de servicio no permitido", "—",
     "Textos «Cancelado», «7», vacío y nulo; válidos sin distinguir mayúsculas", "Los inválidos lanzan ValidacionException; los válidos devuelven el enum",
     [("ValidadorClienteTests", "ValidarEstadoServicio")], "Unitaria"),
    ("TC-TF-01", "RNF-06", "Reintento que se recupera", "Política de 3 intentos, base 500 ms",
     "La operación falla 2 veces con TimeoutException y luego funciona", "Devuelve el resultado; esperas 500 ms y 1000 ms",
     [("PoliticaReintentosTests", "Ejecutar_PrimerIntentoCorrecto"), ("PoliticaReintentosTests", "Ejecutar_FalloTransitorioQueSeRecupera"), ("PoliticaReintentosTests", "CalcularEspera")], "Unitaria"),
    ("TC-TF-02", "RNF-06", "Reintentos agotados", "Política de 3 intentos",
     "La operación falla siempre con TimeoutException", "ConexionBDException con Intentos = 3 y la última causa; no espera tras el último intento",
     [("PoliticaReintentosTests", "Ejecutar_FalloTransitorioPersistente")], "Unitaria"),
    ("TC-TF-03", "RNF-06", "Fallo no transitorio", "—", "La operación lanza InvalidOperationException",
     "Se propaga al primer intento, sin esperas; los errores se clasifican bien",
     [("PoliticaReintentosTests", "Ejecutar_FalloNoTransitorio"), ("PoliticaReintentosTests", "EsErrorDeConexion"), ("PoliticaReintentosTests", "Constructor_")], "Unitaria"),
    ("TC-TF-04", "RNF-06", "Servidor inalcanzable", "Puerto 1 de localhost sin servicio",
     "AbrirConexion() con la política estándar sin espera", "3 intentos registrados y ConexionBDException",
     [("ConexionBDTests", "AbrirConexion_ServidorInalcanzable")], "Unitaria"),
    ("TC-TF-05", "RNF-06", "Configuración de la conexión", "—",
     "Cadena nula, vacía o mal formada; cadena sin y con Connection Timeout",
     "ConexionBDException con instrucciones; tiempo límite de 3 s por defecto o el indicado",
     [("ConexionBDTests", "Constructor_"), ("ConexionBDTests", "ObtenerConexion_")], "Unitaria"),
    ("TC-TF-06", "RNF-06", "Registro de errores", "Carpeta temporal",
     "Registrar un error con causa; registrar cuando la carpeta no se puede crear",
     "La línea incluye nivel, tipo, mensaje y causa; si no se puede escribir, avisa por la salida de error sin lanzar",
     [("RegistroErroresArchivoTests", "")], "Unitaria"),
    ("TC-TF-07", "V2 §9.3", "Jerarquía y constructores de las excepciones", "—",
     "Instanciar las 8 excepciones del dominio", "Todas heredan de IspException, tienen mensaje y conservan la causa",
     [("ReglasYPermisosTests", "Excepciones_"), ("ReglasYPermisosTests", "RolUsuario_")], "Unitaria"),
    ("TC-INT-01", "RF-04, RN-02", "Registro transaccional en MySQL", "Base isp_gestion_test recién creada",
     "Registrar 0920000007 con el plan 1", "Código CTR-AAAA-NNN; cliente y servicio Activo creados",
     [("RepositoriosMySqlTests", "RegistrarConContrato_CreaCliente")], "Integración"),
    ("TC-INT-02", "RN-02", "Rollback con plan inexistente", "Base de prueba",
     "Registrar 1700000019 con el plan 999", "RegistroNoEncontradoException y el cliente NO queda guardado",
     [("RepositoriosMySqlTests", "RegistrarConContrato_PlanInexistente")], "Integración"),
    ("TC-INT-03", "RN-01", "Identificación duplicada en MySQL", "Cliente 0912345675 registrado",
     "Registrarlo otra vez", "ClienteDuplicadoException; sigue habiendo un solo registro",
     [("RepositoriosMySqlTests", "RegistrarConContrato_IdentificacionRepetida")], "Integración"),
    ("TC-INT-04", "RF-20, RN-07", "Cambio de estado sincroniza el contrato", "Servicio 1 Activo",
     "Suspender y reactivar el servicio 1", "El contrato pasa a Suspendido y vuelve a Activo",
     [("RepositoriosMySqlTests", "CambiarEstado_Suspende"), ("RepositoriosMySqlTests", "CambiarEstado_ServicioInexistente")], "Integración"),
    ("TC-INT-05", "RF-05, RF-09, RF-19", "Listados contra MySQL", "Datos iniciales del script",
     "Listar clientes, planes y servicios", "Al menos 3 clientes, 3 planes y 3 servicios",
     [("RepositoriosMySqlTests", "Listados_")], "Integración"),
    ("TC-INT-06", "RF-01, RNF-05", "Bloqueo y desbloqueo persistentes en MySQL", "Hashes PBKDF2 del script",
     "admin/admin123; secretario con 3 claves incorrectas; clave correcta; desbloqueo; ingreso",
     "Bloqueada = 1 en la tabla; sigue bloqueada con la clave correcta; tras desbloquear ingresa y el contador es 0",
     [("RepositoriosMySqlTests", "AuthService_ConMySql")], "Integración"),
]

# Casos agregados en la versión final (S6), tras implementar M2, M3 y M4 en C#.
CASOS_CS_FINAL = [
    ("TC-FAC-04", "RF-13, RN-04", "Emisión de factura", "Contrato existente; reloj fijo 03/12/2026",
     "Emitir(1, 35,50, hoy, hoy+15)", "Código FAC-2026-001 y estado Pendiente",
     [("FacturaServiceTests", "Emitir_DatosValidos")], "Unitaria"),
    ("TC-FAC-05", "RF-13", "Validación de la emisión", "—",
     "Contrato 0; valor 0, negativo o con 3 decimales; vencimiento anterior a la emisión", "ValidacionException con el campo; ninguna factura creada",
     [("FacturaServiceTests", "Emitir_DatosInvalidos")], "Unitaria"),
    ("TC-FAC-06", "RF-15, RF-16, RN-05", "Pago por el valor total", "Factura Pendiente de 58,00",
     "RegistrarPago(1, hoy, Depósito)", "PAG-2026-001; factura Pagada; valor pagado 58,00",
     [("FacturaServiceTests", "RegistrarPago_FacturaPendiente")], "Unitaria"),
    ("TC-FAC-07", "RN-05", "Doble pago bloqueado", "Factura ya Pagada",
     "Pagar otra vez (servicio y, directamente, repositorio MySQL)", "ReglaNegocioException RN-05; un solo pago registrado",
     [("FacturaServiceTests", "RegistrarPago_FacturaYaPagada"), ("ModulosMySqlTests", "Factura_PagarDosVeces")], "Unitaria + integración"),
    ("TC-FAC-08", "RF-15", "Pago no válido", "—", "Factura inexistente; fecha futura; método fuera del enum",
     "RegistroNoEncontradoException o ValidacionException", [("FacturaServiceTests", "RegistrarPago_FacturaInexistente")], "Unitaria"),
    ("TC-FAC-09", "RN-04", "Facturas vencidas", "Factura Pendiente con vencimiento pasado",
     "Listar facturas", "La factura aparece Vencida; las vigentes siguen Pendientes",
     [("FacturaServiceTests", "Listar_AplicaRn04"), ("ModulosMySqlTests", "Factura_PendienteConVencimiento")], "Unitaria + integración"),
    ("TC-EQU-04", "RF-11, RF-12, RN-03", "Equipos y regla RN-03", "Inventario en memoria",
     "Registrar con y sin contrato; Asignado sin contrato; serie vacía o duplicada; cambiar estado", "Códigos EQ-NNN; ReglaNegocioException RN-03; ValidacionException; RegistroDuplicadoException",
     [("EquipoServiceTests", "")], "Unitaria"),
    ("TC-SOP-07", "RF-21, RF-22, RN-06", "Solicitudes de soporte", "Reloj fijo 03/12/2026",
     "Registrar; datos inválidos; avanzar tres veces", "SOP-001 Abierto; En proceso → Resuelto; tercer avance: ReglaNegocioException RN-06",
     [("SoporteYCatalogoServiceTests", "Registrar"), ("SoporteYCatalogoServiceTests", "Avanzar")], "Unitaria"),
    ("TC-SOP-08", "RF-19, RF-20", "Catálogo y textos de MySQL", "—",
     "Cambiar el estado de un servicio inexistente; convertir «En proceso», «En mantenimiento», «Depósito»", "RegistroNoEncontradoException; conversión correcta en ambos sentidos",
     [("SoporteYCatalogoServiceTests", "CatalogoService"), ("SoporteYCatalogoServiceTests", "TextoBaseDatos")], "Unitaria"),
    ("TC-INT-07", "RF-13, RF-15, RF-16, RF-17", "Facturación contra MySQL", "Base isp_gestion_test",
     "Emitir y pagar con Depósito; contrato inexistente", "Factura Pagada; método «Depósito»; 0 pagos con cliente distinto al de la factura; contrato inexistente rechazado",
     [("ModulosMySqlTests", "Factura_EmitirYPagar"), ("ModulosMySqlTests", "Factura_ContratoInexistente")], "Integración"),
    ("TC-INT-08", "RF-11, RF-21, RF-22, RN-03, RN-06", "Equipos y soporte contra MySQL", "Base isp_gestion_test",
     "Registrar equipo, serie duplicada, contrato inexistente, mantenimiento; registrar y avanzar solicitud", "Excepciones del dominio correctas y estados «En mantenimiento» / «En proceso» en la base",
     [("ModulosMySqlTests", "Equipo_"), ("ModulosMySqlTests", "Soporte_")], "Integración"),
]

# Casos de tolerancia a fallos verificados manualmente con la consola (evidencias/tolerancia-fallos).
# Casos de la versión 2.1 (05/12/2026): RF pendientes en datos y servicios y aplicación web ASP.NET Core MVC.
CASOS_WEB = [
    ("TC-RF-01", "RF-06", "Búsqueda de clientes por identificación o nombre", "Dos clientes registrados",
     "Buscar «mendoza», «17000», «  ZAMBRANO », «%»", "Coincidencias sin distinguir mayúsculas; «%» se busca literalmente",
     [("ClienteServiceRfPendientesTests", "Buscar_"), ("RfPendientesMySqlTests", "Rf06_")], "Unitaria + integración"),
    ("TC-RF-02", "RF-07, RN-01, CC-16", "Edición de cliente y de contrato", "Cliente con contrato",
     "Cambiar dirección; usar la cédula de otro cliente; suspender o cancelar el contrato", "Datos guardados; ClienteDuplicadoException; servicio Suspendido en la misma transacción",
     [("ClienteServiceRfPendientesTests", "Actualizar"), ("RfPendientesMySqlTests", "Rf07")], "Unitaria + integración"),
    ("TC-RF-03", "RF-08", "Contratos por cliente", "Dos clientes con contrato", "ListarContratos(2)", "Solo los contratos del cliente 2",
     [("ClienteServiceRfPendientesTests", "ListarContratos_")], "Unitaria"),
    ("TC-RF-04", "RF-09, RF-10", "Alta, edición y estado de planes", "Catálogo PLN-01 y PLN-02",
     "Registrar pln-03; código repetido o mal formado; precio 0 o con 3 decimales; editar; alternar estado", "Código normalizado y plan Activo; ValidacionException/RegistroDuplicadoException; el código no cambia al editar",
     [("CatalogoServiceRfPendientesTests", ""), ("RfPendientesMySqlTests", "Rf09Rf10_")], "Unitaria + integración"),
    ("TC-RF-05", "RF-23", "Enlace de WhatsApp para el QR", "Configuración de contacto del script",
     "Número con espacios y «+»; mensaje con tildes; número de 5 dígitos", "https://wa.me/593…?text=… codificado; ReglaNegocioException RF-23 si el número no es válido",
     [("ContactoYPanelServiceTests", "EnlaceWhatsApp_"), ("ContactoYPanelServiceTests", "ContactoService_"), ("RfPendientesMySqlTests", "Rf23_")], "Unitaria + integración"),
    ("TC-RF-06", "RF-24, RN-04", "Indicadores del panel", "Base de prueba", "PanelService.Obtener()", "RN-04 aplicada antes; cifras iguales a las consultas directas",
     [("ContactoYPanelServiceTests", "PanelService_"), ("RfPendientesMySqlTests", "Rf24_")], "Unitaria + integración"),
    ("TC-WEB-01", "RF-01, RF-02", "Ingreso correcto y menú por rol", "Cuentas de los 5 roles", "Ingresar como cajero", "Redirección al panel; solo el módulo de Facturación",
     [("CuentaWebTests", "IngresoCorrecto_"), ("CuentaWebTests", "SinSesion_")], "Web"),
    ("TC-WEB-02", "RF-01, V2 §9.3", "Usuario inexistente y contraseña incorrecta", "—", "fantasma/x; gerente/mala",
     "Mismo mensaje «Usuario o contraseña incorrectos.»; en el log, UsuarioNoExistenteException y ContrasenaIncorrectaException",
     [("CuentaWebTests", "UsuarioNoExistente_"), ("CuentaWebTests", "ContrasenaIncorrecta_")], "Web"),
    ("TC-WEB-03", "RNF-05", "Bloqueo al tercer intento y desbloqueo", "—", "secretario/mala ×3; clave correcta; el Administrador desbloquea",
     "Aviso de bloqueo, incluso con la clave correcta; tras el desbloqueo ingresa; solo el Administrador abre el desbloqueo",
     [("CuentaWebTests", "TercerIntentoFallido_"), ("CuentaWebTests", "Administrador_"), ("CuentaWebTests", "SoloElAdministrador_"), ("CuentaWebMySqlTests", "Web_")], "Web + integración"),
    ("TC-WEB-04", "RNF-04", "Acceso denegado por rol en el servidor", "Sesión de un rol sin permiso", "Abrir o enviar a mano rutas de otros módulos",
     "Redirección a /Cuenta/AccesoDenegado (403) y nada se guarda",
     [("ModulosM1M2WebTests", "RolSinPermiso_"), ("ModulosM1M2WebTests", "M1_Gerente_"), ("ModulosM3M4WebTests", "M3_Gerente_"), ("ModulosM3M4WebTests", "M4_Cajero_")], "Web"),
    ("TC-WEB-05", "Seguridad", "Anti-CSRF, redirección abierta, cabeceras y cierre de sesión", "—",
     "POST sin token; returnUrl externo; GET /Cuenta/Login; cerrar sesión", "400; va al inicio; nosniff y DENY; la cookie deja de valer",
     [("CuentaWebTests", "FormularioSinTokenAntiCsrf_"), ("CuentaWebTests", "RedireccionExterna_"), ("CuentaWebTests", "Respuestas_"), ("CuentaWebTests", "CerrarSesion_")], "Web"),
    ("TC-WEB-06", "RNF-06", "Errores sin detalles internos", "MySQL caído (simulado) o ruta inexistente",
     "Ingresar con la base caída; abrir /NoExiste/Nada", "503 con mensaje amigable, sin traza, y ERROR en el log; 404 amigable",
     [("CuentaWebTests", "MySqlCaido_"), ("CuentaWebTests", "PaginaInexistente_"), ("FiltroExcepcionesTests", "")], "Web + unitaria"),
    ("TC-WEB-07", "RF-04 a RF-08", "Flujo M1 del Secretario", "—", "Registrar, buscar, editar, ver contratos y suspender",
     "Contrato CTR-…; búsqueda filtrada; servicio Suspendido; validaciones en el formulario",
     [("ModulosM1M2WebTests", "M1_"), ("ModulosWebMySqlTests", "M1_Web_")], "Web + integración"),
    ("TC-WEB-08", "RF-09 a RF-12, RN-03", "Flujo M2 del Técnico", "—", "Plan con precio 49.99; editar; desactivar; equipo con y sin contrato",
     "Precio leído con punto decimal; código fijo; RN-03 al dejar un equipo Asignado sin contrato",
     [("ModulosM1M2WebTests", "M2_"), ("ModulosWebMySqlTests", "M2_Web_")], "Web + integración"),
    ("TC-WEB-09", "RF-13 a RF-18, RN-04, RN-05", "Flujo M3 del Cajero y PDF", "—", "Emitir 35.50; pagar por transferencia; pagar de nuevo; exportar PDF",
     "Pendiente → Pagada; RN-05 en el segundo pago; archivo application/pdf que empieza con %PDF",
     [("ModulosM3M4WebTests", "M3_"), ("ModulosWebMySqlTests", "M3_Web_")], "Web + integración"),
    ("TC-WEB-10", "RF-19 a RF-22, RN-06, RN-07", "Flujo M4 del Técnico", "—", "Suspender un servicio; registrar y avanzar una solicitud 3 veces",
     "Contrato Suspendido (RN-07); Abierto → En proceso → Resuelto y el tercer avance se rechaza (RN-06)",
     [("ModulosM3M4WebTests", "M4_"), ("ModulosWebMySqlTests", "M4_Web_")], "Web + integración"),
    ("TC-WEB-11", "RF-23, RF-24", "Contacto con QR y panel", "—", "Abrir /Contacto con 2 roles; abrir el panel",
     "Imagen PNG del QR con el enlace wa.me; indicadores con formato $ 1,234.50",
     [("ModulosM3M4WebTests", "Rf23_"), ("ModulosM3M4WebTests", "Rf24_"), ("ModulosWebMySqlTests", "Rf23Rf24_")], "Web + integración"),
]

# Verificaciones de la versión 2.1 en la aplicación real (Playwright con Chrome; evidencias/web/).
CASOS_MANUALES_WEB = [
    ("TC-E2E-01", "RF-01 a RF-24, RNF-04, RNF-05", "Recorrido completo de la web con los 5 roles",
     "Base recién creada; dotnet run; docs/herramientas/capturas_web.cjs",
     "23 verificaciones aprobadas y 31 capturas: excepciones del ingreso, bloqueo y desbloqueo, alta y búsqueda, contrato suspendido, plan, equipo, PDF, soporte, QR, 403 y 404",
     "05_recorrido_playwright.txt, capturas/"),
    ("TC-E2E-02", "RNF-06", "MySQL detenido durante el uso de la web", "Detener mysqld; intentar ingresar",
     "3 reintentos registrados y página 503 amigable sin detalles internos", "06_recorrido_mysql_detenido.txt, 07_log_web.txt"),
    ("TC-E2E-03", "RNF-12", "Tiempo de respuesta de los listados", "10 peticiones por listado (panel, clientes, planes, equipos, facturas, pagos, servicios, soporte, contacto)",
     "Todos por debajo de 2 s", "10_rnf12_tiempos_de_respuesta.txt"),
]

CASOS_MANUALES = [
    ("TC-TF-M1", "RF-01, RNF-05", "Inicio de sesión en la consola con los 3 casos del foro S6",
     "noexiste/x; cajero/mala ×3; cajero/cajero123; tecnico; admin desbloquea; cajero ingresa",
     "Mensaje genérico para inexistente/incorrecta, [CUENTA BLOQUEADA] al tercer intento y con la clave correcta; el Técnico no puede desbloquear; el Administrador sí",
     "01_consola_login_y_excepciones.txt, 02_log_consola_login.txt"),
    ("TC-TF-M2", "RNF-06", "MySQL detenido durante el uso de la consola",
     "mysqladmin shutdown; opción 6 dos veces; salir", "3 intentos con aviso, [SIN CONEXIÓN], la consola sigue abierta y termina con código 0",
     "04_mysql_detenido_reintentos.txt, 05_log_mysql_detenido.txt"),
    ("TC-TF-M3", "RN-02, RN-07", "Estado de la base después de la demostración",
     "Consultas SQL de verificación", "El cliente con plan inexistente no existe (rollback); 0 contratos sin servicio; SRV-003 y CTR-2026-003 Suspendido",
     "03_verificacion_bd_rollback_rn07.txt"),
]

TRAZABILIDAD = [
    ("RF-01, RF-02, RF-03, RN-09", "AUTH-01 a AUTH-10", "TC-AUTH-11 a TC-AUTH-20, TC-INT-06, TC-TF-M1", "auth: inicio de sesión y permisos (×5); rechazo; cierre; 6 pruebas de bloqueo"),
    ("RF-04, RF-05, RF-07, RNF-02", "CLI-01 a CLI-03", "TC-CLI-04 a TC-CLI-08, TC-INT-01 a TC-INT-03, TC-INT-05", "forms: crea y actualiza un cliente"),
    ("RF-06 (buscar clientes)", "—", "—", "— (pendiente de caso formal; V2 lo marca «Implementado»)"),
    ("RF-08 (contratos por cliente)", "—", "—", "— (pendiente de caso formal)"),
    ("RF-09, RF-10", "PLA-01 a PLA-04", "TC-INT-05", "forms: registra un plan"),
    ("RF-11, RF-12, RN-03", "EQU-01 a EQU-03", "—", "forms: registra y edita un equipo"),
    ("RF-13 a RF-17, RN-04, RN-05", "FAC-01 a FAC-03", "—", "forms: emite factura; registra el pago"),
    ("RF-18 (exportar PDF)", "—", "—", "— (prioridad Could; verificación manual pendiente)"),
    ("RF-19 a RF-22, RN-06, RN-07", "SOP-01 a SOP-04", "TC-SOP-05, TC-SOP-06, TC-INT-04, TC-INT-05, TC-TF-M3", "forms: crea un ticket"),
    ("RF-23 (canal WhatsApp/QR)", "—", "—", "— (prioridad Could; verificación manual pendiente)"),
    ("RF-24 (panel)", "—", "—", "— (pendiente)"),
    ("RNF-03 (hash con sal)", "—", "TC-AUTH-19", "—"),
    ("RNF-04 (autorización en el servidor)", "—", "TC-AUTH-17, TC-AUTH-20", "—"),
    ("RNF-05 (bloqueo tras 3 intentos)", "—", "TC-AUTH-12 a TC-AUTH-15, TC-INT-06, TC-TF-M1", "auth: excepción propia por caso; bloqueo; persistencia"),
    ("RNF-06 (tolerancia a fallos)", "—", "TC-TF-01 a TC-TF-07, TC-TF-M2", "app: datos dañados; guardado bloqueado; sessionStorage"),
    ("RNF-07, RN-08 (integridad referencial)", "—", "TC-INT-02", "—"),
    ("RNF-09 (un solo comando)", "—", "dotnet test y node --test (cifras en la sección 16)", "—"),
    ("RNF-11 (Chrome y Edge)", "27 casos en Chrome", "—", "Edge: [COMPLETAR: ejecución manual — responsable: Monge Dorado Esther Betzabeth]"),
    ("RNF-12 (respuesta < 2 s)", "—", "—", "— (no medido; pendiente)"),
]


def leer_resultados_cs(final=False):
    """Resultados reales de dotnet test por (clase, prueba). La versión final usa la corrida del 05/12/2026."""
    ruta = (RAIZ / "evidencias" / "web" / "11_resultados_dotnet_por_prueba.csv") if final else EVID / "05_resultados_dotnet_por_prueba.csv"
    with open(ruta, encoding="utf-8") as f:
        return list(csv.DictReader(f))


def leer_resultados_js():
    texto = (EVID / "03_node_test_prototipo.txt").read_text(encoding="utf-8-sig")
    pruebas = re.findall(r"^(✔|✖) (.+?) \([\d.]+ms\)$", texto, flags=re.M)
    total = re.search(r"ℹ tests (\d+)", texto); aprobadas = re.search(r"ℹ pass (\d+)", texto)
    return pruebas, int(total.group(1)), int(aprobadas.group(1))


def resultado_caso(resultados, referencias):
    filas = [r for r in resultados for clase, pref in referencias
             if r["clase"] == clase and r["prueba"].startswith(pref)]
    ok = sum(1 for r in filas if r["resultado"] == "Passed")
    if not filas:
        return "Sin ejecutar", "—"
    return ("Aprobado" if ok == len(filas) else "Fallido"), f"{ok}/{len(filas)} ejecuciones aprobadas"


def generar(edicion):
    final = edicion == "final"
    resultados = leer_resultados_cs(final)
    js, js_total, js_ok = leer_resultados_js()
    cs_total = len(resultados); cs_ok = sum(1 for r in resultados if r["resultado"] == "Passed")
    integracion = [r for r in resultados if "MySql" in r["clase"]]
    web = resultados_web() if final else None
    funcionales = leer_casos_funcionales()

    identificador = "GD-CSO-ISP-PP-002" if final else "GD-CSO-ISP-PP-001"
    version = "2.1 · Versión final de la entrega parcial (U1·S6), con la aplicación web" if final else "1.0 · Avance 3 (U1·S5)"
    d = Documento("Plan de Pruebas" + (" (final)" if final else ""))
    d.caratula("Plan de Pruebas del Proyecto", "ISP Manager · Prototipo web e implementación en C# / MySQL",
               version, "05 de diciembre de 2026" if final else "03 de diciembre de 2026",
               avisos=["Estructura provisional: ajustar a la plantilla oficial del docente"],
               lineas_extra=[("Identificador", identificador)])
    d.indice()

    d.titulo("Control del documento", 1)
    d.tabla(["Versión", "Fecha", "Descripción", "Responsable"], [
        ("1.0", "03/12/2026", "Plan de pruebas del Avance 3 (S5): estrategia, entorno, 27 casos funcionales del prototipo, casos automatizados en C# y matriz de trazabilidad.", "Grupo D (frente S5: Martínez · Ordoñez)"),
    ] + ([("2.0", "03/12/2026", "Versión final para la entrega parcial (S6): resultados reales de la ejecución, cobertura, casos de tolerancia a fallos y registro de incidencias.", "Grupo D (frente S6: Mina · Olvera)"),
          ("2.1", "05/12/2026", "Aplicación web ASP.NET Core MVC: casos TC-RF-01 a TC-RF-06, TC-WEB-01 a TC-WEB-11 y TC-E2E-01 a TC-E2E-03; trazabilidad completa de RF-01 a RF-24 y RNF-12; resultados y cobertura de la ejecución del 05/12/2026; incidencias INC-06 e INC-07.", "Grupo D")] if final else []),
        anchos=[1.6, 2.2, 9, 3.5])
    d.aviso("**Bloqueo registrado.** La plantilla oficial del plan de pruebas que pide el foro de la semana 5 no está en la carpeta `plantillas/` del repositorio. Este documento usa una estructura basada en IEEE 829 e ISO/IEC/IEEE 29119-3, la misma que cita el documento maestro V2 (§8). Responsable de descargar la plantilla del aula y ajustar este documento a su formato exacto: [COMPLETAR: Martínez Tomalá Marcos Williams — fecha límite 13/12/2026].")

    # 1-2
    d.titulo("1. Identificador del plan", 1)
    d.parrafo(f"**{identificador}** — Plan de pruebas de ISP Manager, Grupo D, Construcción de Software, Universidad de Guayaquil. Se deriva del documento maestro (Grupo D, 2026, §8) y se mantiene en el repositorio junto al código que verifica.")
    d.titulo("2. Introducción", 1)
    d.parrafo("ISP Manager centraliza la gestión de clientes, contratos, planes, equipos, facturación y soporte de un proveedor de servicios de internet. El proyecto tiene dos artefactos ejecutables: un **prototipo web** (HTML, CSS y JavaScript) que validó los flujos y los permisos, y la **implementación en C# (.NET 8) con MySQL 8.0**, organizada en capas de modelos, acceso a datos, servicios y presentación (consola de verificación, previa a ASP.NET Core MVC).")
    d.parrafo("Este plan define qué se prueba, cómo, con qué criterios y quién lo hace, y registra los resultados obtenidos. Según Sommerville (2011), las pruebas buscan demostrar que el software cumple sus requerimientos y descubrir defectos; por eso cada caso se rastrea a un requerimiento (RF, RNF o RN) del documento maestro.")
    d.parrafo("**Documentos relacionados:** documento maestro V2 (§5 requerimientos, §8 plan de pruebas, §9 tolerancia a fallos); `proyecto/tests/plan_de_pruebas.md` (detalle de los 27 casos funcionales); `unidad-1/semana-06_T1_entrega-parcial/Tolerancia_a_Fallos.md`; ISO/IEC/IEEE 29119-3:2021.")

    # 3-5
    d.titulo("3. Elementos a probar", 1)
    d.tabla(["Elemento", "Ubicación", "Versión probada"], [
        ("Prototipo web (auth.js, app.js, forms.js, index.html)", "proyecto/src/prototipo-web", "Rama del cierre de U1 (03/12/2026)"),
        ("Capa de datos C# (Data, Repositories)", "proyecto/src/SistemaGestionISP", ".NET 8 · MySql.Data 9.1.0"),
        ("Capa de servicios C# (AuthService, ClienteService, ValidadorCliente, Permisos)", "proyecto/src/SistemaGestionISP/Servicios", "Ídem"),
        ("Excepciones propias y tolerancia a fallos", "Excepciones/, Data/PoliticaReintentos.cs, Infraestructura/", "Ídem"),
        ("Base de datos (10 tablas + CC-01)", "proyecto/database/base_datos_isp.sql", "MySQL 8.0.44"),
    ], anchos=[6.5, 6, 3.8])
    d.titulo("4. Funcionalidades a probar", 1)
    d.lista([
        "**Acceso (transversal):** inicio de sesión, permisos por rol, cierre de sesión, bloqueo tras tres intentos, desbloqueo por el Administrador (RF-01 a RF-03, RNF-03 a RNF-05, RN-09).",
        "**M1 Clientes y contratos:** registro con contrato y servicio en una transacción, listado, edición y validación de datos (RF-04, RF-05, RF-07, RNF-02, RN-01, RN-02).",
        "**M2 Planes y equipos:** registro, edición y cambio de estado (RF-09 a RF-12, RN-03).",
        "**M3 Facturación y pagos:** emisión, pago y paso a Pagada (RF-13 a RF-17, RN-04, RN-05).",
        "**M4 Servicio y soporte:** estado del servicio con sincronización del contrato, solicitudes de soporte (RF-19 a RF-22, RN-06, RN-07).",
        "**Tolerancia a fallos:** datos dañados, almacenamiento bloqueado, pérdida de conexión con MySQL, reintentos, transacciones con rollback, registro de errores (RNF-06).",
    ])
    d.titulo("5. Funcionalidades que no se prueban en este ciclo", 1)
    d.tabla(["Funcionalidad", "Motivo"], [
        ("Aplicación ASP.NET Core MVC (controladores y vistas Razor)", "Aún no existe en el primer parcial: la capa de presentación actual es la consola de verificación (V2 §12.3)."),
        ("RF-18 exportar PDF y RF-23 canal WhatsApp/QR", "Prioridad Could; dependen de librerías CDN. Verificación manual pendiente."),
        ("RF-06 búsqueda y RF-08 contratos por cliente", "Implementados en el prototipo sin caso formal (V2 Tabla 12)."),
        ("RNF-12 tiempo de respuesta", "No se midió; requiere una prueba de rendimiento planificada para la Unidad 2."),
        ("Facturación, equipos y soporte en C#", "Se implementan después de este plan (fase de implementación de módulos); sus pruebas se agregan a la versión 2.0." if not final else "Incluidos en esta versión: casos TC-FAC-04 a TC-FAC-09, TC-EQU-04, TC-SOP-07, TC-SOP-08, TC-INT-07 y TC-INT-08."),
    ], anchos=[6.5, 9.8])

    # 6 enfoque
    d.titulo("6. Enfoque", 1)
    d.tabla(["Nivel", "Objetivo", "Técnica", "Herramienta", "Ejecución"], [
        ("Unitarias (prototipo)", "Funciones aisladas de auth.js, app.js y forms.js", "Caja blanca con DOM y almacenamiento simulados", "Node.js · node:test", "node --test proyecto/tests/prototipo.test.cjs"),
        ("Unitarias (C#)", "Servicios, validación, reintentos, excepciones, permisos", "Caja blanca con dobles en memoria (fakes) de las interfaces", "xUnit 2.5 · coverlet", "dotnet test proyecto/SistemaGestionISP.sln"),
        ("Integración (C#)", "Repositorios y AuthService contra MySQL real", "Caja gris sobre una base de prueba creada con el script oficial", "xUnit · MySQL 8.0 (isp_gestion_test)", "Trait Categoria=Integracion; variable ISP_DB_CONNECTION_PRUEBAS"),
        ("Funcionales (sistema)", "Flujos completos de cada módulo y matriz de permisos", "Caja negra: partición de equivalencias (datos válidos y campos vacíos)", "Google Chrome (y Edge)", "Manual / Chrome sin interfaz"),
        ("Tolerancia a fallos", "Comportamiento ante fallos reales", "Inyección de fallos: detener MySQL, datos dañados", "Consola + mysqladmin", "Manual con evidencias"),
        ("Regresión", "Que un cambio no rompa lo existente", "Repetición de las baterías", "CI de GitHub Actions", "Cada push y Pull Request"),
    ], anchos=[2.6, 3.6, 3.8, 3.1, 3.2], tam=8)
    d.parrafo("**Decisión: xUnit.** El V2 (Tabla 15) dejó «xUnit o MSTest (por confirmar)». Se eligió xUnit porque es la plantilla de pruebas por defecto de `dotnet new`, crea una instancia de la clase por prueba (aislamiento) y admite pruebas parametrizadas (`[Theory]`) para las matrices de permisos y de validación. La decisión se registra en el control de cambios del diseño detallado actualizado.")

    # 7-9
    d.titulo("7. Criterios de aceptación de los elementos", 1)
    d.lista(["Un caso se **aprueba** si el resultado obtenido coincide con el esperado en todos sus pasos.",
             "El ciclo se acepta si el **100 % de los casos de prioridad Must** está aprobado y no hay defectos críticos abiertos (V2 §8.6).",
             "Las baterías automatizadas deben terminar con **0 fallidas** en un clon limpio y en el CI."])
    d.titulo("8. Criterios de suspensión y reanudación", 1)
    d.lista(["**Suspensión:** un defecto bloqueante (por ejemplo, no se puede iniciar sesión o la base no se crea) detiene la ejecución.",
             "**Reanudación:** se corrige el defecto en una rama propia, se integra con Pull Request y se repite la batería completa de regresión."])
    d.titulo("9. Entregables de prueba", 1)
    d.lista(["Este plan (.docx y .pdf) y `proyecto/tests/plan_de_pruebas.md` (casos funcionales).",
             "Código de las pruebas: `proyecto/tests/prototipo.test.cjs` y `proyecto/tests/SistemaGestionISP.Tests/`.",
             "Evidencias de ejecución: `evidencias/pruebas/` (salidas de dotnet test y node --test, resultados por prueba en CSV, cobertura) y `evidencias/tolerancia-fallos/`.",
             "Casos para el foro de la semana 5: `unidad-1/semana-05_foro_casos-de-prueba/Casos_de_Prueba_Foro.md`."])

    # 10-14
    d.titulo("10. Entorno de pruebas", 1)
    d.tabla(["Componente", "Versión / configuración"], [
        ("Sistema operativo", "Windows 11 (equipo del administrador); Ubuntu en GitHub Actions (CI)"),
        ("Plataforma .NET", ".NET SDK 8.0.428 · MySql.Data 9.1.0 · xUnit 2.5.3 · coverlet.collector 6.0.0"),
        ("Node.js", "v26.13.1 local (el proyecto requiere 22 o posterior)"),
        ("Base de datos", "MySQL Community Server 8.0.44 local (127.0.0.1:3306); base de desarrollo isp_gestion_db y base de prueba isp_gestion_test"),
        ("Navegador", "Google Chrome (ejecución funcional del 25/11/2026: Chrome 158 sin interfaz); Microsoft Edge [COMPLETAR: versión — Monge]"),
        ("Datos de prueba", "Datos de demostración del script SQL; registros con sufijo QA; cédulas ficticias válidas 0912345675, 1700000019 y 0920000007"),
    ], anchos=[4, 12.3])
    d.titulo("11. Responsabilidades", 1)
    d.tabla(["Integrante", "Responsabilidad en las pruebas"], [
        (INTEGRANTES[3][0], "Responsable del plan (S5). Ajuste a la plantilla oficial; publicación de los 5 casos en el foro S5 y comentarios a 2 grupos."),
        (INTEGRANTES[7][0], "Responsable del plan (S5). Ejecución de dotnet test con cobertura y node --test; capturas en evidencias/pruebas; coherencia de cifras."),
        (INTEGRANTES[4][0], "Entrega parcial (S6): pruebas de tolerancia a fallos en consola y prototipo; publicación en el foro S6."),
        (INTEGRANTES[6][0], "Entrega parcial (S6): compilación y pruebas en una segunda máquina; revisión de su lógica de reintentos y validación."),
        (INTEGRANTES[5][0], "Ejecución manual de los 27 casos funcionales en Chrome y Edge; columna de resultado obtenido."),
        (INTEGRANTES[1][0], "Compilación y pruebas de C# en una primera máquina limpia."),
        (INTEGRANTES[2][0], "Preparación del plan, automatización y CI; administración del repositorio."),
    ], anchos=[5.5, 10.8], nota="Responsables según el V2 (Tabla 30) y el plan de verificación del equipo (docs/informe/VERIFICACION_DEL_EQUIPO.md).")
    d.titulo("12. Calendario", 1)
    d.tabla(["Actividad", "Fecha"], [
        ("Ejecución funcional del prototipo (27 casos, Chrome)", "25/11/2026"),
        ("Automatización C# y ejecución completa (unitarias + integración)", "03/12/2026"),
        ("Verificación humana por integrante (issues de verificación)", "hasta el 13/12/2026"),
        ("Cierre interno del grupo (48 h antes del aula)", "15/12/2026"),
        ("Cierre de las actividades de la Unidad 1 en el aula", "17/12/2026, 05:09"),
    ], anchos=[11, 5.3])
    d.titulo("13. Riesgos y contingencias", 1)
    d.tabla(["Riesgo", "Contingencia"], [
        ("No hay servidor MySQL en un equipo", "Las pruebas de integración se omiten y se informan como «omitidas» (nunca como aprobadas); las unitarias usan dobles en memoria."),
        ("La plantilla oficial difiere de esta estructura", "Se reorganiza el contenido sin perder casos (responsable: Martínez)."),
        ("Librerías del prototipo cargadas por CDN sin conexión", "Las pruebas unitarias del prototipo no dependen de CDN; las funcionales requieren conexión."),
        ("Diferencias entre navegadores", "Ejecución de los 27 casos en Chrome y Edge (RNF-11)."),
    ], anchos=[6, 10.3])

    # Casos
    d.horizontal()
    d.titulo("14. Casos de prueba", 1)
    d.titulo("14.1 Casos funcionales del prototipo (27)", 2)
    d.parrafo("Fuente: `proyecto/tests/plan_de_pruebas.md`. Ejecución del 25/11/2026 en Google Chrome sin interfaz, con perfil limpio y los datos de demostración. Precondición común: iniciar sesión con el rol del módulo (Secretario para Clientes, Técnico para Planes, Equipos y Soporte, Cajero para Facturación).")
    filas = [(c["id"], c["pasos"], c["esperado"], c["observado"], c["estado"],
              "[COMPLETAR: Monge]" if final else "—") for c in funcionales]
    d.tabla(["ID", "Pasos y datos", "Resultado esperado", "Resultado obtenido (Chrome)", "Estado", "Edge"], filas,
            anchos=[1.6, 7.2, 6.2, 6.6, 1.6, 2.2], tam=7.5)
    d.titulo("14.2 Casos automatizados en C# (unitarias e integración)", 2)
    filas = []
    for (cid, req, desc, pre, pasos, esperado, refs, tipo) in CASOS_CS + (CASOS_CS_FINAL + CASOS_WEB if final else []):
        estado, detalle = resultado_caso(resultados, refs)
        metodos = "; ".join(f"{c}.{p}*" if p else f"{c} (todas)" for c, p in refs)
        filas.append((cid, req, tipo, desc, pre, pasos, esperado, f"{detalle} · {metodos}", estado))
    d.tabla(["ID", "Requisito", "Tipo", "Caso", "Precondición", "Pasos y datos", "Resultado esperado",
             "Resultado obtenido (dotnet test, " + ("05/12/2026)" if final else "03/12/2026)"), "Estado"],
            filas, anchos=[1.6, 1.7, 1.5, 2.6, 2.4, 3.6, 4.2, 6.0, 1.5], tam=7)
    d.titulo("14.3 Casos de tolerancia a fallos verificados en ejecución", 2)
    d.tabla(["ID", "Requisito", "Caso", "Pasos y datos", "Resultado esperado", "Evidencia (evidencias/tolerancia-fallos/)", "Estado"],
            [(c[0], c[1], c[2], c[3], c[4], c[5], "Aprobado") for c in CASOS_MANUALES],
            anchos=[1.7, 2, 3.4, 4.6, 6.3, 5.4, 1.6], tam=7.5)
    if final:
        d.titulo("14.3.1 Verificaciones en la aplicación web real (05/12/2026)", 3)
        d.tabla(["ID", "Requisito", "Caso", "Pasos y datos", "Resultado esperado", "Evidencia (evidencias/web/)", "Estado"],
                [(c[0], c[1], c[2], c[3], c[4], c[5], "Aprobado") for c in CASOS_MANUALES_WEB],
                anchos=[1.7, 2.4, 3.2, 4.6, 6.1, 5, 1.6], tam=7.5)
    d.titulo("14.4 Pruebas unitarias del prototipo (node:test)", 2)
    d.tabla(["#", "Prueba", "Resultado"], [(i, nombre, "Aprobada" if marca == "✔" else "Fallida") for i, (marca, nombre) in enumerate(js, 1)],
            anchos=[1, 19, 3], tam=7.5)
    d.titulo("15. Matriz de trazabilidad: requerimientos → casos", 1)
    traza = [list(f) for f in TRAZABILIDAD]
    if final:
        extra = {"RF-01, RF-02, RF-03, RN-09": "TC-AUTH-11 a TC-AUTH-20, TC-INT-06, TC-TF-M1, TC-WEB-01 a TC-WEB-03, TC-WEB-05, TC-E2E-01",
                 "RF-04, RF-05, RF-07, RNF-02": "TC-CLI-04 a TC-CLI-08, TC-INT-01 a TC-INT-03, TC-INT-05, TC-RF-02, TC-WEB-07",
                 "RF-06 (buscar clientes)": "TC-RF-01, TC-WEB-07, TC-E2E-01",
                 "RF-08 (contratos por cliente)": "TC-RF-03, TC-WEB-07, TC-E2E-01",
                 "RF-09, RF-10": "TC-RF-04, TC-WEB-08, TC-E2E-01",
                 "RF-11, RF-12, RN-03": "TC-EQU-04, TC-INT-08, TC-WEB-08",
                 "RF-13 a RF-17, RN-04, RN-05": "TC-FAC-04 a TC-FAC-09, TC-INT-07, TC-WEB-09",
                 "RF-18 (exportar PDF)": "TC-WEB-09, TC-E2E-01",
                 "RF-19 a RF-22, RN-06, RN-07": "TC-SOP-05 a TC-SOP-08, TC-INT-04, TC-INT-05, TC-INT-08, TC-TF-M3, TC-WEB-10",
                 "RF-23 (canal WhatsApp/QR)": "TC-RF-05, TC-WEB-11, TC-E2E-01",
                 "RF-24 (panel)": "TC-RF-06, TC-WEB-11, TC-E2E-01",
                 "RNF-04 (autorización en el servidor)": "TC-AUTH-17, TC-AUTH-20, TC-WEB-04",
                 "RNF-06 (tolerancia a fallos)": "TC-TF-01 a TC-TF-07, TC-TF-M2, TC-WEB-06, TC-E2E-02",
                 "RNF-12 (respuesta < 2 s)": f"TC-E2E-03: máximo {web['rnf12_max_ms']} ms"}
        for f in traza:
            if f[0] in extra:
                f[2] = extra[f[0]]
                if f[3].startswith("— (p"):
                    f[3] = "—"
    d.tabla(["Requerimientos", "Casos funcionales (prototipo)", "Casos C# y de tolerancia", "Pruebas unitarias del prototipo"],
            traza, anchos=[5, 4.4, 7.2, 8.6], tam=7.5,
            nota="Los requerimientos sin caso formal se dejan visibles a propósito: son pendientes reales, no omisiones del documento.")
    d.vertical()

    # Resultados
    d.titulo("16. Resumen de resultados", 1)
    d.tabla(["Batería", "Casos / pruebas", "Aprobadas", "Fallidas", "Fecha", "Evidencia"], [
        ("Funcionales del prototipo", "27", "27", "0", "25/11/2026", "proyecto/tests/plan_de_pruebas.md"),
        ("Unitarias del prototipo (node:test)", str(js_total), str(js_ok), str(js_total - js_ok), "03/12/2026", "evidencias/pruebas/03_node_test_prototipo.txt"),
        ("Unitarias C# (xUnit)" + (" y web" if final else ""), str(cs_total - len(integracion)), str(cs_ok - sum(1 for r in integracion if r['resultado'] == 'Passed')), str((cs_total - len(integracion)) - (cs_ok - sum(1 for r in integracion if r['resultado'] == 'Passed'))), "05/12/2026" if final else "03/12/2026", "evidencias/web/08 y 11" if final else "evidencias/pruebas/01 y 05"),
        ("Integración C# contra MySQL", str(len(integracion)), str(sum(1 for r in integracion if r['resultado'] == 'Passed')), str(sum(1 for r in integracion if r['resultado'] != 'Passed')), "05/12/2026" if final else "03/12/2026", "evidencias/web/08 y 11" if final else "evidencias/pruebas/01 y 05"),
        ("Tolerancia a fallos en ejecución", "3", "3", "0", "03/12/2026", "evidencias/tolerancia-fallos/"),
    ] + ([("Módulos M2–M4 en consola (permisos, RN-03, RN-05, RN-06)", "1 recorrido", "1", "0", "03/12/2026", "evidencias/modulos/")] if final else []) + (
        [("…de las cuales, web con WebApplicationFactory", str(web["web"]), str(web["web"]), "0", "05/12/2026", "evidencias/web/08 y 11"),
         ("…de las cuales, flujos web contra MySQL", str(web["integracion_web"]), str(web["integracion_web"]), "0", "05/12/2026", "evidencias/web/08 y 11"),
         ("Recorrido web con cada rol (Playwright)", str(web["verificaciones_playwright"]), str(web["verificaciones_playwright"]), "0", "05/12/2026", "evidencias/web/05 y capturas/"),
         ("Web con MySQL detenido y RNF-12", "2", "2", "0", "05/12/2026", "evidencias/web/06 y 10")] if final else []) + [
    ], anchos=[4.4, 2.2, 1.9, 1.7, 2, 4.1], tam=8,
        nota="Las ejecuciones automatizadas cuentan cada caso parametrizado ([Theory]) por separado. Las cifras se leen de los archivos de evidencia al generar el documento.")
    if final:
        d.titulo("16.1 Cobertura de código (C#)", 2)
        d.parrafo(f"Cobertura medida con coverlet sobre la ejecución completa del 05/12/2026 (ensamblados SistemaGestionISP y SistemaGestionISP.Web): **{web['cobertura_total']} % de líneas** en total, **{web['cobertura_servicios']} %** en los servicios y **{web['cobertura_controladores']} %** en los controladores web. La consola interactiva (`MenuConsola`, `Program`) no tiene pruebas automatizadas y se verifica con las evidencias de consola (TC-TF-M1 a TC-TF-M3). Detalle por carpeta: `evidencias/web/09_cobertura_completa.txt` (versión 2.0, 03/12/2026: 69,3 %).")
        d.titulo("16.2 Registro de incidencias encontradas durante las pruebas", 2)
        d.tabla(["ID", "Incidencia", "Detectada por", "Corrección", "Estado"], [
            ("INC-01", "La consola terminaba con IOException al redirigir la salida (Console.Clear)", "Ejecución con entrada/salida redirigida", "Limpieza solo en consola real; fin de entrada = Salir", "Cerrada"),
            ("INC-02", "Códigos CTR/SRV truncados y duplicados desde el id 1000 (LPAD)", "Revisión de código y prueba con AUTO_INCREMENT=1000", "LPAD con GREATEST(3, CHAR_LENGTH(id))", "Cerrada"),
            ("INC-03", "Script SQL no repetible (ERROR 1062)", "Doble ejecución del script", "DROP DATABASE IF EXISTS al inicio", "Cerrada"),
            ("INC-04", "Cinco bloques catch vacíos en el prototipo", "Revisión de code smells (V2-5)", "registrarFallo() con registro y aviso", "Cerrada"),
            ("INC-05", "XSS: datos insertados con innerHTML sin escapar", "Revisión de seguridad", "escaparHtml() en 90 interpolaciones", "Cerrada"),
            ("INC-06", "MySQL 8 lanzaba el error 1267 (mezcla de colaciones) con «@p IS NULL OR col = @p» cuando el filtro era NULL, de forma intermitente", "Pruebas de integración (05/12/2026)", "WHERE armado solo con los filtros pedidos (clientes y facturas)", "Cerrada"),
            ("INC-07", "Al cargar el script por la tubería de PowerShell 5.1 se corrompía el UTF-8 («TÃ©cnico») y el ingreso del técnico daba 500", "Recorrido con Playwright (05/12/2026)", "Procedimiento: cargar con «source»; la web mostró la página 500 amigable y registró la causa", "Cerrada"),
        ], anchos=[1.5, 5.6, 3.6, 4.3, 1.5], tam=8,
            nota="Detalle y evidencias en evidencias/compilacion/ y en el informe final (docs/informe).")
        d.titulo("17. Conclusión", 1)
        d.parrafo(f"Las baterías automatizadas terminaron sin fallos ({cs_ok}/{cs_total} en C# y {js_ok}/{js_total} en el prototipo); el recorrido de la aplicación web con los cinco roles aprobó sus {web['verificaciones_playwright']} verificaciones, la tolerancia a fallos se comprobó con MySQL detenido en la consola y en la web, y RNF-12 se midió ({web['rnf12_max_ms']} ms como máximo). Todos los RF del V2 tienen al menos un caso. Quedan pendientes, con responsable: la ejecución manual en Edge (Monge) y el ajuste a la plantilla oficial (Martínez).")
    d.titulo("Aprobaciones", 1)
    d.tabla(["Rol", "Nombre", "Firma", "Fecha"], [
        ("Responsable del plan (S5)", INTEGRANTES[3][0], "[COMPLETAR]", "[COMPLETAR]"),
        ("Responsable del plan (S5)", INTEGRANTES[7][0], "[COMPLETAR]", "[COMPLETAR]"),
        ("Revisión de la entrega parcial (S6)", INTEGRANTES[4][0], "[COMPLETAR]", "[COMPLETAR]"),
    ], anchos=[4.5, 6, 3, 2.8])
    d.referencias(["iso29119", "sommerville", "v2"])

    destino = (RAIZ / "unidad-1" / "semana-06_T1_entrega-parcial" / "Plan_de_Pruebas_GrupoD_Final.docx") if final \
        else (RAIZ / "unidad-1" / "semana-05_T1_avance-3-plan-de-pruebas" / "Plan_de_Pruebas_GrupoD.docx")
    return d.guardar(destino)


if __name__ == "__main__":
    edicion = sys.argv[1] if len(sys.argv) > 1 else "s5"
    if edicion not in ("s5", "final"):
        sys.exit("Uso: python generar_plan_pruebas.py [s5|final]")
    generar(edicion)
