"""
generar_bitacoras.py — Bitácoras BIT_01, BIT_04 y BIT_05 sobre la plantilla oficial del docente.

Propósito: requisito de todas las tareas grupales («bitácora de actividades del grupo con los módulos
implementados y su porcentaje de avance»). Se usa la plantilla FRPB-CSO-PLANTILLA-BITACORA convertida a
.docx sin cambios (plantilla_bitacora.docx); se reemplaza todo el texto guía azul en cursiva y se elimina
la nota de la plantilla, como pide el docente.
Solo se escribe lo que consta en el repositorio y en el historial de Git. Fecha real, horas, lugar,
asistencia y firmas dependen de las personas: quedan como [COMPLETAR: … — responsable].

Uso: python docs/herramientas/generar_bitacoras.py
Proyecto: ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
"""
import copy
from pathlib import Path

from docx import Document
from docx.shared import Pt, RGBColor
from docx.text.paragraph import Paragraph

from comun import RAIZ, INTEGRANTES, _bordes, resultados_web

PLANTILLA = Path(__file__).with_name("plantilla_bitacora.docx")
COMPLETAR = "[COMPLETAR: {} — responsable: Requelme Quinto Jostin Jair]"
INSTITUCION = "Universidad de Guayaquil — Facultad de Ciencias Matemáticas y Físicas, Carrera de Software (Grupo D, Construcción de Software, paralelo SOF-S-NO-6-7)"

# Avance por módulo con el criterio de la Tabla 32 del V2 (y su refinamiento CC-07 del diseño v3.0).
AVANCE_S5 = [
    ("M1 · Clientes y Contratos", "C", "C", "C", "2/5 RF (RF-04, RF-05)", "20+30+20+30×½×2/5 = 76 %"),
    ("M2 · Planes y Equipos", "C", "C", "C", "0/4 RF (solo consulta de planes)", "70 %"),
    ("M3 · Facturación y Pagos", "C", "C", "C", "0/6 RF", "70 %"),
    ("M4 · Servicio y Soporte", "C", "C", "C", "2/5 RF (RF-19, RF-20)", "70+30×½×2/5 = 76 %"),
    ("Acceso y roles", "C (CC-01)", "C", "C", "3/3 RF (RF-01 a RF-03)", "70+30×½×3/3 = 85 %"),
    ("Promedio", "", "", "", "", "(76+70+70+76+85)/5 = 75,4 %"),
]
AVANCE_S6 = [
    ("M1 · Clientes y Contratos", "C", "C", "C", "2/5 RF (RF-04, RF-05)", "20+30+20+30×½×2/5 = 76 %"),
    ("M2 · Planes y Equipos", "C", "C", "C", "2/4 RF (RF-11, RF-12)", "70+30×½×2/4 = 77,5 %"),
    ("M3 · Facturación y Pagos", "C", "C", "C", "5/6 RF (RF-13 a RF-17)", "70+30×½×5/6 = 82,5 %"),
    ("M4 · Servicio y Soporte", "C", "C", "C", "4/5 RF (RF-19 a RF-22)", "70+30×½×4/5 = 82 %"),
    ("Acceso y roles", "C (CC-01)", "C", "C", "3/3 RF (RF-01 a RF-03)", "70+30×½×3/3 = 85 %"),
    ("Promedio", "", "", "", "", "(76+77,5+82,5+82+85)/5 = 80,6 %"),
]
WEB = resultados_web()  # cifras de evidencias/web (05/12/2026)

AVANCE_S7 = [
    ("M1 · Clientes y Contratos", "C", "C", "C", "5/5 RF (RF-04 a RF-08) en 4/4 capas", "20+30+20+30×4/4×5/5 = 100 %"),
    ("M2 · Planes y Equipos", "C", "C", "C", "4/4 RF (RF-09 a RF-12) en 4/4 capas", "70+30×4/4×4/4 = 100 %"),
    ("M3 · Facturación y Pagos", "C", "C", "C", "6/6 RF (RF-13 a RF-18) en 4/4 capas", "70+30×4/4×6/6 = 100 %"),
    ("M4 · Servicio y Soporte", "C", "C", "C", "5/5 RF (RF-19 a RF-23) en 4/4 capas", "70+30×4/4×5/5 = 100 %"),
    ("Acceso y roles", "C (CC-01)", "C", "C", "3/3 RF (RF-01 a RF-03) en 4/4 capas", "70+30×4/4×3/3 = 100 %"),
    ("Promedio", "", "", "", "RF-24 (panel) también implementado", "(100×5)/5 = 100 %"),
]

BITACORAS = [
    {
        "numero": "01", "archivo": "BIT_01_GRUPO-D_27102026",
        "version": "Documento de alcance v1.0",
        "tema": "Organización del grupo, elección del proyecto y alcance del primer parcial (U1 · S2 · T2)",
        "autor": COMPLETAR.format("integrante que redacta la minuta; también fecha real, horas, lugar, asistencia y firmas"),
        "fecha": "27/10/2026 (provisional: fecha del alcance v1.0) [COMPLETAR: fecha real]",
        "referencias": "Documento de alcance SISTEMA_DE_GESTION_ISP.docx (v1.0, 27/10/2026); documento maestro V2 (Tabla 2, Tabla 30 y Tabla 31); plan analítico de la asignatura.",
        "aspectos": [
            "Conformación del Grupo D con diez integrantes y frentes de trabajo por parejas (documento maestro V2, Tabla 30).",
            "Elección del proyecto: Sistema de Gestión de Clientes, Planes y Facturación para un proveedor de servicios de Internet (ISP Manager).",
            "Alcance del primer parcial: cuatro módulos (Clientes y Contratos; Planes y Equipos; Facturación y Pagos; Servicio y Soporte) y control de acceso por roles (documento de alcance v1.0).",
            "Tecnologías acordadas: C#, ASP.NET Core MVC, MySQL y Visual Studio Code, con un prototipo web previo para validar los flujos (V2, Tabla 15).",
            "Forma de entrega: un único repositorio de GitHub administrado por Gutiérrez Muñoz Alan Daniel; el docente indicó el 18/11/2026 que todas las tareas grupales se entregan con el mismo enlace.",
        ],
        "avance": None,
        "nota_avance": "El criterio de porcentaje de avance (Tabla 32) se definió en el documento maestro V2 el 25/11/2026; al cierre de esta reunión el trabajo era la definición del alcance, por lo que no se calcula un porcentaje.",
        "acciones": [
            ("Redactar y publicar el documento de alcance (S2)", "Alvarado Vargas Jostin Paul · Tenegusñay Tiban Belinda Elizabeth", "S2"),
            ("Crear y organizar el repositorio por unidad, semana y actividad", "Gutiérrez Muñoz Alan Daniel", "Realizado 18/11/2026 (commit 016b18f)"),
            ("Avance 1: prototipo funcional y artículo", "Castillo Torres Aaron Andrés", "S3"),
            ("Avance 2: diseño detallado v2 y code smells", "Gutiérrez Muñoz Alan Daniel · Requelme Quinto Jostin Jair", "S4"),
        ],
        "anexos": ["Repositorio: https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software",
                   "unidad-1/semana-02_T2_alcance-del-proyecto/SISTEMA_DE_GESTION_ISP.docx"],
    },
    {
        "numero": "04", "archivo": "BIT_04_GRUPO-D_03122026",
        "version": "Plan de pruebas v1.0",
        "tema": "Avance 3: plan de pruebas, pruebas automatizadas en C# y casos para el foro (U1 · S5 · T1)",
        "autor": COMPLETAR.format("integrante que redacta la minuta; también fecha real, horas, lugar, asistencia y firmas"),
        "fecha": "03/12/2026 (provisional: fecha registrada en Git) [COMPLETAR: fecha real]",
        "referencias": "Plan_de_Pruebas_GrupoD (.docx/.pdf); proyecto/tests/plan_de_pruebas.md; evidencias/pruebas/; rama alan/u1-s5-plan-de-pruebas (commits d92812f y 21dc7b6); BIT_03.",
        "aspectos": [
            "Primera compilación de la capa C# (.NET 8): 0 errores y 0 advertencias; se corrigieron la falla de la consola con salida redirigida y el truncamiento de códigos desde el id 1000 (rama alan/compilacion-csharp).",
            "Proyecto de pruebas xUnit: 98 pruebas aprobadas (90 unitarias con dobles en memoria y 8 de integración contra MySQL 8.0.44 en una base de prueba aparte).",
            "Plan de pruebas en Word y PDF con estructura IEEE 829 provisional, porque la plantilla oficial del docente no está en el repositorio (bloqueo asignado a Martínez Tomalá Marcos Williams).",
            "Casos para el foro de la semana 5: 6 casos (AUTH ×3, CLI ×2, FAC) en Casos_de_Prueba_Foro.md.",
            "Se renombró «plan de pruebas.md» a plan_de_pruebas.md y se corrigieron sus enlaces.",
        ],
        "avance": AVANCE_S5,
        "nota_avance": "C = completo. Componente ASP.NET calculado como 30 % × 2/4 capas (servicios y datos) × RF implementados del módulo (refinamiento CC-07, pendiente de aprobación).",
        "acciones": [
            ("Descargar la plantilla oficial del plan de pruebas y ajustar el documento", "Martínez Tomalá Marcos Williams", "13/12/2026"),
            ("Publicar los 5 casos en el foro S5 y comentar a 2 grupos", "Martínez Tomalá Marcos Williams", "13/12/2026"),
            ("Ejecutar dotnet test con cobertura y node --test; capturas en evidencias/pruebas", "Ordoñez Zeas Luis Alberto", "13/12/2026"),
            ("Ejecutar los 27 casos funcionales en Chrome y Edge", "Monge Dorado Esther Betzabeth", "13/12/2026"),
        ],
        "anexos": ["unidad-1/semana-05_T1_avance-3-plan-de-pruebas/Plan_de_Pruebas_GrupoD.pdf",
                   "evidencias/pruebas/01_dotnet_test_completo.txt",
                   "unidad-1/semana-05_foro_casos-de-prueba/Casos_de_Prueba_Foro.md"],
    },
    {
        "numero": "05", "archivo": "BIT_05_GRUPO-D_03122026",
        "version": "Documento maestro v3.0",
        "tema": "Entrega parcial: tolerancia a fallos, módulos M2–M4 en C#, diseño detallado actualizado y artículo (U1 · S6 · T1)",
        "autor": COMPLETAR.format("integrante que redacta la minuta; también fecha real, horas, lugar, asistencia y firmas"),
        "fecha": "03/12/2026 (provisional: fecha registrada en Git) [COMPLETAR: fecha real]",
        "referencias": "Diseno_Detallado_GrupoD_Actualizado (v3.0); Tolerancia_a_Fallos.md; Plan_de_Pruebas_GrupoD_Final; Articulo_Investigacion_GrupoD (borrador); BIT_06 (25/11/2026); docs/informe/INFORME_FINAL_GrupoD.md.",
        "aspectos": [
            "Integración de la rama de Jefferson Olvera (excepciones, PoliticaReintentos, ValidadorCliente) con cherry-pick y coautoría, adaptada a la estructura del V2.",
            "Tolerancia a fallos: excepciones propias de inicio de sesión (usuario inexistente, contraseña incorrecta, cuenta bloqueada tras 3 intentos), reintentos con espera exponencial, transacciones con rollback, captura por niveles y log. Verificado con MySQL real, incluso detenido.",
            "Prototipo: 0 catch vacíos, bloqueo de cuentas y escape de HTML; 26/26 pruebas.",
            "Módulos M2 (equipos), M3 (facturación y pagos) y M4 (soporte) en datos y servicios: 126/126 pruebas en C# y cobertura de 69,3 %.",
            "Documento de diseño detallado ACTUALIZADO (v3.0) con control de cambios CC-01 a CC-12 y artículo de investigación en borrador.",
            "ASP.NET Core MVC aplazado a la Unidad 2 (CC-11).",
        ],
        "avance": AVANCE_S6,
        "nota_avance": "C = completo. Componente ASP.NET calculado como 30 % × 2/4 capas × RF implementados del módulo (CC-07). BIT_06 indicaba «59 %» sin tabla de cálculo; esta bitácora usa el criterio del documento maestro.",
        "acciones": [
            ("Revisar y aprobar los Pull Requests del cierre de la U1", "Revisores asignados en cada PR", "13/12/2026"),
            ("Completar los issues de verificación (uno por integrante)", "Los 10 integrantes", "13/12/2026"),
            ("Publicar el código en el foro S6 y comentar a 2 compañeros", "Mina Guacho Andrea Rosario", "13/12/2026"),
            ("Revisar y hacer suyo el borrador del artículo", "Tenegusñay Tiban Belinda Elizabeth", "13/12/2026"),
            ("Aprobar los cambios CC-01 a CC-12 en reunión", "Grupo D (acta: Requelme Quinto Jostin Jair)", "15/12/2026"),
            ("Activar la protección de main, crear los tags y subir el enlace en el aula", "Gutiérrez Muñoz Alan Daniel", "15/12/2026"),
        ],
        "anexos": ["unidad-1/semana-06_T1_entrega-parcial/ (diseño actualizado, plan final, artículo, Tolerancia_a_Fallos.md)",
                   "evidencias/tolerancia-fallos/ y evidencias/modulos/",
                   "docs/informe/VERIFICACION_DEL_EQUIPO.md"],
    },
    {
        "numero": "07", "archivo": "BIT_07_GRUPO-D_05122026",
        "version": "Documento maestro v3.1",
        "tema": "Cierre de la Unidad 1: unión de los Pull Requests, aplicación ASP.NET Core MVC, requerimientos completos y limpieza del historial",
        "autor": COMPLETAR.format("integrante que redacta la minuta; también fecha real, horas, lugar, asistencia y firmas"),
        "fecha": "05/12/2026 (provisional: fecha de las decisiones registradas en GitHub) [COMPLETAR: fecha real]",
        "referencias": "Diseno_Detallado_GrupoD_Actualizado (v3.1); Plan_de_Pruebas_GrupoD_Final (v2.1); Articulo_Investigacion_GrupoD (borrador); evidencias/web/; docs/informe/INFORME_FINAL_GrupoD.md (sección «Sesión 2»).",
        "encabezado_aspnet": "ASP.NET 30 % (4 capas)",
        "aspectos": [
            "Decisiones del grupo del 05/12/2026, comunicadas por el administrador del repositorio: (a) seguir trabajando hasta el máximo avance posible; (b) unir los Pull Requests sin revisión previa por la fecha de cierre, con la verificación posterior en el issue de cada integrante; (c) reescribir el historial de Git para borrar el teléfono y el correo personales de una integrante. " + COMPLETAR.format("integrantes que aprobaron cada decisión"),
            "Se abrieron y unieron los 8 Pull Requests del cierre de la U1 (#5 a #12, con merge commit, conservando la autoría de Jefferson Olvera) y se crearon los issues de verificación (#13 a #22) y de control de cambios CC-01 a CC-12 (#23 a #34).",
            "Aplicación ASP.NET Core MVC (CC-11, PR #36 a #38): inicio de sesión con las tres excepciones del foro, bloqueo tras 3 intentos, roles en el servidor, módulos M1–M4, exportación a PDF, contacto con QR y panel general.",
            "Requerimientos que faltaban en C#: RF-06 a RF-10, RF-18, RF-23 y RF-24 (PR #35 y #38). Los 24 RF del documento maestro quedan implementados en datos, servicios y web.",
            f"Pruebas: {WEB['total']}/{WEB['total']} en C# (unitarias, web e integración contra MySQL) y {WEB['prototipo']}/{WEB['prototipo']} en el prototipo; cobertura de líneas de {WEB['cobertura_total']} %; recorrido de la web con los 5 roles ({WEB['verificaciones_playwright']} verificaciones) y RNF-12 medido (máximo {WEB['rnf12_max_ms']} ms).",
            "Documentación: diseño detallado v3.1 con CC-13 a CC-17, plan de pruebas final v2.1, artículo actualizado (sigue en borrador) y plan de mantenimiento actualizado (borrador).",
        ],
        "avance": AVANCE_S7,
        "nota_avance": "C = completo. Componente ASP.NET = 30 % × capas implementadas/4 × RF implementados/RF del módulo (CC-07, pendiente de aprobación). Avance anterior: 80,6 % (BIT_05). El 100 % no incluye lo que solo pueden hacer las personas (firmas, foros, plantilla oficial, ejecución en Edge).",
        "acciones": [
            ("Avisar al grupo que nadie suba cambios hasta volver a clonar después de la reescritura del historial", "Gutiérrez Muñoz Alan Daniel", "05/12/2026"),
            ("Volver a clonar el repositorio (NOTAS_PARA_EL_EQUIPO.md)", "Los 10 integrantes", "07/12/2026"),
            ("Completar los issues de verificación, incluida la web y sus roles", "Los 10 integrantes", "13/12/2026"),
            ("Aprobar en reunión CC-01 a CC-17 y el criterio de avance CC-07", "Grupo D (acta: Requelme Quinto Jostin Jair)", "15/12/2026"),
            ("Ejecutar los casos en Microsoft Edge (RNF-11)", "Monge Dorado Esther Betzabeth", "13/12/2026"),
            ("Ajustar el plan de pruebas a la plantilla oficial", "Martínez Tomalá Marcos Williams", "13/12/2026"),
            ("Revisar y hacer suyo el borrador del artículo", "Tenegusñay Tiban Belinda Elizabeth", "13/12/2026"),
            ("Completar fecha, horas, lugar, asistencia y firmas de esta bitácora", "Requelme Quinto Jostin Jair", "13/12/2026"),
        ],
        "anexos": ["evidencias/web/ (pruebas, cobertura, recorrido con Playwright, capturas, log, PDF y RNF-12)",
                   "unidad-1/semana-06_T1_entrega-parcial/ (diseño v3.1, plan final v2.1, artículo)",
                   "docs/informe/INFORME_FINAL_GrupoD.md y docs/informe/VERIFICACION_DEL_EQUIPO.md"],
    },
]


def normalizar_runs(parrafo):
    """Quita el formato de texto guía (azul y cursiva) de los runs del párrafo."""
    for r in parrafo.runs:
        r.italic = False
        r.font.color.rgb = RGBColor(0, 0, 0)


def escribir_celda(celda, texto):
    p = celda.paragraphs[0]
    for extra in celda.paragraphs[1:]:
        extra._p.getparent().remove(extra._p)
    if p.runs:
        p.runs[0].text = texto
        for r in p.runs[1:]:
            r.text = ""
    else:
        p.add_run(texto)
    normalizar_runs(p)


def parrafo_despues(ancla, texto, negrita=False):
    nuevo = copy.deepcopy(ancla._p)
    ancla._p.addnext(nuevo)
    par = Paragraph(nuevo, ancla._parent)
    for r in par.runs[1:]:
        r._r.getparent().remove(r._r)
    if not par.runs:
        par.add_run("")
    par.runs[0].text = texto
    normalizar_runs(par)
    par.runs[0].bold = negrita
    return par


def tabla_despues(doc, ancla, encabezados, filas, tam=8):
    t = doc.add_table(rows=1, cols=len(encabezados))
    _bordes(t)
    for i, e in enumerate(encabezados):
        t.rows[0].cells[i].text = e
        t.rows[0].cells[i].paragraphs[0].runs[0].bold = True
    for fila in filas:
        celdas = t.add_row().cells
        for i, v in enumerate(fila):
            celdas[i].text = str(v)
    for fila in t.rows:
        for c in fila.cells:
            for p in c.paragraphs:
                for r in p.runs:
                    r.font.size = Pt(tam)
    ancla._p.addnext(t._tbl)
    return t


def generar(b):
    doc = Document(str(PLANTILLA))
    cab = doc.tables[0]
    escribir_celda(cab.rows[0].cells[6], b["numero"])
    escribir_celda(cab.rows[1].cells[1], b["tema"])
    escribir_celda(cab.rows[2].cells[1], INSTITUCION)
    escribir_celda(cab.rows[3].cells[1], b["autor"])
    escribir_celda(cab.rows[4].cells[1], b["fecha"])
    escribir_celda(cab.rows[4].cells[3], "[COMPLETAR]")
    escribir_celda(cab.rows[4].cells[5], "[COMPLETAR]")
    escribir_celda(cab.rows[5].cells[1], COMPLETAR.format("lugar o plataforma de la reunión"))
    escribir_celda(cab.rows[6].cells[1], b["referencias"])

    part = doc.tables[1]
    modelo = part.rows[3]._tr
    for _ in range(len(INTEGRANTES) - 3):
        part._tbl.append(copy.deepcopy(modelo))
    for fila, (nombre, usuario, frente) in zip(part.rows[2:], INTEGRANTES):
        escribir_celda(fila.cells[0], nombre)
        escribir_celda(fila.cells[1], f"UG · {frente} ({usuario}) · asistencia: [COMPLETAR]")
        escribir_celda(fila.cells[2], "[COMPLETAR: firma]")

    pars = doc.paragraphs
    guia_aspectos = next(p for p in pars if p.text.startswith("(Breve descripción"))
    ultimo = guia_aspectos
    for i, texto in enumerate(b["aspectos"], 1):
        ultimo = parrafo_despues(ultimo, f"{i}. {texto}")
    titulo_avance = parrafo_despues(ultimo, "Módulos implementados y porcentaje de avance (criterio de la Tabla 32 del documento maestro)", negrita=True)
    ancla = titulo_avance
    if b["avance"]:
        tabla = tabla_despues(doc, titulo_avance, ["Módulo", "Diseño 20 %", "Prototipo 30 %", "Pruebas 20 %",
                                                   b.get("encabezado_aspnet", "ASP.NET 30 % (servicios y datos)"), "Cálculo y avance"], b["avance"])
        ancla = Paragraph(tabla._tbl, titulo_avance._parent)  # solo para insertar después
        nota = copy.deepcopy(guia_aspectos._p); tabla._tbl.addnext(nota)
        par = Paragraph(nota, guia_aspectos._parent)
        par.runs[0].text = b["nota_avance"]
        for r in par.runs[1:]: r.text = ""
        normalizar_runs(par); par.runs[0].font.size = Pt(8)
    else:
        parrafo_despues(titulo_avance, b["nota_avance"])
    guia_aspectos._p.getparent().remove(guia_aspectos._p)

    guia_acciones = next(p for p in doc.paragraphs if p.text.startswith("(Indicar la lista de acciones"))
    tabla_despues(doc, guia_acciones, ["Acción", "Responsable", "Fecha"], b["acciones"])
    guia_acciones._p.getparent().remove(guia_acciones._p)

    guia_anexos = next(p for p in doc.paragraphs if p.text.startswith("(Incluir fotos"))
    ultimo = guia_anexos
    for texto in b["anexos"]:
        ultimo = parrafo_despues(ultimo, "• " + texto)
    guia_anexos._p.getparent().remove(guia_anexos._p)

    # La NOTA de la plantilla también es texto guía: se elimina.
    inicio = next(i for i, p in enumerate(doc.paragraphs) if p.text.strip().startswith("NOTA:"))
    for p in doc.paragraphs[inicio:]:
        if p.text.strip():
            p._p.getparent().remove(p._p)

    for seccion in doc.sections:
        for p in seccion.header.paragraphs + seccion.first_page_header.paragraphs:
            for r in p.runs:
                r.text = r.text.replace("xxxxx", "ISP (caso académico)").replace("xxxx", "ISP Manager (Grupo D)").replace("x.x", b["version"])

    destino = RAIZ / "bitacoras" / f"{b['archivo']}.docx"
    doc.core_properties.title = f"Minuta de reunión {b['numero']} — Grupo D"
    doc.save(str(destino))
    print("Generado:", destino.relative_to(RAIZ))


if __name__ == "__main__":
    import sys
    # Sin argumentos se regeneran todas; con números («07») solo esas, para no tocar las demás.
    elegidas = sys.argv[1:]
    for bitacora in BITACORAS:
        if not elegidas or bitacora["numero"] in elegidas:
            generar(bitacora)
