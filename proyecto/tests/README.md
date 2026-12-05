# Pruebas del proyecto

Hay cuatro baterías de pruebas, todas ejecutables con un solo comando desde la raíz del repositorio (RNF-09).

| Batería | Qué cubre | Comando | Resultado al 05/12/2026 |
|---|---|---|---|
| **Prototipo web** ([`prototipo.test.cjs`](prototipo.test.cjs)) | Inicio de sesión, permisos, **bloqueo tras 3 intentos**, persistencia, recuperación ante almacenamiento dañado o bloqueado, **escape de HTML** y formularios de los 4 módulos | `node --test proyecto/tests/prototipo.test.cjs` (Node.js 22+) | 26/26 aprobadas |
| **C# unitarias** ([`SistemaGestionISP.Tests/Unitarias`](SistemaGestionISP.Tests/Unitarias)) | `AuthService` y sus 3 excepciones, hash PBKDF2, `ValidadorCliente`, servicios de los 4 módulos (RN-03 a RN-07) y de RF-06 a RF-10, RF-23 y RF-24, reintentos, conexión, permisos y log | `dotnet test proyecto/SistemaGestionISP.sln --filter "Categoria!=Integracion"` | 150/150 aprobadas |
| **C# web** ([`SistemaGestionISP.Tests/Web`](SistemaGestionISP.Tests/Web)) | Aplicación ASP.NET Core MVC real en memoria (`WebApplicationFactory`) con repositorios dobles: ingreso y sus 3 excepciones, bloqueo y desbloqueo, 403 por rol, anti-CSRF, validación, páginas 404/503 sin detalles internos y un flujo por módulo (M1–M4, PDF, QR y panel) | Incluida en el comando anterior | 50/50 aprobadas |
| **C# integración** ([`SistemaGestionISP.Tests/Integracion`](SistemaGestionISP.Tests/Integracion)) | Repositorios y `AuthService` contra MySQL real: transacción y **rollback**, RN-01, RN-05 (doble pago), RN-07, bloqueo persistente, equipos, soporte, RF nuevos y **6 flujos web de punta a punta** | `dotnet test proyecto/SistemaGestionISP.sln` con `ISP_DB_CONNECTION_PRUEBAS` definida | 26/26 aprobadas |

Además, los **27 casos funcionales** del prototipo (ejecución manual en el navegador) están en [`plan_de_pruebas.md`](plan_de_pruebas.md). El plan completo en Word/PDF está en [`unidad-1/semana-05_T1_avance-3-plan-de-pruebas`](../../unidad-1/semana-05_T1_avance-3-plan-de-pruebas). Las salidas de ejecución y la cobertura se guardan en [`evidencias/web/`](../../evidencias/web/) (05/12/2026: 226/226, 81,5 % de líneas) y [`evidencias/pruebas/`](../../evidencias/pruebas/) (03/12/2026). El recorrido de la web con cada rol se automatiza con [`docs/herramientas/capturas_web.cjs`](../../docs/herramientas/capturas_web.cjs) (Playwright).

## Pruebas del prototipo

Las pruebas cargan cada script en un contexto aislado de `node:vm`, con un DOM y un almacenamiento simulados; las funciones de los otros scripts se reemplazan por dobles de prueba. La validación nativa del navegador y la visibilidad real de los controles se verifican en las pruebas funcionales.

## Pruebas de C# (xUnit)

- **Dobles de prueba:** [`Dobles/`](SistemaGestionISP.Tests/Dobles) implementa en memoria las interfaces de repositorio (usuarios, clientes, facturación, equipos, soporte y catálogo). Los servicios se prueban sin MySQL, porque dependen de las interfaces (principio de sustitución de Liskov, V2 §7.2).
- **Reintentos sin esperas reales:** `PoliticaReintentos` recibe la función de espera por constructor; las pruebas comprueban las esperas de 500 ms y 1000 ms sin dormir.
- **Integración:**
  - las pruebas marcadas con `[Trait("Categoria","Integracion")]` crean la base **`isp_gestion_test`** con el script oficial, así nunca tocan `isp_gestion_db`;
  - toman el servidor de la variable `ISP_DB_CONNECTION_PRUEBAS`. Si no está definida, se informan como **omitidas**, nunca como aprobadas.

```powershell
# Solo unitarias (no necesita MySQL; es lo que ejecuta el CI)
dotnet test proyecto/SistemaGestionISP.sln --filter "Categoria!=Integracion"

# Todas, incluida la integración (el usuario necesita permiso para crear la base isp_gestion_test)
$env:ISP_DB_CONNECTION_PRUEBAS = "Server=localhost;Uid=USUARIO;Pwd=CLAVE;"
dotnet test proyecto/SistemaGestionISP.sln --collect:"XPlat Code Coverage"
```

**Cobertura** (coverlet, ejecución completa del 03/12/2026): 69,3 % de líneas en total. Las capas de servicios y de datos superan el 90 %; la consola interactiva no tiene pruebas automatizadas y se verifica con las evidencias de [`evidencias/tolerancia-fallos/`](../../evidencias/tolerancia-fallos/). Detalle en [`04_cobertura_resumen.txt`](../../evidencias/pruebas/04_cobertura_resumen.txt).
