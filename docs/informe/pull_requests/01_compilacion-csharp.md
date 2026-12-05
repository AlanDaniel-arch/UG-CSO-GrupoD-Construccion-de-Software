## Qué cambia
- **Consola C# robusta.** `Console.Clear()` y `Console.ReadKey()` solo se usan en una consola real. Antes, `dotnet run` con la salida redirigida terminaba con `IOException` (ver `evidencias/inicial/dotnet_run_menu.txt`). El fin de la entrada equivale a «Salir» y se descarta la marca BOM.
- **Bug de códigos.** `LPAD(id, 3, '0')` truncaba los ids ≥ 1000 (`1000` → `100`), así que los códigos `CTR-…` y `SRV-…` chocaban (ERROR 1062). Ahora se usa `GREATEST(3, CHAR_LENGTH(id))`.
- **V2 §7.1.**
  - Cada `.cs` tiene un comentario de propósito.
  - `GenerateDocumentationFile` está activo: si falta un comentario XML de un miembro público, el compilador lo avisa. Se documentaron los 39 que faltaban.
- **`proyecto/SistemaGestionISP.sln`.**
- **Script SQL repetible.** `DROP DATABASE IF EXISTS` + `CREATE DATABASE`; el esquema V2 no cambia.
- **README.** Pasos con la solución y nota de que el script es repetible.

## Por qué
Requisitos «código comentado» y «cómo abrir en el IDE», y la Fase 1 del plan de cierre de la U1: el C# debía compilar y probarse con MySQL.

## Cómo se probó (salidas en `evidencias/compilacion/`)
- `01`: `dotnet build proyecto/SistemaGestionISP.sln` termina con **0 errores y 0 advertencias** (con la documentación XML obligatoria).
- `02`: `base_datos_isp.sql` se ejecutó **dos veces seguidas** con código de salida 0 y 10 tablas con datos.
- `03`: `dotnet run` con todas las opciones del menú:
  - listar, planes y servicios;
  - cambiar estado con RN-07;
  - registrar un cliente (`CTR-2026-004`);
  - duplicado (RN-01), servicio inexistente, estado inválido y opción inválida;
  - salir con código 0.
- `04`: con `AUTO_INCREMENT=1000` se obtuvieron los códigos `CTR-2026-1000` y `CTR-2026-1001`, distintos (antes ambos eran `CTR-2026-100`).

Entorno: Windows 11, .NET SDK 8.0.428, MySQL 8.0.44 local; la cadena de conexión se pasa por `ISP_DB_CONNECTION`.

## Revisión sugerida
@aa1218-a (autor del código base) y @jeydevs: verificar la compilación en otra máquina.

Base: `alan/inventario-inicial`.
