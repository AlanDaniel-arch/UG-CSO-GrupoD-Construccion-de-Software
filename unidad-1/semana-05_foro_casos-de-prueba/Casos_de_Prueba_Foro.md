# GRUPO D: ISP Manager — Casos de prueba del proyecto

**Foro U1 · S5:** plan de pruebas del proyecto, con un mínimo de 5 casos de prueba.
**Proyecto:** Sistema de Gestión de Clientes, Planes y Facturación para ISP. Prototipo web, implementación en C# (.NET 8) y MySQL 8.0.
**Plan completo:** `unidad-1/semana-05_T1_avance-3-plan-de-pruebas/Plan_de_Pruebas_GrupoD.pdf` · Repositorio: https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software

Los seis casos cubren el inicio de sesión con sus tres excepciones propias, el módulo de clientes y el de facturación. Todos se ejecutaron y su resultado obtenido es real (fecha y evidencia en cada caso).

---

### Caso 1 · AUTH-11 — Usuario inexistente

| Campo | Contenido |
|---|---|
| **Requisito** | RF-01: autenticar a los usuarios y rechazar credenciales inválidas |
| **Precondición** | Base de datos creada con `base_datos_isp.sql`; consola en ejecución |
| **Pasos** | 1. Elegir la opción 6 «Iniciar sesión». 2. Usuario: `noexiste`. 3. Contraseña: `cualquiera` |
| **Datos** | `noexiste` / `cualquiera` |
| **Resultado esperado** | Se lanza `UsuarioNoExistenteException`. El usuario ve «Usuario o contraseña incorrectos.»: no se revela qué cuentas existen (V2 §9.3). La excepción queda en el log |
| **Resultado obtenido** | Mensaje genérico mostrado; el log registra `UsuarioNoExistenteException: El usuario 'noexiste' no está registrado.` (03/12/2026) |
| **Estado** | ✅ Aprobado |

### Caso 2 · AUTH-12 — Contraseña incorrecta

| Campo | Contenido |
|---|---|
| **Requisito** | RF-01, RNF-05 |
| **Precondición** | Cuenta `cajero` activa, sin intentos fallidos |
| **Pasos** | 1. Opción 6. 2. Usuario `cajero` con la contraseña `mala1`. 3. Repetir con `mala2` |
| **Datos** | `cajero` / `mala1`, `mala2` |
| **Resultado esperado** | `ContrasenaIncorrectaException` con 2 y luego 1 intentos restantes; el contador se guarda en `usuarios.intentos_fallidos` |
| **Resultado obtenido** | Log: «Contraseña incorrecta. Intentos restantes: 2.» y «… 1.». Prueba xUnit `Autenticar_ContrasenaIncorrecta_LanzaExcepcionConIntentosRestantes` aprobada (03/12/2026) |
| **Estado** | ✅ Aprobado |

### Caso 3 · AUTH-13 — Cuenta bloqueada tras tres intentos fallidos

| Campo | Contenido |
|---|---|
| **Requisito** | RNF-05: la cuenta se bloquea después de tres intentos fallidos consecutivos |
| **Precondición** | Cuenta `cajero` con 2 intentos fallidos (caso 2) |
| **Pasos** | 1. Opción 6 con `cajero` / `mala3`. 2. Opción 6 con la contraseña **correcta** `cajero123` |
| **Datos** | `cajero` / `mala3`, `cajero123` |
| **Resultado esperado** | Tercer intento: `CuentaBloqueadaException` con el mensaje «La cuenta 'cajero' está bloqueada por tres intentos fallidos. Solicite el desbloqueo al Administrador.» Con la clave correcta sigue bloqueada. Solo el Administrador puede desbloquearla |
| **Resultado obtenido** | Bloqueo informado en ambos intentos; `bloqueada = 1` en la tabla; el Técnico recibió «Acceso denegado» al intentar desbloquear; el Administrador desbloqueó y el cajero pudo ingresar (03/12/2026) |
| **Estado** | ✅ Aprobado |

### Caso 4 · CLI-01 — Registro de cliente con validación de campos

| Campo | Contenido |
|---|---|
| **Requisito** | RF-04 (registrar cliente con contrato), RNF-02 (validar campos obligatorios) |
| **Precondición** | Sesión iniciada como Secretario en el prototipo web |
| **Pasos** | 1. Clientes → Nuevo cliente. 2. Llenar los datos y dejar el **nombre vacío**; intentar guardar. 3. Cancelar. 4. Completar el nombre y guardar |
| **Datos** | Cédula `0999999911`, nombre «Cliente QA», dirección «Centro», teléfono `0990000000`, correo `qa@example.com` |
| **Resultado esperado** | Con el nombre vacío no se guarda; cancelar no altera los datos; el envío válido agrega el cliente con su contrato y su servicio |
| **Resultado obtenido** | El envío incompleto se bloqueó, la cancelación conservó los datos y el cliente apareció en el listado (Chrome, 25/11/2026) |
| **Estado** | ✅ Aprobado |

### Caso 5 · CLI-08 — Cliente duplicado (regla RN-01)

| Campo | Contenido |
|---|---|
| **Requisito** | RN-01: la identificación (cédula o RUC) de un cliente es única |
| **Precondición** | Cliente `0912345675` ya registrado (implementación C# con MySQL) |
| **Pasos** | 1. Opción 1 «Registrar cliente con contrato». 2. Ingresar otra vez la cédula `0912345675` con otros datos |
| **Datos** | `0912345675`, «Cliente QA Duplicado», plan 1 |
| **Resultado esperado** | El repositorio traduce el error 1062 de MySQL a `ClienteDuplicadoException` y la transacción se deshace: sigue habiendo un solo registro |
| **Resultado obtenido** | «[DUPLICADO] Ya existe un cliente registrado con la identificación 0912345675 (RN-01).». Prueba de integración `RegistrarConContrato_IdentificacionRepetida…` aprobada (03/12/2026) |
| **Estado** | ✅ Aprobado |

### Caso 6 · FAC-02 — Registro de pago de una factura

| Campo | Contenido |
|---|---|
| **Requisito** | RF-15 (registrar el pago), RF-16 (factura pasa a Pagada), RN-05 (una factura pagada no admite otro pago) |
| **Precondición** | Sesión como Cajero; factura `FAC-QA` en estado Pendiente |
| **Pasos** | 1. Facturación → Registrar pago de `FAC-QA`. 2. Dejar la **fecha vacía** e intentar guardar. 3. Cancelar. 4. Completar y guardar en efectivo |
| **Datos** | Pago `PAG-QA`, fecha 25/11/2026, método Efectivo |
| **Resultado esperado** | La fecha vacía impide guardar; al guardar, la factura queda Pagada, desaparece la acción de pago y `PAG-QA` aparece en el historial |
| **Resultado obtenido** | Factura Pagada, sin acción de pago y con `PAG-QA` en el historial (Chrome, 25/11/2026) |
| **Estado** | ✅ Aprobado |

---

**Técnicas aplicadas.**
- **Partición de equivalencias:** se prueban datos válidos y campos vacíos o inválidos.
- **Pruebas de transición de estado:** intentos → bloqueo → desbloqueo, y Pendiente → Pagada.
- **Pruebas automatizadas:** xUnit para C# y node:test para el prototipo.

Resultados al 03/12/2026: 98/98 pruebas de C# y 26/26 del prototipo aprobadas, más 27/27 casos funcionales.

> **Nota interna del grupo (no pegar en el foro).** Este archivo es material de apoyo preparado en el repositorio. La publicación en el foro de la semana 5 y los **comentarios a 2 grupos distintos** los hace una persona del grupo desde su cuenta del aula. Responsable propuesto: Martínez Tomalá Marcos Williams (V2 §12.1). Si el docente publica una plantilla de plan de pruebas, primero se ajusta el formato.
