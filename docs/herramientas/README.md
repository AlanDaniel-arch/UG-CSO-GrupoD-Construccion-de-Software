# Herramientas de documentación

Generadores de los documentos Word del grupo. Producen documentos con la misma carátula institucional, estilos, tablas y referencias APA 7, y leen las cifras de `evidencias/` en lugar de escribirlas a mano.

| Script | Genera |
|---|---|
| [`comun.py`](comun.py) | Biblioteca compartida: carátula (universidad, facultad, carrera, asignatura, paralelo, docente, Grupo D, integrantes y fecha), tablas, referencias APA 7 y pie con numeración |
| [`generar_plan_pruebas.py`](generar_plan_pruebas.py) | Plan de pruebas S5 (`s5`) y final S6 (`final`) |
| [`generar_diseno_actualizado.py`](generar_diseno_actualizado.py) | Diseño Detallado v3.0: edita una copia del V2 y le agrega el control de cambios y el capítulo 15 |
| [`generar_articulo.py`](generar_articulo.py) | Artículo de investigación (borrador) |
| [`generar_bitacoras.py`](generar_bitacoras.py) | BIT_01, BIT_04 y BIT_05 sobre la plantilla oficial ([`plantilla_bitacora.docx`](plantilla_bitacora.docx) es la `.doc` del docente convertida a `.docx` con Word, sin cambios) |
| [`generar_plan_mantenimiento.py`](generar_plan_mantenimiento.py) | Plan de mantenimiento v1 (borrador de la Unidad 2) |
| [`generar_diagramas.py`](generar_diagramas.py) | Figuras de arquitectura y de excepciones (`docs/diseno/*.png`) |
| [`resumir_trx.py`](resumir_trx.py) | Resultado de cada prueba de `dotnet test` (TRX → CSV en `evidencias/pruebas/`) |
| [`docx_a_pdf.ps1`](docx_a_pdf.ps1) | Conversión a PDF con Microsoft Word; con `-ADocx` convierte `.doc` a `.docx` |
| [`generar_todo.ps1`](generar_todo.ps1) | Ejecuta todo lo anterior y genera los PDF |

**Requisitos:** Python 3 con `python-docx`, `matplotlib` y `pypdfium2` (este último es opcional, para revisar páginas), más Microsoft Word.

```powershell
python -m pip install --user python-docx matplotlib
powershell -ExecutionPolicy Bypass -File docs/herramientas/generar_todo.ps1
```

> `docx_a_pdf.ps1` **no modifica** el `.docx` de origen salvo que se use `-ActualizarDocx`. Ese modificador es solo para los documentos que generan estos scripts, nunca para los que escriben los integrantes.
