# Informe final del cierre de la Unidad 1 — Grupo D

**Proyecto:** ISP Manager — Sistema de Gestión de Clientes, Planes y Facturación para ISP
**Asignatura:** Construcción de Software (611) · Paralelo SOF-S-NO-6-7 (Virtual) · Ciclo II 2026-2027 · Docente: Ph.D. Franklin Ricardo Parrales Bravo
**Fecha del informe:** 03–04/12/2026 · **Cierre interno:** 15/12/2026 · **Cierre del aula:** 17/12/2026, 05:09
**Preparado por:** el administrador del repositorio (`@AlanDaniel-arch`) con apoyo de un asistente de programación. Todo lo que dice este informe tiene una evidencia en el repositorio; lo que depende de las personas está marcado como **requiere humano**.

> **Borradores.** El artículo de investigación y el plan de mantenimiento son **borradores** para que el grupo los revise y los haga suyos; no deben entregarse sin esa revisión.

---

## 1. Resumen ejecutivo

| Aspecto | Antes (03/12/2026, `7e6a9f4`) | Ahora (rama `alan/informe-final`) |
|---|---|---|
| Compilación de C# | Nunca se había compilado | 0 errores, 0 advertencias con documentación XML obligatoria; `-warnaserror` en el CI |
| Ejecución de la consola | Fallaba con la salida redirigida (`IOException`) | Funciona en terminal, scripts y CI; 17 opciones con inicio de sesión y permisos |
| Módulos en C# | M1 (registro y listado), consulta de planes y estado del servicio | M1, M2 (equipos), **M3 (facturación y pagos)**, M4 (servicio y soporte) y acceso, en datos y servicios |
| Excepciones propias | Ninguna | `IspException` + 11 del dominio, incluidas las 3 del foro S6 |
| Tolerancia a fallos | Solo la recuperación del prototipo; 5 `catch` vacíos | 9 técnicas documentadas y probadas (con MySQL detenido incluido); 0 `catch` vacíos |
| Pruebas automatizadas | 16 (prototipo) | **26** (prototipo) + **126** en C# (112 unitarias + 14 de integración contra MySQL) |
| Cobertura de C# | — | **69,3 %** de líneas, 67,5 % de ramas; servicios y repositorios ≥ 91 % |
| Seguridad | XSS, claves en `SHA2` sin sal, `Pwd=root` en el código, datos personales publicados | Escape de HTML, PBKDF2 con sal, conexión por `ISP_DB_CONNECTION`, datos genéricos |
| Base de datos | Script no repetible; CC-01 pendiente | Repetible; CC-01 aplicado |
| Documentos de la U1 | Faltaban el plan de pruebas, el diseño actualizado, el artículo, BIT_01/04/05, el PDF del alcance y el material de los foros | Todos presentes en `.docx` y `.pdf` (el artículo, como borrador) |
| Repositorio | Sin CI, sin plantillas, sin tags, `main` sin proteger | CI, plantillas de PR e issues, `CONTRIBUTING.md`; tags y protección: comandos listos (§9) |
| Avance (Tabla 32) | 70 % en M1–M4 y ≈ 65 % en acceso (≈ 69 % en promedio) | **80,6 %** en promedio, con el cálculo a la vista (CC-07) |
| Archivos versionados | 57 | 200+ |

## 2. Lo que había

La foto del estado inicial, que no se edita después, está en [`00_estado_inicial.md`](00_estado_inicial.md), con sus evidencias en [`evidencias/inicial/`](../../evidencias/inicial/): árbol, commits, ramas, pruebas, compilación, inventario de documentos y checklist por actividad.

## 3. Lo que se hizo, por fase

Cada fase va en su rama y su Pull Request. Los PR están **encadenados**: cada uno usa como base el anterior.

> **Los PR todavía no están abiertos.** En la sesión de trabajo no había GitHub CLI y el conector de GitHub respondió *403 Resource not accessible by integration*, tanto para crear PR como issues. Las 8 ramas sí se subieron a GitHub. Los PR se abren con [`pull_requests/crear_prs_e_issues.ps1`](pull_requests/crear_prs_e_issues.ps1) (ver §7). Las descripciones están en [`pull_requests/`](pull_requests/).

| Fase | Rama | Commits | Contenido principal |
|---|---|---|---|
| 0 · Inventario | `alan/inventario-inicial` | `af1fd25` | `00_estado_inicial.md`, `evidencias/inicial/` |
| 1 · Compilación | `alan/compilacion-csharp` | `780697c`, `7c59c96`, `f43afb8` | Consola robusta; corrección de `LPAD` (códigos ≥ 1000); cabeceras de propósito y XML doc obligatorio; `SistemaGestionISP.sln`; script SQL repetible; `evidencias/compilacion/` |
| 2 · Tolerancia a fallos | `alan/u1-s6-tolerancia-fallos-integrada` | `0cfe55b`, `49f8b29`, `7fef9c5` (**autor JeyDevs**, cherry-pick); `c4b40b8`, `73e3742`, `3700bbd` (coautoría de JeyDevs); `1c6b728`, `c8dbe15`, `085468c` | Excepciones, `AuthService`, PBKDF2, CC-01, reintentos, rollback, captura por niveles, log, permisos, prototipo sin `catch` vacíos y con escape de HTML, `Tolerancia_a_Fallos.md`, `Codigo_Foro_Excepciones.md` |
| 3 · Pruebas | `alan/u1-s5-plan-de-pruebas` | `d92812f`, `21dc7b6` | Proyecto xUnit; `plan_de_pruebas.md` renombrado; plan de pruebas S5 y final S6 en Word/PDF; `Casos_de_Prueba_Foro.md`; `evidencias/pruebas/` |
| 4 · Módulos | `alan/implementacion-modulos` | `2f5564d`, `57d092e`, `1c5933d` | M2, M3, M4 y la capa de servicios; refactorizaciones N1–N3; 28 pruebas nuevas; `Code_Smells_y_Refactorizacion.md` actualizado |
| 5 · Documentos | `alan/u1-s6-documentos` | `ee9766c`, `0d3e6bf`, `e1cf444`, `192f882`, `0d2e193` | Diseño ACTUALIZADO v3.0, artículo (borrador), BIT_01/04/05, plan de mantenimiento (borrador), READMEs, generadores |
| 6–7 · Repositorio y verificación | `alan/ci-y-plantillas` | `28bdc6b`, `970f76c`, `9291b8d`, `a029f4c` | Datos genéricos (CC-12), CI, plantillas, `CONTRIBUTING.md`, `.editorconfig`, `.gitignore`, verificador, clon limpio |
| 8–9 · Informe | `alan/informe-final` | (este PR) | Este informe (.md/.docx/.pdf), `VERIFICACION_DEL_EQUIPO.md`, cuerpos de los issues y script de PR e issues |

**Autoría preservada.** Los tres commits de Jefferson Olvera se llevaron con `cherry-pick`, sin cambiar su autor. La adaptación de su lógica (cadena de `catch`, `ConexionBD.AbrirConexion`, `ValidadorCliente`) va en commits con `Co-authored-by: JeyDevs`. Su commit `2b36a20` (un `.gitignore` en una subcarpeta) no se trajo porque duplicaba el de la raíz.

## 4. Lo que se mejoró

### 4.1 Calidad: SOLID y code smells

| Olor | Técnica (Fowler, 2018) | Resultado |
|---|---|---|
| V2-3 Obsesión por primitivos | *Replace Primitive with Object* | Enums `EstadoFactura`, `EstadoTicket`, `EstadoEquipo`, `MetodoPago` y `RolUsuario`, más `TextoBaseDatos` |
| V2-5 Excepciones silenciadas | Registrar y avisar; excepciones propias | 5 `catch` vacíos → `registrarFallo()`; jerarquía `IspException` |
| V2-7 Lógica frágil de códigos | *Substitute Algorithm* | Códigos derivados del AUTO_INCREMENT en 6 tablas |
| V2-8 Dato redundante | Reestructuración de datos (parcial) | `pagos.id_cliente` copiado de la factura; una prueba verifica la coherencia |
| N1 Código duplicado (5 repositorios) | *Extract Function* | `AyudanteSql.AsignarCodigo` |
| N2 *Long Parameter List* | *Introduce Parameter Object* | `FormatoCodigo` |
| N3 *Switch Statements* | *Replace Conditional with Polymorphism* | Tabla de despacho del menú |
| N4 *Large Class* (consola) | *Extract Class* | `EntradaConsola`; el resto se resuelve con MVC |
| E2 Secreto en el código | Variable de entorno | Se eliminó también la cadena por defecto con `Pwd=root` |
| D2 SHA2 sin sal | Algoritmo con sal | PBKDF2-SHA256 con 100 000 iteraciones |

**SOLID** (detalle en [`Code_Smells_y_Refactorizacion.md`](../../unidad-1/semana-04_T1_avance-2/Code_Smells_y_Refactorizacion.md)):
- **S:** un servicio por módulo.
- **O:** enums y la interfaz `IVerificadorClave`.
- **L:** dobles en memoria intercambiables con MySQL en 112 pruebas.
- **I:** `IConsultaFacturas` separada de `IRegistroFacturas`, como pide la Tabla 19 del V2.
- **D:** inyección por constructor y una raíz de composición única.

### 4.2 Seguridad

- **XSS:** 90 interpolaciones escapadas con `escaparHtml()`; 2 pruebas.
- **Contraseñas:** PBKDF2 con sal y comparación en tiempo constante; una prueba comprueba los hashes del script.
- **Bloqueo tras 3 intentos y desbloqueo solo por el Administrador**, con autorización en el servidor (RNF-04).
- **Secretos fuera del repositorio** (`ISP_DB_CONNECTION`). La contraseña local de pruebas no aparece en ningún archivo ni en el historial ([evidencia](../../evidencias/verificacion-final/02_busqueda_contrasena_local.txt)).
- **Datos personales reemplazados** por datos genéricos (CC-12). Advertencia: **siguen en el historial de Git** (§7).

### 4.3 Pruebas

| | Antes | Ahora |
|---|---|---|
| Prototipo (`node --test`) | 16 | 26 (bloqueo, tolerancia, seguridad) |
| C# unitarias (xUnit) | 0 | 112 |
| C# integración contra MySQL | 0 | 14 (base `isp_gestion_test`) |
| Casos funcionales documentados | 27 | 27 (+ 3 de tolerancia en ejecución y 1 recorrido de módulos) |
| Cobertura de C# | — | 69,3 % de líneas / 67,5 % de ramas |
| CI | — | 3 trabajos en cada push y PR |

Incidencias encontradas y corregidas:
- **INC-01:** consola con salida redirigida.
- **INC-02:** códigos truncados desde el id 1000.
- **INC-03:** script SQL no repetible.
- **INC-04:** `catch` vacíos.
- **INC-05:** XSS.

### 4.4 Documentación

- Plan de pruebas (S5 y final).
- Diseño ACTUALIZADO v3.0 con control de cambios.
- Artículo de investigación (borrador).
- `Tolerancia_a_Fallos.md`.
- Material para los dos foros.
- BIT_01, BIT_04 y BIT_05 con la plantilla oficial.
- Plan de mantenimiento (borrador).
- PDF del alcance v1.
- READMEs con su checklist.

Los documentos Word se **generan** con [`docs/herramientas/`](../herramientas/) a partir de `evidencias/`, así las cifras no se copian a mano y se pueden regenerar.

## 5. Lo que hay ahora

### 5.1 Árbol

Ver la sección «Estructura» del [README principal](../../README.md#estructura).

### 5.2 Mapa de entregables

| Actividad | Entregables |
|---|---|
| U1 S2 · Alcance | [Alcance v1 (.pdf)](../../unidad-1/semana-02_T2_alcance-del-proyecto/SISTEMA_DE_GESTION_ISP.pdf) · [documento maestro v3.0](../../unidad-1/semana-06_T1_entrega-parcial/Diseno_Detallado_GrupoD_Actualizado.pdf) · [BIT_01](../../bitacoras/BIT_01_GRUPO-D_27102026.pdf) |
| U1 S3 · Avance 1 | [Artículo Avance 1](../../unidad-1/semana-03_T1_avance-1/Articulo_Avance1_GrupoD.pdf) · [prototipo](../../proyecto/src/prototipo-web) · [BIT_02](../../bitacoras/BIT_02_GRUPO-D_25112026.pdf) |
| U1 S4 · Avance 2 | [Diseño V2](../../unidad-1/semana-04_T1_avance-2/Diseno_Detallado_GrupoD_v2.pdf) · [Artículo Avance 2](../../unidad-1/semana-04_T1_avance-2/Articulo_Avance2_GrupoD.pdf) · [Code smells](../../unidad-1/semana-04_T1_avance-2/Code_Smells_y_Refactorizacion.md) · [BIT_03](../../bitacoras/BIT_03_GRUPO-D_25112026.pdf) |
| U1 S5 · Avance 3 | [Plan de pruebas v1.0](../../unidad-1/semana-05_T1_avance-3-plan-de-pruebas/Plan_de_Pruebas_GrupoD.pdf) · [pruebas](../../proyecto/tests) · [BIT_04](../../bitacoras/BIT_04_GRUPO-D_03122026.pdf) |
| U1 S5 · Foro | [Casos_de_Prueba_Foro.md](../../unidad-1/semana-05_foro_casos-de-prueba/Casos_de_Prueba_Foro.md) |
| U1 S6 · Entrega parcial | [Plan final](../../unidad-1/semana-06_T1_entrega-parcial/Plan_de_Pruebas_GrupoD_Final.pdf) · [Diseño ACTUALIZADO](../../unidad-1/semana-06_T1_entrega-parcial/Diseno_Detallado_GrupoD_Actualizado.pdf) · [Tolerancia_a_Fallos.md](../../unidad-1/semana-06_T1_entrega-parcial/Tolerancia_a_Fallos.md) · [Artículo (borrador)](../../unidad-1/semana-06_T1_entrega-parcial/Articulo_Investigacion_GrupoD.pdf) · [BIT_05](../../bitacoras/BIT_05_GRUPO-D_03122026.pdf) |
| U1 S6 · Foro | [Codigo_Foro_Excepciones.md](../../unidad-1/semana-06_foro_tolerancia-a-fallos/Codigo_Foro_Excepciones.md) |
| U2 S9 (adelanto) | [Plan de mantenimiento v1 (borrador)](../../unidad-2/semana-09_T1_avance-5-plan-de-mantenimiento/Plan_de_Mantenimiento_GrupoD_v1.pdf) |
| Transversal | [README](../../README.md) · [CONTRIBUTING](../../CONTRIBUTING.md) · [CI](../../.github/workflows/ci.yml) · [evidencias](../../evidencias) |

## 6. Matriz de cumplimiento docente

Estados: **cumple**, **parcial**, **falta** o **requiere humano**. Este último indica una parte que, por integridad académica o por permisos, solo pueden completar las personas.

| Actividad | Requisito del docente | Evidencia | Estado | Por qué cumple / qué falta |
|---|---|---|---|---|
| Todas | Código comentado | `proyecto/src` (cabeceras y XML doc); build con `-warnaserror` en el CI | cumple | Cada archivo tiene su propósito; el compilador exige comentario en cada miembro público; JSDoc en el prototipo |
| Todas | Instrucciones para abrir el proyecto en el IDE | [README → Cómo abrir y ejecutar](../../README.md#cómo-abrir-y-ejecutar-el-proyecto) | cumple | Verificado paso a paso desde un clon limpio ([evidencia](../../evidencias/verificacion-final/01_clon_limpio_readme.txt)) |
| Todas | Bitácora con los módulos y su % de avance | `bitacoras/` (BIT_01–BIT_06) | parcial · requiere humano | Contenido, tabla y cálculo listos; faltan la fecha real, las horas, la asistencia y las firmas (Requelme) |
| Todas | Bitácora con la plantilla, nombre `BIT_NN_GRUPO-D_DDMMAAAA` y sin texto guía | BIT_01, BIT_04, BIT_05 | cumple | Plantilla oficial; el texto guía y la nota se eliminaron; el nombre sigue la regla (fecha provisional explicada) |
| Todas | Un mismo enlace de GitHub en cada tarea, sin .zip | Aula | requiere humano | Alan confirma que el enlace está subido en S2–S6 |
| S2 T2 | Diseño detallado corregido | Documento maestro §6 y Anexo B (v2.0 y v3.0) | cumple | El V2 lo corrigió; la v3.0 lo actualiza con la arquitectura real |
| S2 T2 | Alcance con los módulos del primer parcial | Alcance v1 (.docx/.pdf) y documento maestro §4 | cumple | Los cuatro módulos y el acceso están descritos; el PDF faltaba y ya existe |
| S2 T2 | Tecnologías (lenguaje, framework, IDE) | Documento maestro §6.1; README | cumple | C#/.NET 8, MySQL 8, VS Code o VS 2022, Node para pruebas |
| S2 T2 | Documento de requerimientos | Documento maestro §5 | cumple | 24 RF, 12 RNF y 9 RN con identificador y criterio |
| S2 T2 | Bitácora | BIT_01 | parcial · requiere humano | Faltan los datos de la reunión y las firmas |
| S3 T1 | Código comentado, IDE, bitácora con % | Prototipo, README, BIT_02 (+ BIT_03) | cumple | BIT_02 es un acta histórica; sus % se corrigieron en BIT_03 |
| S3 T1 | Avance del artículo | `Articulo_Avance1_GrupoD` | cumple | Entregado; el dato de los «4 roles» se corrige en el artículo final |
| S4 T1 | Diseño detallado | V2 (.docx/.pdf) | cumple | Documento maestro 2.0 |
| S4 T1 | Avance del artículo | `Articulo_Avance2_GrupoD` | cumple | Entregado |
| S4 T1 | Código, IDE, bitácora con % | `proyecto/src`, README, BIT_03 | parcial · requiere humano | BIT_03 sin la hora ni los asistentes |
| S5 T1 | PLAN DE PRUEBAS | `Plan_de_Pruebas_GrupoD` (.docx/.pdf) | parcial · requiere humano | Completo (IEEE 829), pero hay que ajustarlo a la **plantilla oficial**, que no está en el repositorio (Martínez) |
| S5 T1 | Código, IDE, bitácora con % | `proyecto/`, README, BIT_04 | parcial · requiere humano | BIT_04 sin los datos de la reunión y las firmas |
| S5 Foro | Plan de pruebas con la plantilla provista | Plan v1.0 | requiere humano | Plantilla pendiente (Martínez) |
| S5 Foro | Mínimo 5 casos publicados | `Casos_de_Prueba_Foro.md` (6 casos) | requiere humano | El material está listo; la publicación es en el aula (Martínez) |
| S5 Foro | Comentar a 2 grupos | Aula | requiere humano | Martínez |
| S6 T1 | Adjuntar el PLAN DE PRUEBAS | `Plan_de_Pruebas_GrupoD_Final` | cumple (formato provisional) | Versión 2.0 con resultados reales: 126 + 26 + 27, cobertura e incidencias |
| S6 T1 | Diseño detallado ACTUALIZADO | `Diseno_Detallado_GrupoD_Actualizado` | cumple | v3.0: control de cambios, rutas, arquitectura real, CC-01, excepciones, pruebas, Tabla 32 recalculada |
| S6 T1 | Implementar alguna técnica de TOLERANCIA A FALLOS | `Tolerancia_a_Fallos.md`; `evidencias/tolerancia-fallos/` | cumple | 9 técnicas, verificadas con MySQL detenido y con pruebas automatizadas |
| S6 T1 | Código comentado e IDE | `proyecto/src`, README | cumple | Ídem |
| S6 T1 | Bitácora con módulos y % de avance parcial | BIT_05 (80,6 % con cálculo) | parcial · requiere humano | Faltan los datos de la reunión y las firmas; el criterio CC-07 debe aprobarse |
| S6 T1 | Artículo de investigación | `Articulo_Investigacion_GrupoD` | parcial · requiere humano | **Borrador** completo y con fuentes verificadas; el grupo debe revisarlo y hacerlo suyo (Tenegusñay) |
| S6 Foro | Código que crea, lanza y captura excepciones | `Codigo_Foro_Excepciones.md`; `AuthService`; `MenuConsola.IniciarSesion` | cumple | Se ejecutó de verdad ([evidencia](../../evidencias/tolerancia-fallos/01_consola_login_y_excepciones.txt)) |
| S6 Foro | Excepciones de usuario no existente, contraseña incorrecta y cuenta bloqueada (3 intentos) | `Excepciones/` | cumple | Probadas por unidad, por integración y en la consola |
| S6 Foro | Publicar con «GRUPO D: NOMBRE DEL PROYECTO» | Título ya escrito en el archivo | requiere humano | Mina publica |
| S6 Foro | Comentar a 2 compañeros | Aula | requiere humano | Mina |
| U2 S9/S10 | Plan de mantenimiento + código + IDE + bitácora | Plan v1 (borrador) | no aplica todavía | Cierra el 24/02/2027; queda la base anticipada |
| U3 | Avance 7, taller y foro de Git, entrega final, artículo, exposición | — | fuera de alcance | Siguiente unidad |

## 7. Lo que no se pudo hacer o requiere personas

**Fecha límite de todo:** 15/12/2026. Las verificaciones van hasta el 13/12/2026 para dejar margen.

| Pendiente | Causa | Responsable |
|---|---|---|
| Abrir los 8 PR y los 10 issues | Sin GitHub CLI y con el conector en solo lectura (403) | Gutiérrez: `gh auth login` y luego `crear_prs_e_issues.ps1` |
| Revisar, aprobar y unir los PR en orden | Regla 2: revisa otro integrante | Revisores indicados en cada PR (Alvarado, Castillo, Olvera, Ordoñez, Tenegusñay, Requelme) |
| Protección de `main` | No había permiso de administración por API | Gutiérrez (§9.2) |
| Tags de entrega | Ninguna entrega está cerrada; deben apuntar a `main` ya unido | Gutiérrez (§9.1) |
| Plantilla oficial del plan de pruebas | No está en el repositorio | Martínez |
| Publicaciones y comentarios en los foros S5 y S6 | Integridad académica: los hacen las personas | Martínez (S5) · Mina (S6) |
| Fecha real, horas, lugar, asistencia y firmas de BIT_01, BIT_03, BIT_04 y BIT_05 | Datos de personas | Requelme |
| Aprobación de CC-01 a CC-12 (acta) e issues CC-NN | Control de cambios (Tabla 28) | Requelme (acta) · Gutiérrez (issues) |
| Revisión y apropiación del artículo | Es un borrador | Tenegusñay (y todo el grupo) |
| Ejecución en Edge de los 27 casos | No se ejecutó en esta sesión | Monge |
| Datos personales en el historial de Git | Reescribir el historial no está permitido | Decisión del grupo; si se quiere borrar, hace falta `git filter-repo` y un push forzado acordados por todos |
| Aplicación ASP.NET Core MVC | Se priorizó cerrar datos, servicios y pruebas (CC-11) | Unidad 2 |
| RF-06, RF-07, RF-08, RF-09/10 (alta y edición), RF-18, RF-23, RF-24 en C#; RNF-12 | Fuera del tiempo de esta sesión | Unidad 2 |
| Capturas de pantalla (`.png`) de la ejecución | En esta sesión se guardaron salidas de texto | Castillo, Mina, Monge, Ordoñez (issues) |
| Confirmación de tareas y foros individuales (S1–S5) | No verificable desde el repositorio | Cada integrante, en su issue |

## 8. Decisiones técnicas y su porqué

| Decisión | Alternativas | Motivo |
|---|---|---|
| **xUnit** para C# | MSTest | El V2 dejaba «xUnit o MSTest». xUnit es la plantilla por defecto de `dotnet new`, aísla cada prueba en su propia instancia y tiene `[Theory]` para las matrices de permisos y validación (CC-03) |
| **Dobles en memoria** en lugar de Moq | Moq | El V2 §7.2 (L) ya preveía «memoria en las pruebas»; no se agrega una dependencia y las reglas se prueban contra implementaciones legibles |
| **PBKDF2-SHA256** (100 000 iteraciones, sal de 16 bytes) | BCrypt.Net-Next | Viene incluido en .NET (`Rfc2898DeriveBytes.Pbkdf2`), sin paquetes de terceros; cumple RNF-03; la interfaz `IVerificadorClave` permite cambiarlo (CC-06) |
| **Reintentos con espera exponencial y tiempo límite** (3 intentos, 0,5 s → 1 s, 3 s por intento) | Sin reintentos; reintentos fijos | Algoritmo de Jefferson. Recupera los fallos transitorios sin castigar los permanentes, que no se reintentan (por ejemplo, el 1045). Es tolerancia hacia adelante con degradación aceptable (Avizienis et al., 2004; Sommerville, 2011) |
| **Transacciones con rollback explícito** | Confiar en el `Dispose` | Hace visible la recuperación hacia atrás y conserva el error del rollback si este falla |
| **Capas: presentación → servicios → repositorios → datos** | Lógica en la consola | V2 §6.2. La futura capa MVC reutiliza las capas inferiores sin cambios; el SRP y el DIP permiten probarlas sin MySQL (Martin, 2012; Pressman, 2013) |
| **Interfaces segregadas** de facturación | Un solo repositorio | V2 Tabla 19 (ISP): el Gerente solo consulta y el Cajero registra |
| **Mismo mensaje** para usuario inexistente y contraseña incorrecta | Mensajes distintos | Decisión de seguridad del V2 §9.3, para no permitir la enumeración de usuarios. Las excepciones sí son distintas y quedan en el log |
| **Componente ASP.NET por capas y RF** (CC-07) | Dejarlo en 0 % | Mide con evidencia el trabajo hecho en las capas que MVC reutilizará; el cálculo queda visible y está sujeto a aprobación |
| **Documentos generados con python-docx** y PDF con Word | Editar el Word a mano; pandoc + LibreOffice | Las cifras se leen de `evidencias/` y los documentos se regeneran. LibreOffice y pandoc no estaban instalados; Word sí |
| **PR encadenados** | Todos contra `main` | Cada PR muestra solo su fase; se unen en orden |

## 9. Riesgos y próximos pasos

| Riesgo | Mitigación |
|---|---|
| No alcanza el tiempo para revisar 8 PR antes del 15/12 | Revisores asignados por PR; los PR de código (1–4) son los prioritarios |
| La plantilla oficial difiere del plan IEEE 829 | El generador permite reordenar las secciones y regenerar en minutos |
| El CI falla en GitHub por una diferencia de entorno (Ubuntu) | Revisarlo al abrir el primer PR; localmente todo está en verde |
| Datos personales en el historial | Decisión del grupo (§7) |
| Unidad 2: la migración a MVC es grande | Seguir el orden M1 → M4 y reutilizar los servicios ya probados; plan de mantenimiento (borrador) |

**Unidad 2:**
- Aplicación ASP.NET Core MVC con autenticación por cookies y `[Authorize(Roles)]` sobre `AuthService` y `Permisos`.
- Los RF pendientes.
- La reingeniería del prototipo.
- Completar el plan de mantenimiento (Avances 5 y 6).

**Unidad 3:** taller y foro de Git (este repositorio es el caso), entrega final con su tag, artículo final y exposición.

### 9.1 Tags de entrega (ejecutar después de unir los PR)

Cada tag apunta al último commit de `main` que modificó la carpeta de esa entrega:

```bash
git checkout main && git pull origin main
git tag -a U1-S02-alcance          $(git log -1 --format=%H main -- unidad-1/semana-02_T2_alcance-del-proyecto bitacoras/BIT_01_GRUPO-D_27102026.docx) -m "U1 S2: alcance del proyecto"
git tag -a U1-S03-avance-1         $(git log -1 --format=%H main -- unidad-1/semana-03_T1_avance-1 proyecto/src/prototipo-web) -m "U1 S3: avance 1"
git tag -a U1-S04-avance-2         $(git log -1 --format=%H main -- unidad-1/semana-04_T1_avance-2) -m "U1 S4: avance 2"
git tag -a U1-S05-avance-3         $(git log -1 --format=%H main -- unidad-1/semana-05_T1_avance-3-plan-de-pruebas unidad-1/semana-05_foro_casos-de-prueba proyecto/tests) -m "U1 S5: avance 3 con plan de pruebas"
git tag -a U1-S06-entrega-parcial  $(git log -1 --format=%H main) -m "U1 S6: entrega parcial"
git push origin --tags
```

*(En PowerShell la sintaxis `$(…)` funciona igual. Si alguna bitácora se renombra, ajusta la ruta del primer comando.)*

### 9.2 Protección de main (pasos exactos)

En GitHub: **Settings → Branches → Add branch protection rule** (o **Rules → Rulesets → New branch ruleset**):

1. *Branch name pattern:* `main`.
2. ☑ **Require a pull request before merging** → ☑ *Require approvals* = **1** → ☑ *Dismiss stale pull request approvals when new commits are pushed*.
3. ☑ **Require status checks to pass before merging** → ☑ *Require branches to be up to date* → agregar los checks `Prototipo web (node --test)`, `C# (build + pruebas unitarias)` y `C# (integración contra MySQL 8.0)`. *Aparecen en la lista después de que el CI se ejecute una vez, al abrir el primer PR.*
4. ☑ **Do not allow bypassing the above settings** (incluye al administrador).
5. ☐ *Allow force pushes* y ☐ *Allow deletions* desactivados → **Create**.

Alternativa con GitHub CLI, una vez autenticado:

```bash
gh api -X PUT repos/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software/branches/main/protection --input docs/informe/pull_requests/proteccion_main.json
```

### 9.3 Desviaciones respecto de las instrucciones de trabajo

1. **PDF con Microsoft Word** (COM) en lugar de LibreOffice, y **python-docx** en lugar de pandoc: no estaban instalados.
2. **PR, issues, protección de `main` y tags no se ejecutaron:** faltaban permisos (ver §7). Todo queda preparado con su script o sus comandos.
3. **Nombres del V2** (`AuthService`, `UsuarioNoExistenteException`, carpetas `Excepciones/` y `Servicios/`) en lugar de los del brief (`AutenticacionServicio`, `UsuarioNoExisteException`, `Exceptions/`), porque «el V2 manda». Se agregaron `IspException`, `ClienteDuplicadoException` y `ConexionBDException`.
4. **Mensajes del inicio de sesión en el prototipo:** las excepciones están diferenciadas, pero el mensaje visible sigue la decisión de seguridad del V2 §9.3 (igual para usuario inexistente y contraseña incorrecta).
5. **Sin Moq** (dobles propios) y **PBKDF2** en lugar de BCrypt: alternativas que el brief permitía.
6. **ASP.NET Core MVC no iniciado:** el brief lo dejaba «si alcanza el tiempo».
7. **Capturas de pantalla:** las evidencias son salidas de texto; las capturas quedan en los issues de verificación.

## Referencias

Avizienis, A., Laprie, J.-C., Randell, B., & Landwehr, C. (2004). Basic concepts and taxonomy of dependable and secure computing. *IEEE Transactions on Dependable and Secure Computing, 1*(1), 11–33. https://doi.org/10.1109/TDSC.2004.2

Fowler, M. (2018). *Refactoring: Improving the design of existing code* (2.ª ed.). Addison-Wesley Professional.

Martin, R. C. (2012). *Código limpio: Manual de estilo para el desarrollo ágil de software*. Anaya Multimedia.

Pressman, R. S. (2013). *Ingeniería del software: Un enfoque práctico*. McGraw-Hill.

Sommerville, I. (2011). *Ingeniería del software* (9.ª ed.). Pearson Educación.
