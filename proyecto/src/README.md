# Código fuente

Código único del proyecto, que crece semana a semana. Todo va **comentado** (requisito de cada entrega): cabecera de propósito en cada archivo y documentación XML en cada miembro público. El compilador avisa si falta (`GenerateDocumentationFile`). El estado del código en cada entrega se guarda con un *tag* de Git. La base de datos está en [`../database`](../database) (un solo script para todos los componentes). La solución está en [`../SistemaGestionISP.sln`](../SistemaGestionISP.sln).

```
src/
├── prototipo-web/                  PROTOTIPO FUNCIONAL (Avance 1), terminado y probado
│   ├── index.html                  Pantallas de los 4 módulos, ingreso, ventana modal y aviso
│   └── js/
│       ├── app.js                  Estado, datos, vistas, exportación; escaparHtml() y registrarFallo()
│       ├── forms.js                Ventana modal y formularios de alta y edición
│       └── auth.js                 Ingreso con errores propios, bloqueo tras 3 intentos y permisos por rol
├── SistemaGestionISP/              IMPLEMENTACIÓN en C# (.NET 8): negocio y datos, y consola de verificación
│   ├── Program.cs                  Raíz de composición de la consola y último nivel de captura; --generar-hash
│   ├── Consola/                    MenuConsola (17 opciones, captura por niveles) y EntradaConsola
│   ├── Servicios/                  AuthService, ClienteService, CatalogoService, FacturaService, EquipoService,
│   │                               SoporteService, ContactoService, PanelService, Permisos, ValidadorCliente,
│   │                               IVerificadorClave → VerificadorClavePbkdf2
│   ├── Repositories/               Interfaces I*Repositorio (IConsultaFacturas e IRegistroFacturas
│   │                               segregadas) y sus implementaciones *RepositorioMySql
│   ├── Data/                       IConexionBD, ConexionBD (ISP_DB_CONNECTION), PoliticaReintentos,
│   │                               AyudanteSql, FormatoCodigo
│   ├── Models/                     Entidades, vistas de lectura y enums (EstadoFactura, EstadoTicket…)
│   ├── Excepciones/                IspException y 11 excepciones del dominio (una por archivo)
│   └── Infraestructura/            IRegistroErrores → RegistroErroresArchivo (logs/)
└── SistemaGestionISP.Web/          APLICACIÓN WEB ASP.NET Core MVC (presentación principal)
    ├── Program.cs                  Cookies, autorización global, anti-CSRF, filtro de errores, cultura y rutas
    ├── Controllers/                Cuenta, Inicio (panel), Clientes, Planes, Equipos, Facturas, Servicios,
    │                               Soporte, Contacto y Error
    ├── Views/                      Vistas Razor con Bootstrap (una carpeta por controlador; Shared/ con el diseño)
    ├── Models/                     Modelos de vista con DataAnnotations (LoginViewModel, ClienteFormViewModel…)
    ├── Infraestructura/            ComposicionServicios (DI), PermisoAttribute, SesionUsuario, FiltroExcepciones,
    │                               ControladorBase, Navegacion, Opciones, CodigoQr
    ├── Reportes/                   ReporteFacturacionPdf (QuestPDF, RF-18)
    └── wwwroot/                    CSS propio y librerías de cliente (Bootstrap, jQuery Validation)
```

## Cómo encaja con el documento maestro

| Componente | Papel según el documento maestro | Estado al 05/12/2026 |
|---|---|---|
| `prototipo-web/` | Prototipo funcional que valida flujos, permisos y reglas; especificación ejecutable (§6.1, §6.3) | ✅ 26 pruebas unitarias + 27 funcionales |
| Capas de **datos y repositorios** | Modelo y acceso a datos (§6.2) | ✅ M1–M4, acceso, contacto y panel, con transacciones y rollback |
| Capa de **servicios** | Reglas de negocio RN-01 a RN-09 y excepciones (§6.2, §9) | ✅ Un servicio por módulo |
| Controladores y vistas Razor (`SistemaGestionISP.Web`) | Presentación definitiva (§6.2) | ✅ Un controlador por módulo (CC-11, CC-13). La consola queda como herramienta de verificación |

### Mapa de requerimientos → servicio → controlador (24 de 24)

| Requerimiento | Operación | Negocio y datos (`SistemaGestionISP`) | Web (`SistemaGestionISP.Web`) |
|---|---|---|---|
| RF-01 · RNF-03 · RNF-05 | Inicio de sesión con PBKDF2 y bloqueo tras 3 intentos; desbloqueo por el Administrador | `AuthService`, `UsuarioRepositorioMySql` | `CuentaController.Login`, `Desbloquear` |
| RF-02 · RNF-04 | Módulos y edición según el rol, comprobados en el servidor (Tabla 10) | `Permisos` | `PermisoAttribute`, `Navegacion`, `[Authorize(Roles)]` |
| RF-03 | Cerrar sesión | — | `CuentaController.Logout` |
| RF-04 · RN-01 · RN-02 | Registrar cliente + contrato + servicio en una transacción | `ClienteService.Registrar`, `ClienteRepositorioMySql` | `ClientesController.Crear` |
| RF-05 | Listar clientes con plan y estado del contrato | `ClienteService.Listar` | `ClientesController.Index` |
| RF-06 | Buscar por identificación o nombre | `ClienteService.Buscar` | `ClientesController.Index?q=` |
| RF-07 · CC-16 | Modificar cliente y contrato (plan y estado; el servicio se sincroniza) | `ClienteService.Actualizar`, `ActualizarContrato` | `ClientesController.Editar`, `EditarContrato` |
| RF-08 | Contratos de cada cliente | `ClienteService.ListarContratos` | `ClientesController.Contratos` |
| RF-09 | Registrar planes | `CatalogoService.RegistrarPlan` | `PlanesController.Crear` |
| RF-10 | Modificar un plan y su estado | `CatalogoService.ActualizarPlan`, `AlternarEstadoPlan` | `PlanesController.Editar`, `AlternarEstado` |
| RF-11 · RF-12 · RN-03 | Registrar equipos, consultarlos y cambiar su estado | `EquipoService`, `EquipoRepositorioMySql` | `EquiposController` |
| RF-13 a RF-17 · RN-04 · RN-05 | Emitir, consultar por estado y cliente, pagar por el total, historial | `FacturaService`, `FacturaRepositorioMySql` | `FacturasController.Index`, `Emitir`, `Pagar`, `Pagos` |
| RF-18 | Exportar la facturación a PDF | `FacturaService` (datos) | `FacturasController.ExportarPdf`, `ReporteFacturacionPdf` |
| RF-19 · RF-20 · RN-07 | Estado del servicio y sincronización del contrato | `CatalogoService`, `ServicioRepositorioMySql` | `ServiciosController` |
| RF-21 · RF-22 · RN-06 | Solicitudes de soporte y su avance sin retroceso | `SoporteService`, `SoporteRepositorioMySql` | `SoporteController` |
| RF-23 | Canal de contacto con QR hacia WhatsApp | `ContactoService`, `ConfiguracionContacto.EnlaceWhatsApp` | `ContactoController`, `CodigoQr` |
| RF-24 | Panel con los indicadores del negocio | `PanelService`, `PanelRepositorioMySql` | `InicioController.Index` |

**Convenciones** (documento maestro §7.1): nombres en español del dominio, una clase por archivo, consultas siempre parametrizadas, ningún `catch` vacío y secretos fuera del código.

Cómo ejecutar cada componente: [README principal](../../README.md#cómo-abrir-y-ejecutar-el-proyecto). Tolerancia a fallos: [`Tolerancia_a_Fallos.md`](../../unidad-1/semana-06_T1_entrega-parcial/Tolerancia_a_Fallos.md). Calidad: [`Code_Smells_y_Refactorizacion.md`](../../unidad-1/semana-04_T1_avance-2/Code_Smells_y_Refactorizacion.md).
