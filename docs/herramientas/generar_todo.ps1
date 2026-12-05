# generar_todo.ps1 — Regenera todos los documentos Word generados por el grupo y sus PDF.
#
# Propósito: que cualquier integrante pueda reconstruir los entregables después de cambiar un dato
# (por ejemplo, tras una nueva ejecución de pruebas que actualiza evidencias/). Requiere Python con
# python-docx y matplotlib, y Microsoft Word para la conversión a PDF.
# Uso (desde la raíz del repositorio): powershell -ExecutionPolicy Bypass -File docs/herramientas/generar_todo.ps1
# Proyecto: ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
$ErrorActionPreference = 'Stop'
$env:PYTHONIOENCODING = 'utf-8'
$h = 'docs/herramientas'

python "$h/generar_diagramas.py"
python "$h/generar_plan_pruebas.py" s5
python "$h/generar_plan_pruebas.py" final
python "$h/generar_diseno_actualizado.py"
python "$h/generar_articulo.py"
python "$h/generar_bitacoras.py"
python "$h/generar_plan_mantenimiento.py"
if (Test-Path "$h/generar_informe.py") { python "$h/generar_informe.py" }

$generados = @(
    'unidad-1/semana-05_T1_avance-3-plan-de-pruebas/Plan_de_Pruebas_GrupoD.docx',
    'unidad-1/semana-06_T1_entrega-parcial/Plan_de_Pruebas_GrupoD_Final.docx',
    'unidad-1/semana-06_T1_entrega-parcial/Diseno_Detallado_GrupoD_Actualizado.docx',
    'unidad-1/semana-06_T1_entrega-parcial/Articulo_Investigacion_GrupoD.docx',
    'bitacoras/BIT_01_GRUPO-D_27102026.docx',
    'bitacoras/BIT_04_GRUPO-D_03122026.docx',
    'bitacoras/BIT_05_GRUPO-D_03122026.docx',
    'bitacoras/BIT_07_GRUPO-D_05122026.docx',
    'unidad-2/semana-09_T1_avance-5-plan-de-mantenimiento/Plan_de_Mantenimiento_GrupoD_v1.docx'
)
if (Test-Path 'docs/informe/INFORME_FINAL_GrupoD.docx') { $generados += 'docs/informe/INFORME_FINAL_GrupoD.docx' }
# -ActualizarDocx: estos .docx los genera el grupo con estos scripts, así que se guardan con el índice actualizado.
powershell -NoProfile -ExecutionPolicy Bypass -File "$h/docx_a_pdf.ps1" -ActualizarDocx @generados
