# Tolerancia a fallos y manejo de excepciones — ISP Manager (Grupo D)

**Entrega parcial U1 · S6.** El requisito del docente es «implementar alguna técnica de tolerancia a fallos». Este documento describe las técnicas **implementadas y probadas** en el repositorio. Por cada una indica:
- qué falla controla;
- en qué clase o método está;
- cómo se activa;
- qué evidencia la verifica.

Amplía las secciones §9.2–§9.4 del documento maestro V2.

> **Actualización 05/12/2026:** la técnica **T10** aplica la misma captura por niveles en la aplicación web ASP.NET Core MVC.
>
> Código C#: [`proyecto/src/SistemaGestionISP`](../../proyecto/src/SistemaGestionISP) y [`proyecto/src/SistemaGestionISP.Web`](../../proyecto/src/SistemaGestionISP.Web) · Prototipo: [`proyecto/src/prototipo-web/js`](../../proyecto/src/prototipo-web/js) · Evidencias: [`evidencias/tolerancia-fallos/`](../../evidencias/tolerancia-fallos/)

## 1. Enfoque

Sommerville (2011) distingue tres estrategias complementarias para construir sistemas confiables:
1. **evitar** los fallos (prevención);
2. **detectarlos** antes de que provoquen una falla;
3. **tolerarlos** cuando ocurren (recuperación).

ISP Manager aplica las tres:

| Estrategia | Técnicas del proyecto |
|---|---|
| Prevención | Validación defensiva de entradas (T2); hash de contraseñas con sal; escape de HTML (T8) |
| Detección | Excepciones propias del dominio (T1); detección de configuración ausente; control de acceso por rol |
| Tolerancia y recuperación | Reintentos con espera exponencial y tiempo límite (T3); transacciones con rollback (T4); captura por niveles con degradación aceptable (T5); registro de errores (T6); recuperación del almacenamiento del prototipo (T7) |

**Regla del proyecto (V2 §7.1):** no se permiten bloques `catch` vacíos. Toda excepción se informa al usuario, se registra, o ambas cosas. Verificación: `grep -rnE "catch\s*\([^)]*\)\s*\{\s*\}" proyecto/src` → 0 resultados (antes había 5, ver [`00_estado_inicial.md`](../../docs/informe/00_estado_inicial.md)).

## 2. Técnicas implementadas

### T1 · Jerarquía de excepciones propias (detección)

| | |
|---|---|
| **Falla que controla** | Errores del dominio que deben distinguirse de los fallos técnicos: usuario inexistente, contraseña incorrecta, cuenta bloqueada, cliente duplicado (RN-01), registro inexistente, acceso denegado, base de datos no disponible |
| **Dónde** | [`Excepciones/`](../../proyecto/src/SistemaGestionISP/Excepciones): raíz `IspException`; `AutenticacionException` (abstracta) con `UsuarioNoExistenteException`, `ContrasenaIncorrectaException` y `CuentaBloqueadaException`; además `ValidacionException`, `ClienteDuplicadoException`, `RegistroNoEncontradoException`, `AccesoDenegadoException` y `ConexionBDException` |
| **Cómo se activa** | Las lanzan los servicios (`AuthService`, `ClienteService`, `Permisos`) y los repositorios. Los repositorios traducen los errores de MySQL: 1062 → `ClienteDuplicadoException`; 1452 → `RegistroNoEncontradoException` |
| **Diseño** | Una clase por archivo, con constructores estándar (vacío, mensaje, mensaje + excepción interna) y propiedades de contexto (`IntentosRestantes`, `Identificacion`, `Campo`, `Intentos`…). Los nombres siguen el V2 §9.3 |
| **Verificación** | Consola: [`01_consola_login_y_excepciones.txt`](../../evidencias/tolerancia-fallos/01_consola_login_y_excepciones.txt) y log [`02_log_consola_login.txt`](../../evidencias/tolerancia-fallos/02_log_consola_login.txt) |

### T2 · Validación defensiva de entradas (prevención)

| | |
|---|---|
| **Falla que controla** | Datos incompletos o inválidos que llegarían a la base de datos (RNF-02) |
| **Dónde** | [`Servicios/ValidadorCliente.cs`](../../proyecto/src/SistemaGestionISP/Servicios/ValidadorCliente.cs) |
| **Reglas** | `Validar(Cliente)`: campos obligatorios y límites de longitud de las columnas; teléfono de 7 a 15 dígitos; formato de correo; fecha de registro no futura. `TryValidarIdentificacion`: cédula de 10 dígitos (provincia 01–24 o 30, tercer dígito ≤ 5, dígito verificador módulo 10) o RUC de persona natural (cédula + `001`). `ValidarEstadoServicio`: solo `Activo`, `Suspendido` o `Pendiente` |
| **Cómo se activa** | `ClienteService.Registrar()` valida **antes** de abrir la conexión. Si falla, lanza `ValidacionException` con el campo a corregir y la base no se toca |
| **Autoría** | Algoritmo de la cédula y estructura: Jefferson Olvera. Adaptado al modelo del V2 |
| **Verificación** | Consola: la cédula `1234567890` se rechaza con `[DATO INVÁLIDO]` (evidencia 01) |

### T3 · Reintentos con espera exponencial y tiempo límite (recuperación hacia adelante)

| | |
|---|---|
| **Falla que controla** | Pérdida temporal de la conexión con MySQL: servidor arrancando, corte breve de red, demasiadas conexiones (V2 Tabla 25: «Pérdida de conexión con MySQL», antes *por implementar*) |
| **Dónde** | [`Data/PoliticaReintentos.cs`](../../proyecto/src/SistemaGestionISP/Data/PoliticaReintentos.cs) (`Ejecutar<T>`, `CalcularEspera`) y [`Data/ConexionBD.cs`](../../proyecto/src/SistemaGestionISP/Data/ConexionBD.cs) (`AbrirConexion`, `EsErrorDeConexion`) |
| **Parámetros** | 3 intentos; espera base de 500 ms que se duplica (0,5 s → 1 s); `Connection Timeout` de 3 s por intento si la cadena no indica otro |
| **Qué se reintenta** | Solo fallos **transitorios**: `MySqlException` 0, 1040, 1042 y 1043, `TimeoutException` y `SocketException`. Un 1045 (acceso denegado) no se reintenta: repetir una contraseña incorrecta no la corrige |
| **Cómo se activa** | Todos los repositorios abren la conexión con `IConexionBD.AbrirConexion()`. Cada intento fallido se avisa en la consola y en el log. Al agotar los intentos se lanza `ConexionBDException` |
| **Autoría** | Algoritmo de Jefferson Olvera. Se agregaron la espera inyectable (para probar sin dormir) y el aviso por intento |
| **Verificación** | **Prueba real con MySQL detenido** (`mysqladmin shutdown`): 3 intentos registrados, mensaje `[SIN CONEXIÓN]` y la aplicación siguió abierta, con código de salida 0. Ver [`04_mysql_detenido_reintentos.txt`](../../evidencias/tolerancia-fallos/04_mysql_detenido_reintentos.txt) y [`05_log_mysql_detenido.txt`](../../evidencias/tolerancia-fallos/05_log_mysql_detenido.txt) |

### T4 · Transacciones con rollback explícito (recuperación hacia atrás)

| | |
|---|---|
| **Falla que controla** | Registros a medias: un cliente sin contrato, un contrato sin servicio, o un servicio cambiado sin su contrato (RN-02, RN-07) |
| **Dónde** | [`Repositories/ClienteRepositorioMySql.cs`](../../proyecto/src/SistemaGestionISP/Repositories/ClienteRepositorioMySql.cs) (`RegistrarConContrato`: cliente + contrato + servicio), [`Repositories/ServicioRepositorioMySql.cs`](../../proyecto/src/SistemaGestionISP/Repositories/ServicioRepositorioMySql.cs) (`CambiarEstado`: servicio + contrato) y [`Data/AyudanteSql.cs`](../../proyecto/src/SistemaGestionISP/Data/AyudanteSql.cs) (`Deshacer`) |
| **Cómo se activa** | Cualquier excepción antes de `Commit()` ejecuta `Rollback()` y se vuelve a lanzar, traducida al dominio si corresponde. Si el propio rollback falla, ese segundo error se adjunta a la excepción original (`Data["ErrorRollback"]`) en lugar de ocultarla |
| **Verificación** | Registrar el cliente `1700000019` con el plan inexistente 99 → `[NO ENCONTRADO]`. La consulta posterior confirma que **el cliente no quedó guardado** y que hay 0 contratos sin servicio ([`03_verificacion_bd_rollback_rn07.txt`](../../evidencias/tolerancia-fallos/03_verificacion_bd_rollback_rn07.txt)) |

### T5 · Captura por niveles y degradación aceptable

| | |
|---|---|
| **Falla que controla** | Que un error cierre la aplicación o muestre detalles técnicos al usuario |
| **Dónde** | [`Consola/MenuConsola.cs`](../../proyecto/src/SistemaGestionISP/Consola/MenuConsola.cs) (`EjecutarConCaptura`) y [`Program.cs`](../../proyecto/src/SistemaGestionISP/Program.cs) (`Main`, último nivel) |
| **Cómo se activa** | Orden de captura:<br>1. `ValidacionException` → qué campo corregir;<br>2. `ClienteDuplicadoException`;<br>3. `RegistroNoEncontradoException`;<br>4. `AccesoDenegadoException`;<br>5. `ConexionBDException` → «la aplicación sigue abierta»;<br>6. `IspException`;<br>7. `Exception` → mensaje genérico, con el detalle y la pila en el log.<br>`Program.Main` captura los errores de arranque, por ejemplo la falta de `ISP_DB_CONNECTION`, y devuelve el código de salida 2 |
| **Autoría** | La cadena de `catch` viene del `Program.cs` de Jefferson Olvera. Se amplió con el acceso denegado y el log |
| **Verificación** | Evidencias 01 y 04: todos los errores provocados se informaron y la consola terminó con código 0 |

### T6 · Registro de errores en archivo

| | |
|---|---|
| **Falla que controla** | La pérdida de información para el diagnóstico |
| **Dónde** | [`Infraestructura/RegistroErroresArchivo.cs`](../../proyecto/src/SistemaGestionISP/Infraestructura/RegistroErroresArchivo.cs) (implementa `IRegistroErrores`) |
| **Cómo se activa** | Escribe una línea por evento en `logs/isp_AAAAMMDD.log` con la fecha y hora, el nivel, el tipo de excepción, el mensaje y la causa; en los errores añade la pila. La carpeta `logs/` está en `.gitignore`. Si el archivo no se puede escribir, el aviso pasa a la salida de error: el fallo del log tampoco se silencia |
| **Verificación** | Evidencias 02 y 05 (copias del log generado) |

### T7 · Recuperación del almacenamiento en el prototipo web

| | |
|---|---|
| **Falla que controla** | `localStorage` dañado o bloqueado (modo privado, cuota llena) y `sessionStorage` no disponible |
| **Dónde** | `app.js`: `loadState`, `saveState` y `registrarFallo`. `auth.js`: `startSession`, `showLogin` y `setupLogin` |
| **Cómo se activa** | Si el JSON está dañado, se cargan los datos iniciales (recuperación hacia atrás). Si el almacenamiento está bloqueado, la aplicación sigue en memoria (degradación controlada). Los **5 `catch` vacíos** se reemplazaron por `registrarFallo()`, que escribe en la consola del navegador y avisa al usuario **una sola vez** por tipo de aviso |
| **Verificación** | `node --test`, 26/26 aprobadas ([`06_node_test_prototipo.txt`](../../evidencias/tolerancia-fallos/06_node_test_prototipo.txt)): pruebas «datos dañados…», «si el navegador bloquea el guardado…» y «si sessionStorage falla…» |

### T8 · Inicio de sesión con bloqueo tras tres intentos (C# y prototipo)

| | |
|---|---|
| **Falla que controla** | Ataques de fuerza bruta sobre las contraseñas (RNF-05) y contraseñas almacenadas en texto plano (RNF-03) |
| **Dónde (C#)** | [`Servicios/AuthService.cs`](../../proyecto/src/SistemaGestionISP/Servicios/AuthService.cs) (`Autenticar`, `Desbloquear`), [`Servicios/VerificadorClavePbkdf2.cs`](../../proyecto/src/SistemaGestionISP/Servicios/VerificadorClavePbkdf2.cs) y [`Repositories/UsuarioRepositorioMySql.cs`](../../proyecto/src/SistemaGestionISP/Repositories/UsuarioRepositorioMySql.cs). Columnas `intentos_fallidos` y `bloqueada` del **CC-01, ya aplicado** en `base_datos_isp.sql` |
| **Dónde (prototipo)** | `auth.js`: `autenticar`, las clases `AutenticacionError`, `UsuarioNoExistenteError`, `ContrasenaIncorrectaError` y `CuentaBloqueadaError`, y `mostrarErrorIngreso`. Los intentos se guardan en `localStorage` y sobreviven a una recarga. El botón «Restaurar» del Administrador desbloquea las cuentas |
| **Cómo se activa** | Cada contraseña incorrecta suma un intento. Al **tercero** la cuenta queda bloqueada, y sigue bloqueada aunque después se escriba la clave correcta. Un ingreso correcto reinicia el contador. Solo un Administrador puede desbloquear la cuenta (`AccesoDenegadoException` para los demás roles) |
| **Decisión de seguridad (V2 §9.3)** | El usuario inexistente y la contraseña incorrecta muestran **el mismo mensaje** («Usuario o contraseña incorrectos»), para no revelar qué cuentas existen. La excepción concreta queda en el log. La cuenta bloqueada **sí** se informa, porque el usuario debe pedir el desbloqueo. Por eso las excepciones están diferenciadas internamente, aunque el mensaje visible para los dos primeros casos sea el mismo |
| **Hash** | PBKDF2-SHA256 con sal aleatoria de 16 bytes, 100 000 iteraciones y comparación en tiempo constante. Sustituye al `SHA2()` sin sal del script original |
| **Verificación** | Consola (evidencia 01): usuario inexistente → log `UsuarioNoExistenteException`; 2 contraseñas incorrectas → `ContrasenaIncorrectaException` con 2 y 1 intentos restantes; 3.ª → `CuentaBloqueadaException`; clave correcta con la cuenta bloqueada → sigue bloqueada; el Técnico no puede desbloquear; el Administrador sí; después el Cajero ingresa. La base de datos muestra los contadores en 0 (evidencia 03). Prototipo: 5 pruebas `auth:` nuevas en `node --test` |

### T9 · Escape de HTML en el prototipo (prevención de XSS)

| | |
|---|---|
| **Falla que controla** | Inyección de código (XSS): un nombre o una descripción con `<script>` o `onerror=` se ejecutaba al dibujarse con `innerHTML` |
| **Dónde** | `app.js` (`escaparHtml`), usado en las interpolaciones de datos de `app.js` (52), `forms.js` (33) y `auth.js` (5) |
| **Verificación** | Pruebas «escaparHtml neutraliza…» y «la tabla de clientes muestra como texto un nombre con HTML malicioso». El prototipo carga en Chrome headless ([`07_prototipo_chrome_headless.txt`](../../evidencias/tolerancia-fallos/07_prototipo_chrome_headless.txt)) |

### T10 · Tolerancia a fallos en la aplicación web (05/12/2026)

| | |
|---|---|
| **Falla que controla** | Los mismos fallos de T1–T6, ahora en una aplicación web: datos inválidos en formularios, reglas de negocio violadas, accesos sin permiso, registros inexistentes, base de datos caída y errores inesperados, sin que el usuario vea trazas ni datos internos |
| **Dónde** | [`Infraestructura/ControladorBase.cs`](../../proyecto/src/SistemaGestionISP.Web/Infraestructura/ControladorBase.cs) (`Ejecutar`), [`Infraestructura/FiltroExcepciones.cs`](../../proyecto/src/SistemaGestionISP.Web/Infraestructura/FiltroExcepciones.cs) (`Traducir`), [`Controllers/ErrorController.cs`](../../proyecto/src/SistemaGestionISP.Web/Controllers/ErrorController.cs) y [`Program.cs`](../../proyecto/src/SistemaGestionISP.Web/Program.cs) |
| **Niveles** | 1) **Prevención:** DataAnnotations en los modelos de vista y validación en el servidor (`ModelState`), además de la del servicio. 2) **Errores corregibles** (`ValidacionException`, `ReglaNegocioException`, duplicados, registro inexistente): `ControladorBase.Ejecutar` los devuelve al formulario junto al campo. 3) **Filtro global** `FiltroExcepciones`: `AccesoDenegadoException` → 403, `RegistroNoEncontradoException` → 404, `ConexionBDException` → **503** «Base de datos no disponible», otras del dominio → 400, cualquier otra → 500 con un **código de referencia**. 4) **Fuera de MVC:** `UseExceptionHandler` y `UseStatusCodePagesWithReExecute` → `ErrorController` |
| **Registro** | Cada error se registra en `logs/` (T6) con el método, la ruta, el usuario y la referencia; los rechazos del usuario como ADVERTENCIA y los 500/503 como ERROR con la traza |
| **Seguridad asociada** | Token anti-CSRF en todo POST, cookie `HttpOnly` y `SameSite=Strict`, `returnUrl` solo local y cabeceras `X-Content-Type-Options` y `X-Frame-Options` |
| **Verificación** | Pruebas `CuentaWebTests` (503 sin traza, 404, sin token → 400) y `FiltroExcepcionesTests`. **Prueba real con MySQL detenido:** 3 reintentos en el log y página 503 amigable ([`06_recorrido_mysql_detenido.txt`](../../evidencias/web/06_recorrido_mysql_detenido.txt), [`07_log_web.txt`](../../evidencias/web/07_log_web.txt), [captura](../../evidencias/web/capturas/31_mysql_detenido_503.png)). Durante la preparación de las evidencias, un dato dañado en la base provocó una página 500 amigable y el log registró la causa exacta (INC-07 del plan de pruebas) |

## 3. Matriz de fallos actualizada (V2 Tabla 25)

| Fallo potencial | Técnica | Componente | Verificación | Estado V2 → ahora |
|---|---|---|---|---|
| Datos guardados corruptos o ausentes | Recuperación hacia atrás | `app.js · loadState()` | Pruebas `app:` y `tolerancia:` | Implementado → Implementado y registrado |
| Formulario incompleto o con tipos erróneos | Prevención | Formularios · `ValidadorCliente` | CLI-01…; evidencia 01 | Implementado → también en C# |
| Acceso a un módulo no autorizado | Detección | `canView()` · `Permisos.Exigir()` | AUTH-06/-08/-10; evidencia 01 | Implementado → también en el servidor |
| Credenciales inválidas | Excepciones propias | `AuthService` · `autenticar()` | Evidencia 01; pruebas `auth:` | Parcial → **Implementado** |
| Tres intentos fallidos de ingreso | Bloqueo de cuenta | `AuthService` · `usuarios` (CC-01) | Evidencias 01 y 03; pruebas `auth:` | Por implementar → **Implementado** |
| Pérdida de conexión con MySQL | Reintento, tiempo límite, registro y mensaje | `PoliticaReintentos` · `ConexionBD` | Evidencias 04 y 05 | Por implementar → **Implementado** |
| Operación a medias en la base de datos | Transacción con rollback | Repositorios | Evidencia 03 | — → **Implementado** |
| Cliente duplicado (RN-01) | Traducción 1062 → excepción del dominio | `ClienteRepositorioMySql` | Evidencia 01 | — → **Implementado** |
| Configuración ausente (`ISP_DB_CONNECTION`) | Detección temprana | `ConexionBD` · `Program.Main` | Código de salida 2 con instrucciones | — → **Implementado** |
| Código malicioso en los datos (XSS) | Escape de HTML | `escaparHtml()` | Pruebas `seguridad:` | — → **Implementado** |

## 4. Pruebas automatizadas que verifican cada técnica

Ejecución del 03/12/2026: `dotnet test` **98/98** (90 unitarias + 8 de integración contra MySQL) y `node --test` **26/26**. Las salidas y el resultado por prueba están en [`evidencias/pruebas/`](../../evidencias/pruebas/). Los casos están documentados en el [plan de pruebas final](Plan_de_Pruebas_GrupoD_Final.pdf).

| Técnica | Clase de pruebas (proyecto/tests/SistemaGestionISP.Tests) | Casos del plan |
|---|---|---|
| T1 Excepciones propias | `ReglasYPermisosTests.Excepciones_*`, `AuthServiceTests` | TC-TF-07, TC-AUTH-11 a TC-AUTH-18 |
| T2 Validación defensiva | `ValidadorClienteTests`, `ClienteServiceTests.Registrar_DatoInvalido*` | TC-CLI-04, TC-CLI-05, TC-CLI-07 |
| T3 Reintentos y tiempo límite | `PoliticaReintentosTests`, `ConexionBDTests` (incluye un servidor inalcanzable real) | TC-TF-01 a TC-TF-05 |
| T4 Transacción con rollback | `RepositoriosMySqlTests.RegistrarConContrato_PlanInexistente_HaceRollbackYNoDejaElCliente` (integración) | TC-INT-02 |
| T5 Captura por niveles | Evidencias de consola 01 y 04 (la consola interactiva no tiene pruebas automatizadas) | TC-TF-M1, TC-TF-M2 |
| T6 Registro de errores | `RegistroErroresArchivoTests` | TC-TF-06 |
| T7 Almacenamiento del prototipo | `prototipo.test.cjs`: pruebas `tolerancia:` y `auth: si sessionStorage falla…` | — |
| T8 Bloqueo tras 3 intentos | `AuthServiceTests`, `RepositoriosMySqlTests.AuthService_ConMySql_*`, `VerificadorClavePbkdf2Tests`; prototipo: 5 pruebas `auth:` | TC-AUTH-12 a TC-AUTH-19, TC-INT-06 |
| T9 Escape de HTML | `prototipo.test.cjs`: pruebas `seguridad:` | — |

## 5. Cómo reproducir las pruebas

```powershell
# 1. Base de datos (repetible) y variable de conexión
mysql -u root -p < proyecto/database/base_datos_isp.sql
$env:ISP_DB_CONNECTION = "Server=localhost;Database=isp_gestion_db;Uid=USUARIO;Pwd=CLAVE;"
# 2. Consola: opción 6 «Iniciar sesión»
dotnet run --project proyecto/src/SistemaGestionISP
#    noexiste / x                    -> Usuario o contraseña incorrectos (log: UsuarioNoExistenteException)
#    cajero / mala (x2)              -> Usuario o contraseña incorrectos (log: ContrasenaIncorrectaException, quedan 2 y 1)
#    cajero / mala (3.ª)             -> [CUENTA BLOQUEADA] ...
#    admin / admin123, opción 7, cajero -> cuenta desbloqueada
# 3. Detener MySQL y repetir la opción 6 -> 3 reintentos y [SIN CONEXIÓN]; la consola sigue abierta
# 4. Pruebas automatizadas
node --test proyecto/tests/prototipo.test.cjs
dotnet test proyecto/SistemaGestionISP.sln
```

## Referencias

*Tomadas de la lista de referencias del documento maestro V2.*

Martin, R. C. (2012). *Código limpio: Manual de estilo para el desarrollo ágil de software*. Anaya Multimedia.

Pressman, R. S. (2013). *Ingeniería del software: Un enfoque práctico*. McGraw-Hill.

Sommerville, I. (2011). *Ingeniería del software* (9.ª ed.). Pearson Educación.
