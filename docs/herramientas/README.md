# Herramientas de documentación

Generadores de los documentos Word del grupo. Producen documentos con la carátula oficial del grupo, estilos, tablas y referencias APA 7, y leen las cifras de `evidencias/` en lugar de escribirlas a mano.

| Script | Genera |
|---|---|
| [`caratula.py`](caratula.py) | Carátula oficial: parte de [`caratula_modelo.docx`](caratula_modelo.docx) (copia de `plantillas/Caratula_GrupoD.docx`), cambia solo el título, la actividad, la versión, la fecha y el año, y aplica el encabezado, el pie y la numeración del modelo al cuerpo del documento |
| [`comun.py`](comun.py) | Biblioteca compartida: estilos, tablas, referencias APA 7 y llamada a la carátula oficial |
| [`formatear_documentos_grupo.py`](formatear_documentos_grupo.py) | Pone la carátula oficial a los documentos que escribieron los integrantes (alcance, artículos de los avances 1 y 2 y V2) sin tocar su contenido |
| [`generar_plan_pruebas.py`](generar_plan_pruebas.py) | Plan de pruebas S5 (`s5`) y final S6 (`final`) |
| [`generar_diseno_actualizado.py`](generar_diseno_actualizado.py) | Diseño Detallado v3.1: edita una copia del V2 y le agrega el control de cambios y el capítulo 15 |
| [`generar_articulo.py`](generar_articulo.py) | Artículo de investigación (versión preliminar) |
| [`generar_bitacoras.py`](generar_bitacoras.py) | BIT_01 a BIT_05 y BIT_07 sobre la plantilla oficial ([`plantilla_bitacora.docx`](plantilla_bitacora.docx) es la `.doc` del docente convertida a `.docx` con Word, sin cambios) |
| [`generar_plan_mantenimiento.py`](generar_plan_mantenimiento.py) | Plan de mantenimiento v1 (versión 0.2, anticipada para la Unidad 2) |
| [`generar_informe.py`](generar_informe.py) | Informe de cumplimiento (`docs/informe/INFORME_FINAL_GrupoD.md` → `.docx`) |
| [`generar_diagramas.py`](generar_diagramas.py) | Figuras de arquitectura y de excepciones (`docs/diseno/*.png`) |
| [`resumir_trx.py`](resumir_trx.py) | Resultado de cada prueba de `dotnet test` (TRX → CSV en `evidencias/pruebas/`) |
| [`docx_a_pdf.ps1`](docx_a_pdf.ps1) | Conversión a PDF con Microsoft Word; con `-ADocx` convierte `.doc` a `.docx` |
| [`verificar_repositorio.py`](verificar_repositorio.py) | Enlaces rotos, `.docx` sin `.pdf`, `catch` vacíos, secretos y datos personales |
| [`verificar_formato.py`](verificar_formato.py) | Formato de los documentos: colores, marcadores, carátula en la primera página de cada PDF y referencias a archivos borrados (salida en `evidencias/formato/`) |
| [`generar_todo.ps1`](generar_todo.ps1) | Ejecuta todo lo anterior y genera los PDF |

**Requisitos:** Python 3 con `python-docx`, `docxcompose`, `matplotlib` y `pypdfium2` (este último para la verificación), más Microsoft Word.

```powershell
python -m pip install --user python-docx docxcompose matplotlib pypdfium2
powershell -ExecutionPolicy Bypass -File docs/herramientas/generar_todo.ps1
```

> `docx_a_pdf.ps1` **no modifica** el `.docx` de origen salvo que se use `-ActualizarDocx`. Ese modificador es solo para los documentos que generan estos scripts, nunca para los que escriben los integrantes.
