# Evidencias de la aplicación web (ASP.NET Core MVC) — 05/12/2026

Salidas reales de la sesión del 05/12/2026 (CC-11). Ningún archivo contiene la cadena de conexión.

| Archivo | Qué demuestra |
|---|---|
| [`01_dotnet_test_web_base.txt`](01_dotnet_test_web_base.txt) · [`02_cobertura_web_base.txt`](02_cobertura_web_base.txt) | Bloque 1 de la web (ingreso, roles, errores): 198/198 |
| [`03_dotnet_test_m1_m2.txt`](03_dotnet_test_m1_m2.txt) · [`04_cobertura_m1_m2.txt`](04_cobertura_m1_m2.txt) | M1 y M2: 212/212 |
| [`05_recorrido_playwright.txt`](05_recorrido_playwright.txt) | Recorrido automatizado con cada rol (Playwright + Chrome): 23 verificaciones, todas aprobadas |
| [`06_recorrido_mysql_detenido.txt`](06_recorrido_mysql_detenido.txt) | MySQL detenido: página 503 amigable y sin detalles internos |
| [`07_log_web.txt`](07_log_web.txt) | Log de la web durante los recorridos: excepción exacta de cada ingreso fallido, bloqueo, 3 reintentos con espera y el 503 |
| [`08_dotnet_test_completo.txt`](08_dotnet_test_completo.txt) · [`09_cobertura_completa.txt`](09_cobertura_completa.txt) | Suite final: **226/226** (unitarias, web e integración contra MySQL), cobertura de líneas **81,5 %** |
| [`facturacion_exportada.pdf`](facturacion_exportada.pdf) | RF-18: PDF descargado desde la web durante el recorrido |
| [`capturas/`](capturas/) | 31 capturas, numeradas en el orden del recorrido (`NN_rol_qué.png`) |

**Cómo se generaron:** base recién creada con `source proyecto/database/base_datos_isp.sql` (cliente `mysql`, en UTF-8), la web con `dotnet run --project proyecto/src/SistemaGestionISP.Web --launch-profile http` y el script [`docs/herramientas/capturas_web.cjs`](../../docs/herramientas/capturas_web.cjs). Para el 503 se detuvo el proceso de MySQL y se ejecutó el mismo script con `--solo-503`.

**Incidencia durante la preparación (no es un defecto de la aplicación):** la primera vez la base se cargó pasando el script por la tubería de PowerShell 5.1, que corrompe el UTF-8 («Técnico» quedó como «TÃ©cnico»). El ingreso del técnico terminó en la página 500 amigable y el log registró la causa exacta. La base se volvió a crear con `source` y el recorrido se repitió desde cero. **Para cargar el script en Windows use `mysql … -e "source ruta/base_datos_isp.sql"` o `cmd /c "mysql … < ruta"`, no `Get-Content | mysql`.**

**Agregados para la documentación (05/12/2026):**
- [`10_rnf12_tiempos_de_respuesta.txt`](10_rnf12_tiempos_de_respuesta.txt): RNF-12, 10 peticiones por listado con la web contra MySQL local; el máximo fue 34,8 ms (criterio: menos de 2 s). Medición en un equipo local con los datos de prueba, sin carga concurrente.
- [`11_resultados_dotnet_por_prueba.csv`](11_resultados_dotnet_por_prueba.csv): resultado de cada una de las 226 pruebas (`resumir_trx.py`), del que lee el plan de pruebas final v2.1.
