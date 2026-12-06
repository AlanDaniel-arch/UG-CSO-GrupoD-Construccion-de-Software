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
python "$h/generar_informe.py"
# Documentos escritos por los integrantes: solo se les pone la carátula oficial (idempotente).
python "$h/formatear_documentos_grupo.py"

$generados = @(
    'unidad-1/semana-05_T1_avance-3-plan-de-pruebas/Plan_de_Pruebas_GrupoD.docx',
    'unidad-1/semana-06_T1_entrega-parcial/Plan_de_Pruebas_GrupoD_Final.docx',
    'unidad-1/semana-06_T1_entrega-parcial/Diseno_Detallado_GrupoD_Actualizado.docx',
    'unidad-1/semana-06_T1_entrega-parcial/Articulo_Investigacion_GrupoD.docx',
    'bitacoras/BIT_01_GRUPO-D_27102026.docx',
    'bitacoras/BIT_02_GRUPO-D_25112026.docx',
    'bitacoras/BIT_03_GRUPO-D_25112026.docx',
    'bitacoras/BIT_04_GRUPO-D_03122026.docx',
    'bitacoras/BIT_05_GRUPO-D_03122026.docx',
    'bitacoras/BIT_07_GRUPO-D_05122026.docx',
    'unidad-2/semana-09_T1_avance-5-plan-de-mantenimiento/Plan_de_Mantenimiento_GrupoD_v1.docx',
    'docs/informe/INFORME_FINAL_GrupoD.docx'
)
# -ActualizarDocx: estos .docx los genera el grupo con estos scripts, así que se guardan con el índice actualizado.
powershell -NoProfile -ExecutionPolicy Bypass -File "$h/docx_a_pdf.ps1" -ActualizarDocx @generados
# Los documentos de los integrantes se exportan sin guardar cambios en su .docx.
$delGrupo = @(
    'unidad-1/semana-02_T2_alcance-del-proyecto/SISTEMA_DE_GESTION_ISP.docx',
    'unidad-1/semana-03_T1_avance-1/Articulo_Avance1_GrupoD.docx',
    'unidad-1/semana-04_T1_avance-2/Articulo_Avance2_GrupoD.docx',
    'unidad-1/semana-04_T1_avance-2/Diseno_Detallado_GrupoD_v2.docx'
)
powershell -NoProfile -ExecutionPolicy Bypass -File "$h/docx_a_pdf.ps1" @delGrupo
