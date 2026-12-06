# Informe de cumplimiento del cierre de la Unidad 1 — Grupo D

**Proyecto:** ISP Manager — Sistema de Gestión de Clientes, Planes y Facturación para ISP
**Asignatura:** Construcción de Software (611) · Paralelo SOF-S-NO-6-7 (Virtual) · Ciclo II 2026-2027 · Docente: Ph.D. Franklin Ricardo Parrales Bravo
**Fecha del informe:** 03–04/12/2026, actualizado el 05/12/2026 (capítulo 9, «Sesión 2»); versión 1.1 del 06/12/2026 (formato y limpieza) · **Cierre interno:** 15/12/2026 · **Cierre del aula:** 17/12/2026, 05:09
**Preparado por:** el administrador del repositorio (`@AlanDaniel-arch`) con apoyo de un asistente de programación. Todo lo que dice este informe tiene una evidencia en el repositorio; lo que depende de las personas está marcado como **requiere humano**.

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
| Documentos de la U1 | Faltaban el plan de pruebas, el diseño actualizado, el artículo, BIT_01/04/05, el PDF del alcance y el material de los foros | Todos presentes en `.docx` y `.pdf` (el artículo, como versión preliminar) |
| Repositorio | Sin CI, sin plantillas, sin tags, `main` sin proteger | CI, plantillas de PR e issues, `CONTRIBUTING.md`; tags y protección: hechos el 05/12/2026 (§9.7) |
| Avance (Tabla 32) | 70 % en M1–M4 y ≈ 65 % en acceso (≈ 69 % en promedio) | **80,6 %** en promedio, con el cálculo a la vista (CC-07) |
| Archivos versionados | 57 | 200+ |

## 2. Lo que había

La foto del estado inicial, que no se edita después, está en [`00_estado_inicial.md`](00_estado_inicial.md), con sus evidencias en [`evidencias/inicial/`](../../evidencias/inicial/): árbol, commits, ramas, pruebas, compilación, inventario de documentos y checklist por actividad.

## 3. Lo que se hizo, por fase

Cada fase va en su rama y su Pull Request. Los PR están **encadenados**: cada uno usa como base el anterior.

| Fase | Rama | Commits | Contenido principal |
|---|---|---|---|
| 0 · Inventario | `alan/inventario-inicial` | `af1fd25` | `00_estado_inicial.md`, `evidencias/inicial/` |
| 1 · Compilación | `alan/compilacion-csharp` | `780697c`, `7c59c96`, `f43afb8` | Consola robusta; corrección de `LPAD` (códigos ≥ 1000); cabeceras de propósito y XML doc obligatorio; `SistemaGestionISP.sln`; script SQL repetible; `evidencias/compilacion/` |
| 2 · Tolerancia a fallos | `alan/u1-s6-tolerancia-fallos-integrada` | `0cfe55b`, `49f8b29`, `7fef9c5` (**autor JeyDevs**, cherry-pick); `c4b40b8`, `73e3742`, `3700bbd` (coautoría de JeyDevs); `1c6b728`, `c8dbe15`, `085468c` | Excepciones, `AuthService`, PBKDF2, CC-01, reintentos, rollback, captura por niveles, log, permisos, prototipo sin `catch` vacíos y con escape de HTML, `Tolerancia_a_Fallos.md`, `Codigo_Foro_Excepciones.md` |
| 3 · Pruebas | `alan/u1-s5-plan-de-pruebas` | `d92812f`, `21dc7b6` | Proyecto xUnit; `plan_de_pruebas.md` renombrado; plan de pruebas S5 y final S6 en Word/PDF; `Casos_de_Prueba_Foro.md`; `evidencias/pruebas/` |
| 4 · Módulos | `alan/implementacion-modulos` | `2f5564d`, `57d092e`, `1c5933d` | M2, M3, M4 y la capa de servicios; refactorizaciones N1–N3; 28 pruebas nuevas; `Code_Smells_y_Refactorizacion.md` actualizado |
| 5 · Documentos | `alan/u1-s6-documentos` | `ee9766c`, `0d3e6bf`, `e1cf444`, `192f882`, `0d2e193` | Diseño ACTUALIZADO v3.0, artículo (versión preliminar), BIT_01/04/05, plan de mantenimiento (anticipado), READMEs, generadores |
| 6–7 · Repositorio y verificación | `alan/ci-y-plantillas` | `28bdc6b`, `970f76c`, `9291b8d`, `a029f4c` | Datos genéricos (CC-12), CI, plantillas, `CONTRIBUTING.md`, `.editorconfig`, `.gitignore`, verificador, clon limpio |
| 8–9 · Informe | `alan/informe-final` | (este PR) | Este informe (.md/.docx/.pdf) y los issues de verificación |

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
- **Datos personales reemplazados** por datos genéricos (CC-12). El 05/12/2026 se borraron también del historial de Git (§9.6).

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
- Artículo de investigación (versión preliminar).
- `Tolerancia_a_Fallos.md`.
- Material para los dos foros.
- BIT_01, BIT_04 y BIT_05 con la plantilla oficial.
- Plan de mantenimiento (anticipado para el Avance 5).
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
| U1 S6 · Entrega parcial | [Plan final](../../unidad-1/semana-06_T1_entrega-parcial/Plan_de_Pruebas_GrupoD_Final.pdf) · [Diseño ACTUALIZADO](../../unidad-1/semana-06_T1_entrega-parcial/Diseno_Detallado_GrupoD_Actualizado.pdf) · [Tolerancia_a_Fallos.md](../../unidad-1/semana-06_T1_entrega-parcial/Tolerancia_a_Fallos.md) · [Artículo (versión preliminar)](../../unidad-1/semana-06_T1_entrega-parcial/Articulo_Investigacion_GrupoD.pdf) · [BIT_05](../../bitacoras/BIT_05_GRUPO-D_03122026.pdf) |
| U1 S6 · Foro | [Codigo_Foro_Excepciones.md](../../unidad-1/semana-06_foro_tolerancia-a-fallos/Codigo_Foro_Excepciones.md) |
| U2 S9 (adelanto) | [Plan de mantenimiento v1 (anticipado)](../../unidad-2/semana-09_T1_avance-5-plan-de-mantenimiento/Plan_de_Mantenimiento_GrupoD_v1.pdf) |
| Transversal | [README](../../README.md) · [CONTRIBUTING](../../CONTRIBUTING.md) · [CI](../../.github/workflows/ci.yml) · [evidencias](../../evidencias) |

## 6. Matriz de cumplimiento docente

Estados: **cumple**, **parcial**, **falta** o **requiere humano**. Este último indica una parte que, por integridad académica o por permisos, solo pueden completar las personas.

| Actividad | Requisito del docente | Evidencia | Estado | Por qué cumple / qué falta |
|---|---|---|---|---|
| Todas | Código comentado | `proyecto/src` (cabeceras y XML doc); build con `-warnaserror` en el CI | cumple | Cada archivo tiene su propósito; el compilador exige comentario en cada miembro público; JSDoc en el prototipo |
| Todas | Instrucciones para abrir el proyecto en el IDE | [README → Cómo abrir y ejecutar](../../README.md#cómo-abrir-y-ejecutar-el-proyecto) | cumple | Verificado paso a paso desde un clon limpio ([evidencia](../../evidencias/verificacion-final/01_clon_limpio_readme.txt)) |
| Todas | Bitácora con los módulos y su % de avance | `bitacoras/` (BIT_01–BIT_06) | parcial · requiere humano | Contenido, tabla y cálculo listos; faltan la fecha real, las horas, la asistencia y las firmas |
| Todas | Bitácora con la plantilla, nombre `BIT_NN_GRUPO-D_DDMMAAAA` y sin texto guía | BIT_01, BIT_04, BIT_05 | cumple | Plantilla oficial; el texto guía y la nota se eliminaron; el nombre sigue la regla `BIT_NN_GRUPO-D_DDMMAAAA` |
| Todas | Un mismo enlace de GitHub en cada tarea, sin .zip | Aula | requiere humano | Enlace subido en cada tarea S2–S6 |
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
| S5 T1 | PLAN DE PRUEBAS | `Plan_de_Pruebas_GrupoD` (.docx/.pdf) | parcial · requiere humano | Completo (IEEE 829), pero hay que ajustarlo a la **plantilla oficial**, que no está en el repositorio |
| S5 T1 | Código, IDE, bitácora con % | `proyecto/`, README, BIT_04 | parcial · requiere humano | BIT_04 sin los datos de la reunión y las firmas |
| S5 Foro | Plan de pruebas con la plantilla provista | Plan v1.0 | requiere humano | Plantilla pendiente |
| S5 Foro | Mínimo 5 casos publicados | `Casos_de_Prueba_Foro.md` (6 casos) | requiere humano | El material está listo; la publicación es en el aula |
| S5 Foro | Comentar a 2 grupos | Aula | requiere humano | Comentar en el aula |
| S6 T1 | Adjuntar el PLAN DE PRUEBAS | `Plan_de_Pruebas_GrupoD_Final` | cumple (estructura IEEE 829) | Versión 2.0 con resultados reales: 126 + 26 + 27, cobertura e incidencias |
| S6 T1 | Diseño detallado ACTUALIZADO | `Diseno_Detallado_GrupoD_Actualizado` | cumple | v3.0: control de cambios, rutas, arquitectura real, CC-01, excepciones, pruebas, Tabla 32 recalculada |
| S6 T1 | Implementar alguna técnica de TOLERANCIA A FALLOS | `Tolerancia_a_Fallos.md`; `evidencias/tolerancia-fallos/` | cumple | 9 técnicas, verificadas con MySQL detenido y con pruebas automatizadas |
| S6 T1 | Código comentado e IDE | `proyecto/src`, README | cumple | Ídem |
| S6 T1 | Bitácora con módulos y % de avance parcial | BIT_05 (80,6 % con cálculo) | parcial · requiere humano | Faltan los datos de la reunión y las firmas; el criterio CC-07 debe aprobarse |
| S6 T1 | Artículo de investigación | `Articulo_Investigacion_GrupoD` | parcial · requiere humano | Versión preliminar completa y con fuentes verificadas; en revisión del grupo |
| S6 Foro | Código que crea, lanza y captura excepciones | `Codigo_Foro_Excepciones.md`; `AuthService`; `MenuConsola.IniciarSesion` | cumple | Se ejecutó de verdad ([evidencia](../../evidencias/tolerancia-fallos/01_consola_login_y_excepciones.txt)) |
| S6 Foro | Excepciones de usuario no existente, contraseña incorrecta y cuenta bloqueada (3 intentos) | `Excepciones/` | cumple | Probadas por unidad, por integración y en la consola |
| S6 Foro | Publicar con «GRUPO D: NOMBRE DEL PROYECTO» | Título ya escrito en el archivo | requiere humano | Publicación en el aula |
| S6 Foro | Comentar a 2 compañeros | Aula | requiere humano | Comentar en el aula |
| U2 S9/S10 | Plan de mantenimiento + código + IDE + bitácora | Plan v1 (anticipado) | no aplica todavía | Cierra el 24/02/2027; queda la base anticipada |
| U3 | Avance 7, taller y foro de Git, entrega final, artículo, exposición | — | fuera de alcance | Siguiente unidad |

## 7. Decisiones técnicas y su porqué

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

## 8. Riesgos y próximos pasos

| Riesgo | Mitigación |
|---|---|
| No alcanza el tiempo para revisar 8 PR antes del 15/12 | Revisores asignados por PR; los PR de código (1–4) son los prioritarios |
| La plantilla oficial difiere del plan IEEE 829 | El generador permite reordenar las secciones y regenerar en minutos |
| El CI falla en GitHub por una diferencia de entorno (Ubuntu) | Revisarlo al abrir el primer PR; localmente todo está en verde |
| Datos personales en el historial | Borrados del historial el 05/12/2026 (§9.6) |
| Unidad 2: la migración a MVC es grande | Seguir el orden M1 → M4 y reutilizar los servicios ya probados; plan de mantenimiento anticipado |

**Unidad 2:**
- Aplicación ASP.NET Core MVC con autenticación por cookies y `[Authorize(Roles)]` sobre `AuthService` y `Permisos`.
- Los RF pendientes.
- La reingeniería del prototipo.
- Completar el plan de mantenimiento (Avances 5 y 6).

**Unidad 3:** taller y foro de Git (este repositorio es el caso), entrega final con su tag, artículo final y exposición.

### 8.1 Desviaciones respecto de las instrucciones de trabajo

1. **PDF con Microsoft Word** (COM) en lugar de LibreOffice, y **python-docx** en lugar de pandoc: no estaban instalados.
2. **PR, issues, protección de `main` y tags no se ejecutaron el 03–04/12:** faltaban permisos. Se ejecutaron el 05/12/2026 (§9.2 y §9.7).
3. **Nombres del V2** (`AuthService`, `UsuarioNoExistenteException`, carpetas `Excepciones/` y `Servicios/`) en lugar de los del brief (`AutenticacionServicio`, `UsuarioNoExisteException`, `Exceptions/`), porque «el V2 manda». Se agregaron `IspException`, `ClienteDuplicadoException` y `ConexionBDException`.
4. **Mensajes del inicio de sesión en el prototipo:** las excepciones están diferenciadas, pero el mensaje visible sigue la decisión de seguridad del V2 §9.3 (igual para usuario inexistente y contraseña incorrecta).
5. **Sin Moq** (dobles propios) y **PBKDF2** en lugar de BCrypt: alternativas que el brief permitía.
6. **ASP.NET Core MVC no iniciado:** el brief lo dejaba «si alcanza el tiempo».
7. **Capturas de pantalla:** las evidencias son salidas de texto; las capturas quedan en los issues de verificación.

## 9. Sesión 2 (05/12/2026)

Trabajo hecho el 05/12/2026 por el administrador del repositorio con apoyo de un asistente de programación. **Decisiones del grupo del 05/12/2026** (registradas en [BIT_07](../../bitacoras/BIT_07_GRUPO-D_05122026.pdf)):
1. seguir trabajando hasta el máximo avance posible;
2. **unir los Pull Requests sin revisión previa** por la fecha de cierre, con la verificación posterior en el issue de cada integrante;
3. **reescribir el historial** de Git para borrar el teléfono y el correo personales de una integrante.

Este capítulo **actualiza** los capítulos 1 a 9: donde algo cambió, prevalece lo que dice aquí (en particular, la matriz del §6).

### 9.1 Estado antes y después de la sesión

| Aspecto | Antes (05/12/2026, inicio) | Después (05/12/2026, cierre) |
|---|---|---|
| Pull Requests del cierre de la U1 | 8 ramas subidas, ningún PR abierto | 8 PR abiertos y **unidos** (#5 a #12), más 5 PR nuevos (#35 a #39) y el de este informe |
| Issues | Ninguno | 10 de verificación (#13 a #22) y 12 de control de cambios (#23 a #34, cerrados con su PR) |
| CI | Fallaba el trabajo del prototipo (Node 22 no acepta un directorio en `node --test`) | En verde en cada PR y en `main` |
| Aplicación ASP.NET Core MVC | No existía (CC-11 aplazado) | **Implementada**: inicio de sesión, roles en el servidor, M1–M4, PDF, QR y panel |
| RF implementados en C# | 16 de 24 (faltaban RF-06 a RF-10, RF-18, RF-23 y RF-24) | **24 de 24** en datos, servicios y web |
| Pruebas C# | 126 (112 unitarias + 14 de integración) | **226** (150 unitarias + 50 web + 26 de integración) |
| Cobertura de líneas C# | 69,3 % | **81,5 %** (servicios 99,2 %, controladores web 93,5 %) |
| Avance (Tabla 32) | 80,6 % | **100 %** |
| Datos personales | Fuera de los archivos actuales, pero **en el historial** (y en una captura dentro del alcance v1) | **Borrados de todo el historial** |
| Tags, release y protección de `main` | Ninguno | 5 tags, release «U1-entrega-parcial» y `main` protegida al cerrar la sesión |

### 9.2 Pull Requests unidos (merge commit, sin squash)

| PR | Contenido |
|---|---|
| [#5](https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software/pull/5) a [#12](https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software/pull/12) | Cierre de la U1, fases 0 a 9 (inventario, compilación, tolerancia a fallos con la autoría de Jefferson Olvera, pruebas, módulos, documentos, CI e informe) |
| [#35](https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software/pull/35) | RF-06 a RF-10, RF-23 y RF-24 en datos y servicios |
| [#36](https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software/pull/36) | Aplicación web: base, inicio de sesión, roles y tolerancia a fallos |
| [#37](https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software/pull/37) | Web: M1 (clientes y contratos) y M2 (planes y equipos) |
| [#38](https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software/pull/38) | Web: M3 (facturación, pagos y PDF), M4 (servicio y soporte), contacto con QR y panel |
| [#39](https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software/pull/39) | Documentación: diseño v3.1, plan de pruebas final v2.1, artículo (versión preliminar), BIT_07 y READMEs |

Cada PR se unió con la CI en verde. Incidencias del proceso:
- **CI del prototipo:** `node --test proyecto/tests/` falla en Node 22 (el CI) y funciona en Node 26 (local). Se cambió por `node --test proyecto/tests/prototipo.test.cjs` en el CI y en la documentación.
- **PR #6 cerrado por GitHub:** al borrar por API la rama base de un PR encadenado, GitHub cerró el PR siguiente en lugar de cambiarle la base. Se restauró la rama, se reabrió el PR, se le cambió la base a `main` y, para los demás, se cambió la base **antes** de borrar la rama.
- La rama **`jefferson/u1-s6-tolerancia-fallos` no se borró**: su contenido se integró adaptado (no idéntico) a `main`. Las ramas `aaron/u1-s3-avance-1`, `alan/u1-s4-avance-2`, `pruebas-forms`, `pruebas-prototipo` y `refactorizando-js` sí se borraron porque estaban contenidas en `main`.

### 9.3 Funcionalidades y requerimientos nuevos

| RF | Implementación | Web |
|---|---|---|
| RF-06 | Búsqueda por identificación o nombre (comodines escapados) | `/Clientes?q=` |
| RF-07 | Edición de cliente (RN-01) y de contrato; el servicio se sincroniza en la misma transacción (CC-16) | `/Clientes/Editar`, `/Clientes/EditarContrato` |
| RF-08 | Contratos por cliente | `/Clientes/Contratos/{id}` |
| RF-09, RF-10 | Alta, edición y estado de planes (código PLN-NN) | `/Planes` |
| RF-18 | Exportación de la facturación a PDF (QuestPDF, CC-14) | `/Facturas/ExportarPdf` |
| RF-23 | Contacto con QR hacia WhatsApp generado en el servidor (QRCoder, CC-14) | `/Contacto` |
| RF-24 | Panel con 6 indicadores; aplica RN-04 antes de calcular | `/` (inicio) |

**Aplicación web** (`proyecto/src/SistemaGestionISP.Web`): reutiliza por inyección de dependencias los servicios y repositorios de la consola, sin duplicar lógica (CC-13). Tiene un controlador por módulo y la autorización en el servidor con la matriz `Permisos` del V2 (un rol sin permiso recibe 403). Para la tolerancia a fallos usa la captura por niveles (`ControladorBase` → `FiltroExcepciones` → `UseExceptionHandler`): páginas 403/404/400/503/500 sin detalles internos, con código de referencia y registro en `logs/`. Además: anti-CSRF en todo POST, cookie `HttpOnly`/`SameSite=Strict`, cabeceras de seguridad, validación con DataAnnotations y en el servidor, y `appsettings.json` sin contraseña (la conexión sale de `ISP_DB_CONNECTION`). Detalle: [diseño v3.1, §15](../../unidad-1/semana-06_T1_entrega-parcial/Diseno_Detallado_GrupoD_Actualizado.pdf) y [`proyecto/src/README.md`](../../proyecto/src/README.md).

**Defectos encontrados y corregidos:**
- **INC-06:** «`@p IS NULL OR col = @p`» con `@p = NULL` provoca en MySQL 8 el error 1267 (mezcla de colaciones), de forma intermitente. Afectaba a clientes y facturas y lo detectaron las pruebas de integración.
- **INC-07:** cargar el script SQL con `Get-Content | mysql` en PowerShell 5.1 daña las tildes. No es un defecto de la aplicación: la web mostró una página 500 amigable y el log registró la causa. Se documentó el procedimiento correcto en el README.

### 9.4 Pruebas y cobertura, antes y después

| Batería | 03/12/2026 | 05/12/2026 | Evidencia |
|---|---|---|---|
| Unitarias C# | 112 | 150 | [`evidencias/web/08`](../../evidencias/web/08_dotnet_test_completo.txt) |
| Web C# (WebApplicationFactory) | — | 50 | ídem |
| Integración C# contra MySQL (incluye 6 flujos web) | 14 | 26 | ídem |
| Prototipo (node:test) | 26 | 26 | CI y [`evidencias/verificacion-final/05`](../../evidencias/verificacion-final/05_clon_limpio_sesion2.txt) |
| Recorrido de la web con los 5 roles (Playwright) | — | 23 verificaciones, 31 capturas | [`evidencias/web/05`](../../evidencias/web/05_recorrido_playwright.txt), [`capturas/`](../../evidencias/web/capturas/) |
| Web con MySQL detenido | — | 3 reintentos y página 503 | [`evidencias/web/06`](../../evidencias/web/06_recorrido_mysql_detenido.txt), [`07`](../../evidencias/web/07_log_web.txt) |
| RNF-12 (listados < 2 s) | no medido | máximo 34,8 ms | [`evidencias/web/10`](../../evidencias/web/10_rnf12_tiempos_de_respuesta.txt) |
| **Cobertura de líneas** | 69,3 % | **81,5 %** | [`evidencias/web/09`](../../evidencias/web/09_cobertura_completa.txt) |

### 9.5 Porcentaje de avance final (Tabla 32 del documento maestro)

Criterio: diseño 20 % + prototipo 30 % + pruebas 20 % + ASP.NET 30 %, con el refinamiento CC-07 (el 30 % se reparte entre las 4 capas del §6.2 y los RF del módulo).

| Módulo | Diseño | Prototipo | Pruebas | ASP.NET | Cálculo | Avance |
|---|---|---|---|---|---|---|
| M1 · Clientes y Contratos | Completo (v3.1) | Completo | Completo (unitarias, web e integración) | 4/4 capas · RF-04 a RF-08 (5/5) | 20 + 30 + 20 + 30 × 4/4 × 5/5 | 100 % |
| M2 · Planes y Equipos | Completo | Completo | Completo | 4/4 · RF-09 a RF-12 (4/4) | 70 + 30 × 4/4 × 4/4 | 100 % |
| M3 · Facturación y Pagos | Completo | Completo | Completo | 4/4 · RF-13 a RF-18 (6/6) | 70 + 30 × 4/4 × 6/6 | 100 % |
| M4 · Servicio y Soporte | Completo | Completo | Completo | 4/4 · RF-19 a RF-23 (5/5) | 70 + 30 × 4/4 × 5/5 | 100 % |
| Acceso y roles | Completo (CC-01) | Completo | Completo | 4/4 · RF-01 a RF-03 (3/3) | 70 + 30 × 4/4 × 3/3 | 100 % |
| **Promedio** | | | | RF-24 también implementado | (100 × 5) / 5 | **100 %** |

**Qué no mide este 100 %:** lo que solo pueden hacer las personas (firmas de las bitácoras, plantilla oficial del plan de pruebas, ejecución en Edge, foros y tareas individuales) y la aprobación en reunión de CC-07 (el refinamiento del criterio) y de CC-01 a CC-17. Si el grupo no aprueba CC-07, el componente ASP.NET se valora con el criterio original de la Tabla 32, que no define cómo medir una implementación parcial; con la aplicación completa, el resultado es el mismo (100 %).

### 9.6 Reescritura del historial (datos personales)

**Qué se hizo** (detalle sin los valores en [`evidencias/reescritura-historial/01`](../../evidencias/reescritura-historial/01_reescritura_y_verificacion.txt)):
1. **Ubicación** en todo el historial: el teléfono en 4 formas escritas y el correo, en el prototipo, el script SQL y el verificador. Aparecían en 5 commits del 25/11 al 05/12. No aparecían en mensajes ni en metadatos de autor, así que no se cambió ninguna autoría. Además, una **captura de pantalla** dentro del alcance v1 (`.docx` y su `.pdf`) los mostraba como imagen; se detectó al revisar todas las imágenes de los documentos.
2. **Respaldo** con `git clone --mirror` fuera del repositorio.
3. **`git filter-repo`** en un clon espejo nuevo:
   - `--replace-text`: 6 reglas que reemplazan cada valor por el dato genérico de CC-12.
   - `--blob-callback` para los 2 binarios: en el `.docx` solo se cubrió la línea de contacto de esa imagen con los datos genéricos; las otras 22 partes del archivo quedaron iguales, y el `.pdf` se exportó de nuevo con Word.
   - El archivo de reglas estuvo fuera del repositorio y se borró al terminar.
4. **Verificación antes de publicar:**
   - `git log -p --all -S` con cada valor → 0 commits;
   - los 1029 objetos del historial (texto, `.docx` y `.pdf`) → 0 coincidencias;
   - `main` conserva sus 64 commits y autores, y su contenido solo cambió en los 2 archivos del alcance;
   - en un clon del historial reescrito: compila, 226/226 y 26/26.
5. **Force push** (aprobado por el grupo) de `main` (`9c28293` → `caa94c7`) y de `jefferson/u1-s6-tolerancia-fallos` (`31fefbf` → `b6f053e`).
6. **Verificación después de publicar** desde un clon limpio de GitHub: 0 coincidencias en las ramas y los tags, sobre 1034 objetos.
7. Además, `verificar_repositorio.py` ya no guarda los valores que busca: compara **huellas SHA-256**.

### 9.7 Tags y release

Tags anotados sobre el historial ya reescrito (subidos con `git push origin --tags`):

| Tag | Commit | Por qué este commit |
|---|---|---|
| `U1-S02-alcance` | `c4bc10e` (25/11, Alvarado) | El grupo sube el documento de alcance del proyecto: es el entregable de la S2 tal como se subió |
| `U1-S03-avance-1` | `e1a0457` (25/11, Castillo) | Última corrección del PR #1 (avance 1: prototipo, artículo y bitácora), después de su revisión |
| `U1-S04-avance-2` | `4b8723b` (25/11, Gutiérrez) | Repositorio alineado con el documento maestro V2: es el estado del avance 2 y el último commit anterior a la sesión del 03/12 |
| `U1-S05-avance-3` | `6249d16` (merge del PR #8) | Momento en que el plan de pruebas v1.0 y los casos del foro S5 entran en `main` |
| `U1-S06-entrega-parcial` | `caa94c7` (merge del PR #39) | Estado completo de la entrega parcial: plan final v2.1, diseño v3.1, tolerancia a fallos, aplicación web y artículo. Este informe se une después y no cambia ningún entregable de la S6 |

**Release:** [«U1-entrega-parcial»](https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software/releases/tag/U1-S06-entrega-parcial), sobre el tag `U1-S06-entrega-parcial`, con el resumen y los enlaces a los documentos.

**Protección de `main`** (al cerrar la sesión, después de unir este informe), con `enforce_admins: false` por decisión de Alan. Exige un PR con 1 aprobación y los 3 checks del CI en verde, y prohíbe el force push y el borrado. **About:** descripción del proyecto y 9 topics.

### 9.8 Matriz de cumplimiento docente (actualizada al 05/12/2026)

Estados: **cumple**, **parcial**, **requiere humano**. Sustituye a la matriz del §6.

| Actividad | Requisito del docente | Evidencia | Estado | Qué falta |
|---|---|---|---|---|
| Todas | Código comentado | `proyecto/src` (cabeceras y XML doc obligatoria, 0 advertencias con `-warnaserror`) | cumple | — |
| Todas | Instrucciones para abrir el proyecto en el IDE | [README](../../README.md#cómo-abrir-y-ejecutar-el-proyecto), secciones A a E | cumple | Verificado desde un clon limpio ([evidencia](../../evidencias/verificacion-final/05_clon_limpio_sesion2.txt)) |
| Todas | Bitácora con los módulos y su % de avance | BIT_01 a BIT_07 (BIT_07: 100 % con su cálculo) | parcial · requiere humano | Fecha real, horas, asistencia y firmas |
| Todas | Un mismo enlace de GitHub en cada tarea | Aula | requiere humano | Subir el enlace del repositorio en cada tarea del aula |
| S2 T2 | Diseño corregido, alcance, requerimientos, tecnologías | Alcance v1 (con la captura redactada), documento maestro §4–§6 | cumple | — |
| S3 T1 | Prototipo, código, IDE, bitácora, avance del artículo | Tag `U1-S03-avance-1` | cumple | — |
| S4 T1 | Diseño detallado y avance del artículo | V2, artículo del avance 2; tag `U1-S04-avance-2` | cumple | BIT_03 sin hora ni asistentes |
| S5 T1 | PLAN DE PRUEBAS | Plan v1.0; tag `U1-S05-avance-3` | parcial · requiere humano | Plantilla oficial |
| S5 Foro | Plan con la plantilla y mínimo 5 casos; comentar a 2 grupos | `Casos_de_Prueba_Foro.md` (6 casos) | requiere humano | Publicar y comentar en el aula |
| S6 T1 | Adjuntar el PLAN DE PRUEBAS | Plan final **v2.1** (resultados del 05/12 y casos web) | cumple (estructura IEEE 829) | Plantilla oficial |
| S6 T1 | Diseño detallado ACTUALIZADO | **v3.1** con CC-01 a CC-17 | cumple | Aprobación de los CC en el acta |
| S6 T1 | Implementar alguna técnica de TOLERANCIA A FALLOS | `Tolerancia_a_Fallos.md` (T1–T10, incluida la web); evidencias de consola y web con MySQL detenido | cumple | — |
| S6 T1 | Código, IDE, bitácora con % de avance | Web y consola; BIT_07 (100 %) | parcial · requiere humano | Firmas de BIT_07 |
| S6 T1 | Artículo de investigación | Artículo actualizado (versión preliminar) | parcial · requiere humano | Revisión y apropiación por el grupo |
| S6 Foro | Código que crea, lanza y captura excepciones (usuario inexistente, contraseña incorrecta, cuenta bloqueada) | `Codigo_Foro_Excepciones.md`, `AuthService`, consola y web (`CuentaController`) | cumple | — |
| S6 Foro | Publicar con «GRUPO D: …» y comentar a 2 compañeros | Aula | requiere humano | Publicar y comentar en el aula |
| Implementación | ASP.NET Core MVC y los 24 RF del documento maestro | `SistemaGestionISP.Web`; 226 pruebas; recorrido por rol | cumple | Ejecución en Edge |
| Repositorio | Datos personales fuera del repositorio y del historial | §9.6; verificador por huella | cumple · requiere humano | Purga de las vistas en caché de GitHub |
| Repositorio | Tags, release y protección de `main` | §9.7 | cumple | — |
| U2 S9 | Plan de mantenimiento | Versión 0.2, anticipada | no aplica todavía | Cierra el 24/02/2027 |

### 9.9 Desviaciones y decisiones de esta sesión

1. **PR unidos sin revisión previa**, por decisión del grupo (§9, punto 2). La regla 2 del README se retoma con la protección de `main`.
2. **`enforce_admins: false`** en la protección de `main`, por decisión de Alan (la configuración preparada en la sesión anterior decía `true`).
3. **La rama de Jefferson se conserva**, porque su contenido se integró adaptado (§9.2).
4. **Se modificó un documento de las integrantes** (alcance v1): solo la línea de contacto de una captura, para cumplir la decisión de borrar los datos personales. El texto del documento no cambió.
5. **`verificar_repositorio.py`** de la sesión anterior guardaba los datos personales en texto plano para buscarlos. Se corrigió antes de reescribir (huellas SHA-256).
6. **RNF-12** se midió en un equipo local con los datos de prueba y sin carga concurrente; no es una prueba de rendimiento.

## Referencias

Avizienis, A., Laprie, J.-C., Randell, B., & Landwehr, C. (2004). Basic concepts and taxonomy of dependable and secure computing. *IEEE Transactions on Dependable and Secure Computing, 1*(1), 11–33. https://doi.org/10.1109/TDSC.2004.2

Fowler, M. (2018). *Refactoring: Improving the design of existing code* (2.ª ed.). Addison-Wesley Professional.

Martin, R. C. (2012). *Código limpio: Manual de estilo para el desarrollo ágil de software*. Anaya Multimedia.

Pressman, R. S. (2013). *Ingeniería del software: Un enfoque práctico*. McGraw-Hill.

Sommerville, I. (2011). *Ingeniería del software* (9.ª ed.). Pearson Educación.
