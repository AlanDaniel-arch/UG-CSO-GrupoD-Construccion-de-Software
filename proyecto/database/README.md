# Base de datos del proyecto

**Una sola base de datos para todo el proyecto:** `isp_gestion_db` (MySQL 8.0, `utf8mb4`), con **10 tablas**. Está definida en el documento maestro V2 (§6.4 y Anexo B) y la usan tanto el prototipo como la implementación en C#.

| Archivo | Para qué sirve |
|---|---|
| [`base_datos_isp.sql`](base_datos_isp.sql) | Crea la base `isp_gestion_db`, sus 10 tablas y los datos de demostración. **Es el único script oficial.** |
| [`cambios/CC-01_bloqueo_cuentas.sql`](cambios/CC-01_bloqueo_cuentas.sql) | Cambio CC-01 (bloqueo de cuentas). **Aplicado el 03/12/2026**: las columnas `intentos_fallidos` y `bloqueada` ya están en `usuarios`. Se conserva como registro del control de cambios; **no ejecutarlo**. |

## Cómo crearla

- *MySQL Workbench:* `File → Open SQL Script…` → `proyecto/database/base_datos_isp.sql` → botón del rayo.
- *Terminal:* `mysql -u root -p < proyecto/database/base_datos_isp.sql`

Debe quedar el esquema `isp_gestion_db` con 10 tablas: `usuarios`, `clientes`, `planes`, `contratos`, `equipos`, `facturas`, `pagos`, `servicios`, `soporte_tecnico`, `configuracion_contacto`.

> El script **es repetible** desde el 03/12/2026: empieza con `DROP DATABASE IF EXISTS isp_gestion_db;` y recrea todo. **Cada ejecución borra los datos registrados** y deja solo los de demostración. Evidencia: [`evidencias/compilacion/`](../../evidencias/compilacion/).

## Historia (por qué hay un solo script)

Hasta el 25/11/2026 existían dos esquemas: `isp_gestion` (5 tablas, de la primera versión en consola) e `isp_gestion_db` (10 tablas, del prototipo). El documento maestro V2 adoptó el segundo, por lo que el primero se retiró y el código C# se adaptó. Detalle en [`NOTAS_PARA_EL_EQUIPO.md`](../../NOTAS_PARA_EL_EQUIPO.md).

## Usuarios de demostración

Las contraseñas de los 5 usuarios de demostración (`<usuario>123`, documento maestro Tabla 27) se guardan con **PBKDF2-SHA256 con sal** (CC-06), no en texto plano ni con `SHA2` sin sal. Para generar el hash de otra contraseña:

```bash
dotnet run --project proyecto/src/SistemaGestionISP -- --generar-hash NUEVA_CLAVE
```

Una prueba automatizada (`VerificadorClavePbkdf2Tests.DatosIniciales_DelScriptSql_VerificanLasClavesDeDemostracion`) comprueba que los hashes del script corresponden a sus claves.

## Base de prueba

Las pruebas de integración crean **`isp_gestion_test`** con este mismo script (cambiando solo el nombre de la base), así nunca borran `isp_gestion_db`. Ver [`proyecto/tests/README.md`](../tests/README.md).
