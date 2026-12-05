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
└── SistemaGestionISP/              IMPLEMENTACIÓN en C# (.NET 8)
    ├── Program.cs                  Raíz de composición y último nivel de captura; --generar-hash
    ├── Consola/                    MenuConsola (17 opciones, captura por niveles) y EntradaConsola
    ├── Servicios/                  AuthService, ClienteService, CatalogoService, FacturaService,
    │                               EquipoService, SoporteService, Permisos, ValidadorCliente,
    │                               IVerificadorClave → VerificadorClavePbkdf2
    ├── Repositories/               Interfaces I*Repositorio (IConsultaFacturas e IRegistroFacturas
    │                               segregadas) y sus implementaciones *RepositorioMySql
    ├── Data/                       IConexionBD, ConexionBD (ISP_DB_CONNECTION), PoliticaReintentos,
    │                               AyudanteSql, FormatoCodigo
    ├── Models/                     Entidades y enums (EstadoFactura, EstadoTicket, EstadoEquipo, MetodoPago…)
    ├── Excepciones/                IspException y 11 excepciones del dominio (una por archivo)
    └── Infraestructura/            IRegistroErrores → RegistroErroresArchivo (logs/)
```

## Cómo encaja con el documento maestro

| Componente | Papel según el documento maestro | Estado al 03/12/2026 |
|---|---|---|
| `prototipo-web/` | Prototipo funcional que valida flujos, permisos y reglas; especificación ejecutable (§6.1, §6.3) | ✅ 26 pruebas unitarias + 27 funcionales |
| Capas de **datos y repositorios** | Modelo y acceso a datos (§6.2) | ✅ M1–M4 y acceso, con transacciones y rollback |
| Capa de **servicios** | Reglas de negocio RN-01 a RN-09 y excepciones (§6.2, §9) | ✅ Un servicio por módulo |
| Controladores y vistas Razor (ASP.NET Core MVC) | Presentación definitiva (§6.2) | ⏳ Unidad 2 (CC-11). La consola de verificación cumple ese papel mientras tanto |

### Requerimientos implementados en C#

| Requerimiento | Operación | Clase |
|---|---|---|
| RF-01 · RNF-03 · RNF-05 | Inicio de sesión con PBKDF2 y bloqueo tras 3 intentos; desbloqueo por el Administrador | `AuthService`, `UsuarioRepositorioMySql` |
| RF-02 · RNF-04 | Permisos por rol aplicados en el servidor (Tabla 10) | `Permisos` |
| RF-03 | Cerrar sesión | `MenuConsola` |
| RF-04 · RN-01 · RN-02 | Registrar cliente + contrato + servicio en una transacción | `ClienteService`, `ClienteRepositorioMySql` |
| RF-05 | Listar clientes con plan y estado del contrato | `ClienteService` |
| RF-09 (consulta) | Listar planes | `CatalogoService` |
| RF-11 · RF-12 · RN-03 | Registrar equipos, consultarlos y cambiar su estado | `EquipoService`, `EquipoRepositorioMySql` |
| RF-13 a RF-17 · RN-04 · RN-05 | Emitir facturas, pagar por el total (transacción), vencidas e historial | `FacturaService`, `FacturaRepositorioMySql` |
| RF-19 · RF-20 · RN-07 | Estado del servicio y sincronización del contrato | `CatalogoService`, `ServicioRepositorioMySql` |
| RF-21 · RF-22 · RN-06 | Solicitudes de soporte y su avance sin retroceso | `SoporteService`, `SoporteRepositorioMySql` |

**Pendientes en C#:** RF-06, RF-07, RF-08, RF-09 y RF-10 (alta y edición de planes), RF-18 (PDF), RF-23 (QR) y RF-24 (panel).

**Convenciones** (documento maestro §7.1): nombres en español del dominio, una clase por archivo, consultas siempre parametrizadas, ningún `catch` vacío y secretos fuera del código.

Cómo ejecutar cada componente: [README principal](../../README.md#cómo-abrir-y-ejecutar-el-proyecto). Tolerancia a fallos: [`Tolerancia_a_Fallos.md`](../../unidad-1/semana-06_T1_entrega-parcial/Tolerancia_a_Fallos.md). Calidad: [`Code_Smells_y_Refactorizacion.md`](../../unidad-1/semana-04_T1_avance-2/Code_Smells_y_Refactorizacion.md).
