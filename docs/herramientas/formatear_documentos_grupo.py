"""
formatear_documentos_grupo.py — Aplica la carátula oficial a los documentos escritos por el grupo (no generados).

Propósito: anexo de formato, §1.8 y §2. A estos documentos solo se les cambia la carátula, el encabezado y el
pie (el contenido no se toca). Es idempotente: si el documento ya tiene la carátula oficial, solo actualiza sus
campos variables. Después hay que exportar el PDF con docx_a_pdf.ps1.
Uso: python docs/herramientas/formatear_documentos_grupo.py
Proyecto: ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
"""
from caratula import aplicar
from comun import RAIZ

# (ruta, portada anterior: False / True / texto con que empieza el cuerpo, título, actividad, versión, fecha) — valores del anexo, §3.1.
DOCUMENTOS = [
    ("unidad-1/semana-02_T2_alcance-del-proyecto/SISTEMA_DE_GESTION_ISP.docx", "1. INTRODUCCIÓN",
     "Alcance del proyecto: Sistema de Gestión de Clientes, Planes y Facturación para ISP",
     "Unidad 1 · Semana 2 · Tarea 2 · Alcance del proyecto", "1.0", "27/10/2026"),
    ("unidad-1/semana-03_T1_avance-1/Articulo_Avance1_GrupoD.docx", False,
     "Avance 1 del artículo de investigación", "Unidad 1 · Semana 3 · Tarea 1 · Avance 1", "Avance 1", "25/11/2026"),
    ("unidad-1/semana-04_T1_avance-2/Articulo_Avance2_GrupoD.docx", False,
     "Avance 2 del artículo de investigación", "Unidad 1 · Semana 4 · Tarea 1 · Avance 2", "Avance 2", "25/11/2026"),
    ("unidad-1/semana-04_T1_avance-2/Diseno_Detallado_GrupoD_v2.docx", True,
     "Documento maestro del proyecto grupal: diseño detallado", "Unidad 1 · Semana 4 · Tarea 1 · Avance 2", "2.0", "25/11/2026"),
]

if __name__ == "__main__":
    for ruta, quitar, titulo, actividad, version, fecha in DOCUMENTOS:
        aplicar(RAIZ / ruta, titulo, actividad, version, fecha, quitar_portada=quitar)
        print("Carátula oficial:", ruta)
