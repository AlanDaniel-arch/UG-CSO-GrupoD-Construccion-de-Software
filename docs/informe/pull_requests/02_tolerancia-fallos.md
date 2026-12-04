## Qué cambia
**Integra la rama de Jefferson** (`jefferson/u1-s6-tolerancia-fallos`) en la estructura actual, sin hacer un merge a ciegas:
- `0cfe55b`, `49f8b29` y `7fef9c5` son **cherry-picks con su autoría** (excepciones y validador, `PoliticaReintentos`, BIT_06).
- La adaptación a `Repositories/`, `isp_gestion_db` y las carpetas del V2 (`Excepciones/`, `Servicios/`) va en commits con `Co-authored-by: JeyDevs`.
- No se trae el `.gitignore` de su subcarpeta (`2b36a20`): duplicaba el de la raíz.

**Tolerancia a fallos (C#):**
1. Jerarquía `IspException` → `AutenticacionException` (V2 §9.3) con `UsuarioNoExistenteException`, `ContrasenaIncorrectaException` y `CuentaBloqueadaException`; además `ValidacionException`, `ClienteDuplicadoException`, `RegistroNoEncontradoException`, `AccesoDenegadoException` y `ConexionBDException`.
2. `AuthService`: bloquea al tercer intento y solo el Administrador desbloquea. Contraseñas con **PBKDF2 y sal**. **CC-01 aplicado** en el script SQL.
3. Reintentos con espera exponencial y tiempo límite al abrir la conexión (`PoliticaReintentos`, `ConexionBD.AbrirConexion`).
4. Validación defensiva (`ValidadorCliente`, `ClienteServicio`).
5. Transacciones con **rollback explícito**; los errores de MySQL se traducen al dominio (1062 → RN-01, 1452 → no encontrado).
6. Captura por niveles en la consola, mensaje amigable y **log** en `logs/` (en `.gitignore`).
7. Matriz de permisos de la Tabla 10 aplicada en el servidor; opciones de **Iniciar sesión**, desbloquear y cerrar sesión.
8. Se elimina la cadena de conexión con `Pwd=root`: `ISP_DB_CONNECTION` es obligatoria.

**Prototipo:** 0 `catch` vacíos (`registrarFallo`), bloqueo tras 3 intentos con errores propios en `auth.js` y `escaparHtml` contra XSS (90 interpolaciones).

**Documentos:**
- `unidad-1/semana-06_T1_entrega-parcial/Tolerancia_a_Fallos.md`
- `unidad-1/semana-06_foro_tolerancia-a-fallos/Codigo_Foro_Excepciones.md`

## Por qué
Requisitos de la entrega parcial S6 («implementar alguna técnica de tolerancia a fallos») y del foro S6 (excepciones propias para usuario no existente, contraseña incorrecta y cuenta bloqueada); V2 §9 y Tabla 25. Además se cierran los olores V2-5 (`catch` vacíos), J1 (XSS) y D2 (SHA2 sin sal).

## Cómo se probó (`evidencias/tolerancia-fallos/`)
- `dotnet build`: 0 errores, 0 advertencias.
- `01`/`02`: consola real contra MySQL 8.0.44:
  - los 3 casos del foro, con el bloqueo persistente aunque la clave sea correcta;
  - permisos por rol: el Técnico no ve Clientes ni puede desbloquear;
  - desbloqueo por el Administrador;
  - validación de cédula, RN-01 y plan inexistente.
- `03`: consultas SQL que confirman el **rollback** (el cliente con plan inexistente no existe; 0 contratos sin servicio), RN-07 y los contadores en 0.
- `04`/`05`: **MySQL detenido**: 3 intentos con espera, `[SIN CONEXIÓN]`, la app sigue abierta y termina con código de salida 0.
- `06`: `node --test` → **26/26** (10 pruebas nuevas).
- `07`: el prototipo carga en Chrome headless.

## Revisión sugerida
- @jeydevs: comprobar que se conserva su lógica y su autoría.
- @andreathv2: probar los casos del foro y la desconexión.

Base: `alan/compilacion-csharp`.
