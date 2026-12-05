# Code Smells y Refactorización — ISP Manager (Grupo D)

**Proyecto:** Sistema de Gestión de Clientes, Planes y Facturación para ISP · **Grupo D** · Construcción de Software (611)

**Revisiones:**
- **25/11/2026:** Avance 2, por Gutiérrez Muñoz Alan Daniel (`@AlanDaniel-arch`).
- **03/12/2026:** cierre de la Unidad 1, con el estado actualizado después de las fases de compilación, tolerancia a fallos, pruebas e implementación de módulos.
- **05/12/2026:** aplicación ASP.NET Core MVC y RF pendientes (CC-11): olores de la capa web en la [sección 3.1](#31-olores-de-la-aplicación-web-05122026).

**Documento base:** [Diseño Detallado v2](Diseno_Detallado_GrupoD_v2.pdf) (documento maestro), §7.3, Tabla 20. Este archivo amplía esa tabla con evidencia y con lo aplicado en el código.

**Referencias:** Fowler (2018), *Refactoring* (2.ª ed.) · Martin (2012), *Código limpio* · principios SOLID.

> **Cómo leer este documento.**
> - **Códigos:** los olores de la Tabla 20 del V2 conservan su redacción (**V2-1 … V2-8**). Los hallazgos propios se marcan **E** (C#), **J** (prototipo) y **D** (base de datos); los detectados en esta revisión, **N**.
> - **Columna «25/11»:** el estado que se publicó en el Avance 2.
> - **Columna «03/12»:** el estado actual, con la técnica de Fowler aplicada y su evidencia.

## 1. Catálogo de la Tabla 20 del V2

| Código | Code smell | Técnica (Fowler) | 25/11 | 03/12 — estado actual y evidencia |
|:-:|---|---|:-:|---|
| V2-1 | Clase o archivo grande (*Large Class*): `app.js` genera cinco vistas | *Extract Class*, *Move Function* | Parcial | **Parcial.** En C#, una clase por responsabilidad: 8 repositorios, 8 servicios, `EntradaConsola` separada de `MenuConsola`. El prototipo `app.js` sigue grande (703 líneas tras agregar `escaparHtml` y `registrarFallo`); se resuelve con una vista Razor por módulo (U2) |
| V2-2 | Datos globales (`state`, `currentUser`) | *Encapsulate Variable* | Pendiente | **Pendiente en el prototipo** (se reemplaza por la sesión del servidor en MVC). En C# no hay estado global: la sesión vive en `MenuConsola.sesion` y las dependencias se inyectan |
| V2-3 | Obsesión por primitivos (estados como cadenas, 37 veces) | *Replace Primitive with Object* | Pendiente | ✅ **Corregido en C#.** Enums `EstadoContrato`, `EstadoPlan`, `EstadoServicio`, **`EstadoFactura`**, **`EstadoTicket`**, `EstadoEquipo`, `MetodoPago` y `RolUsuario`. `TextoBaseDatos` traduce los valores con espacios o tildes («En proceso», «Depósito») sin cadenas mágicas. Prototipo: pendiente |
| V2-4 | Código duplicado en los modales | *Extract Function* / vistas parciales | Pendiente | **Pendiente** (vistas parciales Razor en U2) |
| V2-5 | Excepciones silenciadas (5 `catch (e) {}`) | Registrar y avisar; excepciones propias | Pendiente | ✅ **Corregido.** Los 5 bloques usan `registrarFallo()`, que registra y avisa. En C# no hay ningún `catch` vacío. Verificación: el `grep` de catch vacíos devuelve 0 (ver [`Tolerancia_a_Fallos.md`](../semana-06_T1_entrega-parcial/Tolerancia_a_Fallos.md)) |
| V2-6 | Contraseñas en texto plano en `auth.js` | *Move Field* a `usuarios.clave_hash` | Parcial | **Corregido en C#; parcial en el prototipo.** C# valida contra `clave_hash` con PBKDF2 y sal. El prototipo conserva las claves de demostración visibles a propósito (V2 Tabla 27) |
| V2-7 | Códigos con `length + 1` | *Substitute Algorithm* | Pendiente | ✅ **Corregido en C#** para contratos, servicios, facturas, pagos, equipos y solicitudes: el código se deriva del AUTO_INCREMENT (`AyudanteSql.AsignarCodigo`). Además se corrigió el truncamiento de `LPAD` desde el id 1000 (INC-02). Prototipo: pendiente |
| V2-8 | Dato redundante `pagos.id_cliente` | Reestructuración de datos | Pendiente | **Mitigado.** La columna se mantiene (cambiar el esquema es decisión de U2), pero `FacturaRepositorioMySql.RegistrarPago` copia el cliente desde la factura. Una prueba de integración verifica 0 pagos incoherentes |

## 2. Hallazgos propios

| Código | Code smell | Técnica | Estado al 03/12 |
|:-:|---|---|:-:|
| E1 | Dependencia de clase concreta (`new ConexionBD()`) | *Extract Interface* `IConexionBD` | ✅ |
| E2 | Secreto en el código (`Pwd=root`) | Variable de entorno | ✅ Completo: se eliminó también la cadena por defecto. Sin `ISP_DB_CONNECTION` la app explica cómo configurarla |
| E3 | *Large Class* `GestionISPService` | *Extract Class* (un repositorio por tabla) | ✅ |
| E4 | *Long Method* `Main` / número mágico | *Extract Method*; tabla de despacho | ✅ |
| E5 | Código duplicado en comandos SQL | `AyudanteSql.Crear` / `LeerTexto` | ✅ |
| E6 | Varias clases en un archivo | *Move Class* | ✅ (se mantuvo también en las excepciones y los modelos nuevos) |
| E7 | Esquema distinto al diseño | Adopción de `isp_gestion_db` | ✅ |
| J1 | XSS: `innerHTML` sin escapar | `escaparHtml()` | ✅ 90 interpolaciones escapadas y 2 pruebas `seguridad:` |
| J2 | *Long Method* (`exportPDF`, `renderDashboard`) | *Extract Method* | ⏳ Pendiente |
| J3 | Datos personales en `CONTACTO` y en el script SQL | Datos genéricos | ⏳ Se corrige en el PR de repositorio profesional (fase 6). Ojo: siguen en el historial de Git |
| J4 | Nombres de archivo erróneos | *Rename* | ✅ |
| D1 | Dos esquemas | Script único | ✅ |
| D2 | `SHA2` sin sal | PBKDF2-SHA256 con sal (`VerificadorClavePbkdf2`) | ✅ |
| D3 | Bloqueo de cuentas no modelado | Cambio CC-01 | ✅ Aplicado en `base_datos_isp.sql` |

## 3. Olores nuevos detectados en esta revisión

| Código | Code smell | Dónde | Técnica | Estado |
|:-:|---|---|---|:-:|
| N1 | Código duplicado: la generación del código visible (`CONCAT` + `LPAD` + lectura) se repetía en 5 repositorios | `*RepositorioMySql` | *Extract Function* → `AyudanteSql.AsignarCodigo` | ✅ Aplicado |
| N2 | *Long Parameter List*: la función extraída necesitaba 7 cadenas | `AsignarCodigo` | *Introduce Parameter Object* → `FormatoCodigo` (record con una instancia por tabla) | ✅ Aplicado |
| N3 | *Switch Statements*: el menú crecía con un `switch` de 17 casos | `MenuConsola.Despachar` | *Replace Conditional with Polymorphism* (tabla de despacho `Dictionary<OpcionMenu, Action>`) | ✅ Aplicado |
| N4 | *Large Class*: la consola concentra 17 opciones (≈400 líneas) | `MenuConsola` | *Extract Class* (`EntradaConsola`). El 05/12/2026 la presentación principal pasó a ASP.NET Core MVC con **un controlador por módulo**; la consola queda como herramienta de verificación | ✅ Resuelto en la web |
| N5 | Excepciones de dominio casi idénticas (`ClienteDuplicadoException` y `RegistroDuplicadoException`) | `Excepciones/` | Se mantienen separadas a propósito: RN-01 tiene un mensaje propio para el foro y la consola | Aceptado |

### 3.1 Olores de la aplicación web (05/12/2026)

Revisión de lo agregado en los PR de la aplicación web y de los RF pendientes. Los códigos **W** son de esta revisión.

| Código | Code smell | Dónde | Técnica (Fowler, 2018) | Estado |
|:-:|---|---|---|:-:|
| W1 | Lógica condicional en SQL (`@p IS NULL OR col = @p`) repetida en dos repositorios. Además de ser un olor, era un **defecto**: con `@p = NULL`, MySQL 8 lanza el error 1267 (mezcla de colaciones) según la conexión del pool. Lo detectaron las pruebas de integración | `ClienteRepositorioMySql`, `FacturaRepositorioMySql` | *Substitute Algorithm*: el `WHERE` se arma solo con los filtros pedidos | ✅ Aplicado |
| W2 | Código duplicado: cada acción `POST` repetía la misma cadena de `catch` para devolver los errores del dominio al formulario | Controladores M1–M4 | *Extract Superclass* + *Pull Up Method* → `ControladorBase.Ejecutar` (con un diccionario campo del dominio → propiedad del formulario) | ✅ Aplicado |
| W3 | Riesgo de duplicar la matriz de permisos en la web (roles escritos a mano en cada `[Authorize(Roles = …)]`) | Controladores | *Reuse*: `PermisoAttribute` consulta la misma `Permisos` de la consola (V2 Tabla 10); una sola fuente de verdad | ✅ Evitado |
| W4 | Cadenas mágicas del menú repetidas en la barra y en el inicio | `_Layout`, `Inicio/Index` | *Extract Variable* a nivel de módulo → `Navegacion.Entradas` | ✅ Aplicado |
| W5 | *Data Clumps*: los formularios copiaban campo a campo entre la vista y el modelo del dominio | Controladores | *Move Function*: cada modelo de vista tiene `Desde(...)` y `A...()` | ✅ Aplicado |
| W6 | Código duplicado en las pruebas: el generador de cédulas válidas se iba a copiar en cada clase de integración | `Integracion/` | *Extract Function* → `DatosUnicos` | ✅ Aplicado |
| W7 | Consulta ineficiente: `EquipoService.Obtener` y `CatalogoService.SugerirCodigoPlan` leen la lista completa para tomar un elemento | `Servicios/` | *Replace Query* con un `Obtener(id)` en el repositorio | 🟡 Pendiente (U2); aceptable con el volumen del primer parcial |
| W8 | *Primitive Obsession* heredada: `ClienteResumen.EstadoContrato` es texto y la vista lo compara con `"Activo"` | `Models/ClienteResumen.cs` | *Replace Primitive with Object* (`EstadoContrato?`) | 🟡 Pendiente (U2) |

## 4. Antes y después (fragmentos)

**V2-5 · Excepciones silenciadas** (`app.js`, `saveState`):

```js
// Antes
try { localStorage.setItem(STORAGE_KEY, JSON.stringify(state)); } catch (e) {}

// Después: se registra y se avisa una sola vez; la app sigue en memoria (degradación controlada)
try {
  localStorage.setItem(STORAGE_KEY, JSON.stringify(state));
} catch (e) {
  registrarFallo('No se pudo guardar en localStorage', e,
    'No se pudieron guardar los cambios en este navegador; se mantendrán solo hasta cerrar la página.');
}
```

**J1 · XSS** (`app.js`, `renderClientes`):

```js
// Antes:   <p class="font-medium">${c.nombre}</p>
// Después: <p class="font-medium">${escaparHtml(c.nombre)}</p>
```

**N1 + N2 · Generación de códigos** (antes, repetido en cada repositorio):

```csharp
// Antes (FacturaRepositorioMySql, y casi igual en Equipo, Soporte y Cliente)
AsignarCodigo(conn, tx, "facturas", "id_factura", "codigo_factura", "FAC", idFactura, "fecha_emision");

// Después: una función compartida y un objeto de parámetros
string codigo = AyudanteSql.AsignarCodigo(conn, tx, FormatoCodigo.Factura, idFactura);
```

**V2-3 · Obsesión por primitivos** (estados de factura y de soporte):

```csharp
// Antes (prototipo): if (f.estado !== 'Pagada') ... ;  t.estado === 'Abierto' ? 'En proceso' : ...
// Después (C#):
if (factura.Estado == EstadoFactura.Pagada) throw new ReglaNegocioException("RN-05", "...");
var siguiente = solicitud.Estado.Siguiente() ?? throw new ReglaNegocioException("RN-06", "...");
```

**E2 · Secreto en el código** (`ConexionBD`):

```csharp
// Antes: private const string CadenaPorDefecto = "Server=localhost;...;Uid=root;Pwd=root;";
// Después: sin valor por defecto; si falta ISP_DB_CONNECTION se lanza ConexionBDException con instrucciones.
```

## 5. SOLID después de la revisión

| Principio | Capa C# (03/12/2026) | Prototipo web |
|---|---|---|
| **S** | ✅ Un servicio por módulo (`ClienteService`, `FacturaService`, `EquipoService`, `SoporteService`, `CatalogoService`, `ContactoService`, `PanelService`, `AuthService`); repositorios solo con SQL; **un controlador por módulo** en la web, sin reglas de negocio; el PDF y el QR en clases propias (`ReporteFacturacionPdf`, `CodigoQr`) | ⚠️ `app.js` mezcla estado, vistas y PDF |
| **O** | ✅ Una regla nueva o un estado nuevo = un valor de enum o una clase nueva. `IVerificadorClave` permite cambiar el algoritmo de hash sin tocar `AuthService` | ⚠️ `badge()` y `can()` se editan por cada estado o rol |
| **L** | ✅ Los dobles en memoria (`Dobles/`) sustituyen a los repositorios MySQL en 112 pruebas unitarias sin cambiar el comportamiento de los servicios | n/a |
| **I** | ✅ `IConsultaFacturas` (lectura) separada de `IRegistroFacturas` (escritura), como pide el V2 (Tabla 19) | n/a |
| **D** | ✅ Servicios y repositorios reciben interfaces por constructor; raíces de composición: `Program.Componer` (consola) y `ComposicionServicios` con el contenedor de ASP.NET Core (web). Las pruebas web reemplazan los repositorios MySQL por dobles sin tocar los controladores | ⚠️ Acceso directo a `state` global |

## 6. Verificación

- [x] `node --test proyecto/tests/prototipo.test.cjs` → **26/26** (`evidencias/pruebas/03_node_test_prototipo.txt`).
- [x] `dotnet build proyecto/SistemaGestionISP.sln` → **0 errores, 0 advertencias**, con documentación XML obligatoria.
- [x] `dotnet test` → **126/126** (112 unitarias + 14 de integración contra MySQL), cobertura de líneas **69,3 %** (`evidencias/pruebas/`).
- [x] Regresión después de la refactorización N1/N2: la misma batería completa sigue aprobada.
- [x] **05/12/2026**, después de W1–W6: `dotnet test` → **226/226** (unitarias, web con `WebApplicationFactory` e integración contra MySQL), cobertura de líneas **81,5 %** (`evidencias/web/08_dotnet_test_completo.txt`, `09_cobertura_completa.txt`); recorrido de la web con Playwright: 23 verificaciones (`evidencias/web/05_recorrido_playwright.txt`).

## 7. Pendientes para la Unidad 2 (mantenimiento perfectivo y preventivo)

1. ~~V2-1, V2-2, V2-4 y N4: reingeniería del prototipo a ASP.NET Core MVC~~ → **hecho el 05/12/2026** (`proyecto/src/SistemaGestionISP.Web`). Queda decidir si el prototipo se retira o se conserva como demostración.
2. J2: *Extract Method* en `exportPDF` y en las funciones de render.
3. V2-8: decidir si se elimina `pagos.id_cliente` (reestructuración de datos, con su CC-NN).
4. V2-6 y V2-7 en el prototipo: quedan como referencia de demostración hasta su retiro.
5. W7 y W8 (sección 3.1).
