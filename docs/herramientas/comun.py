"""
comun.py — Utilidades compartidas para generar los documentos Word del Grupo D (python-docx).

Propósito: que todos los entregables (plan de pruebas, diseño actualizado, artículo, bitácoras,
plan de mantenimiento, informe final) tengan la misma carátula institucional, estilos, tablas,
referencias en formato APA 7 y numeración de páginas, sin copiar código en cada generador.

Uso: los generadores de esta carpeta importan `Documento` y llaman a sus métodos; el PDF se
obtiene después con `docx_a_pdf.ps1` (Microsoft Word por COM).
Proyecto: ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
"""
import re
from pathlib import Path

from docx import Document
from docx.enum.section import WD_ORIENT
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_BREAK
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Cm, Pt, RGBColor

# Raíz del repositorio (docs/herramientas/ → ../..)
RAIZ = Path(__file__).resolve().parents[2]

AZUL = RGBColor(0x1E, 0x3A, 0x5F)
GRIS = RGBColor(0x55, 0x55, 0x55)
ROJO = RGBColor(0xB0, 0x1E, 0x1E)

UNIVERSIDAD = "UNIVERSIDAD DE GUAYAQUIL"
FACULTAD = "FACULTAD DE CIENCIAS MATEMÁTICAS Y FÍSICAS"
CARRERA = "CARRERA DE SOFTWARE"
ASIGNATURA = "Construcción de Software (0311611) · Nivel 6"
PARALELO = "SOF-S-NO-6-7 (Virtual) · Jornada nocturna"
PERIODO = "Ciclo II 2026 – 2027"
DOCENTE = "Ph.D. Franklin Ricardo Parrales Bravo"
PROYECTO = "Sistema de Gestión de Clientes, Planes y Facturación para ISP («ISP Manager»)"
REPOSITORIO = "https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software"

# Integrantes y frente de trabajo, tal como figuran en el documento maestro V2 (Tabla 30).
INTEGRANTES = [
    ("Alvarado Vargas Jostin Paul", "@JxstinAlvarado", "Alcance del proyecto y requerimientos (S2)"),
    ("Castillo Torres Aaron Andrés", "@aa1218-a", "Avance 1 e integración del repositorio (S3)"),
    ("Gutiérrez Muñoz Alan Daniel", "@AlanDaniel-arch", "Administración del repositorio, integración y Avance 2 (S4)"),
    ("Martínez Tomalá Marcos Williams", "@MarckT17", "Avance 3 y plan de pruebas (S5)"),
    ("Mina Guacho Andrea Rosario", "@andreathv2", "Entrega parcial: pruebas y tolerancia a fallos (S6)"),
    ("Monge Dorado Esther Betzabeth", "@esthermonge1515-beep", "Apoyo transversal (frente por asignar)"),
    ("Olvera Suarez Jefferson Lenin", "@jeydevs", "Entrega parcial: pruebas y tolerancia a fallos (S6)"),
    ("Ordoñez Zeas Luis Alberto", "@luisalberto95xx", "Avance 3 y plan de pruebas (S5)"),
    ("Requelme Quinto Jostin Jair", "@requelemejair15-svg", "Coordinación, bitácoras y Avance 2 (S4)"),
    ("Tenegusñay Tiban Belinda Elizabeth", "@elizabethbelindat-del", "Alcance del proyecto y requerimientos (S2)"),
]

# Bibliografía verificable usada por los documentos (APA 7). Las obras y normas provienen de la lista
# de referencias del documento maestro V2; *texto* se escribe en cursiva.
REFERENCIAS = {
    "fowler": "Fowler, M. (2018). *Refactoring: Improving the design of existing code* (2.ª ed.). Addison-Wesley Professional.",
    "martin": "Martin, R. C. (2012). *Código limpio: Manual de estilo para el desarrollo ágil de software*. Anaya Multimedia.",
    "pressman": "Pressman, R. S. (2013). *Ingeniería del software: Un enfoque práctico*. McGraw-Hill.",
    "sommerville": "Sommerville, I. (2011). *Ingeniería del software* (9.ª ed.). Pearson Educación.",
    "iso25010": "International Organization for Standardization & International Electrotechnical Commission. (2023). *Systems and software engineering — Systems and software Quality Requirements and Evaluation (SQuaRE) — Product quality model* (ISO/IEC 25010:2023).",
    "iso29148": "ISO/IEC/IEEE. (2018). *Systems and software engineering — Life cycle processes — Requirements engineering* (ISO/IEC/IEEE 29148:2018).",
    "iso29119": "ISO/IEC/IEEE. (2021). *Software and systems engineering — Software testing — Part 3: Test documentation* (ISO/IEC/IEEE 29119-3:2021).",
    "iso14764": "ISO/IEC/IEEE. (2022). *Software engineering — Software life cycle processes — Maintenance* (ISO/IEC/IEEE 14764:2022).",
    "mvc": "Microsoft. (s. f.). *Overview of ASP.NET Core MVC*. Microsoft Learn. https://learn.microsoft.com/aspnet/core/mvc/overview",
    "repo": "Grupo D. (2026). *UG-CSO-GrupoD-Construccion-de-Software* [Repositorio]. GitHub. " + REPOSITORIO,
    "silabo": "Universidad de Guayaquil. (2024). *Sílabo de la asignatura Construcción de Software (0311611)*. Facultad de Ciencias Matemáticas y Físicas.",
    "v2": "Grupo D. (2026). *Documento maestro del proyecto grupal: Sistema de Gestión de Clientes, Planes y Facturación para ISP* (Versión 2.0) [Documento no publicado]. Universidad de Guayaquil.",
}

_MARCADO = re.compile(r"(\*\*[^*]+\*\*|\*[^*]+\*|`[^`]+`)")


def _sombrear(celda, color_hex):
    """Aplica color de fondo a una celda de tabla."""
    tcPr = celda._tc.get_or_add_tcPr()
    shd = OxmlElement("w:shd")
    shd.set(qn("w:val"), "clear")
    shd.set(qn("w:color"), "auto")
    shd.set(qn("w:fill"), color_hex)
    tcPr.append(shd)


def _bordes(tabla):
    """Dibuja bordes simples en una tabla cuando el documento no tiene el estilo «Table Grid»."""
    tblPr = tabla._tbl.tblPr
    bordes = OxmlElement("w:tblBorders")
    for lado in ("top", "left", "bottom", "right", "insideH", "insideV"):
        b = OxmlElement(f"w:{lado}")
        b.set(qn("w:val"), "single"); b.set(qn("w:sz"), "4"); b.set(qn("w:space"), "0"); b.set(qn("w:color"), "8EA9C1")
        bordes.append(b)
    tblPr.append(bordes)


def _campo(parrafo, instruccion):
    """Inserta un campo de Word (PAGE, NUMPAGES, TOC…) que Word calcula al abrir o exportar."""
    run = parrafo.add_run()
    inicio = OxmlElement("w:fldChar"); inicio.set(qn("w:fldCharType"), "begin")
    texto = OxmlElement("w:instrText"); texto.set(qn("xml:space"), "preserve"); texto.text = instruccion
    separador = OxmlElement("w:fldChar"); separador.set(qn("w:fldCharType"), "separate")
    marcador = OxmlElement("w:t"); marcador.text = "1"
    fin = OxmlElement("w:fldChar"); fin.set(qn("w:fldCharType"), "end")
    for elemento in (inicio, texto, separador, marcador, fin):
        run._r.append(elemento)


class Documento:
    """Envoltorio de python-docx con el formato común de los entregables del Grupo D."""

    def __init__(self, titulo_corto, fuente="Calibri", tamano=11):
        self.doc = Document()
        self.titulo_corto = titulo_corto
        estilo = self.doc.styles["Normal"]
        estilo.font.name = fuente
        estilo.font.size = Pt(tamano)
        estilo.element.rPr.rFonts.set(qn("w:eastAsia"), fuente)
        estilo.paragraph_format.space_after = Pt(6)
        estilo.paragraph_format.line_spacing = 1.15
        for nivel, tam in ((1, 15), (2, 13), (3, 11.5)):
            h = self.doc.styles[f"Heading {nivel}"]
            h.font.name = fuente
            h.font.size = Pt(tam)
            h.font.color.rgb = AZUL
            h.font.bold = True
            h.element.rPr.rFonts.set(qn("w:eastAsia"), fuente)
            h.paragraph_format.space_before = Pt(12 if nivel == 1 else 8)
            h.paragraph_format.space_after = Pt(4)
        seccion = self.doc.sections[0]
        seccion.page_height, seccion.page_width = Cm(29.7), Cm(21.0)
        for lado in ("left_margin", "right_margin"):
            setattr(seccion, lado, Cm(2.5))
        seccion.top_margin = seccion.bottom_margin = Cm(2.2)
        self._pie()

    @classmethod
    def abrir(cls, ruta, titulo_corto):
        """Envuelve un .docx existente (por ejemplo, el V2) sin cambiar sus estilos, márgenes ni pies."""
        obj = cls.__new__(cls)
        obj.doc = Document(str(ruta))
        obj.titulo_corto = titulo_corto
        return obj

    # ------------------------------------------------------------------ estructura
    def _pie(self):
        seccion = self.doc.sections[0]
        seccion.different_first_page_header_footer = True
        p = seccion.footer.paragraphs[0]
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        r = p.add_run(f"{self.titulo_corto} · Grupo D · Construcción de Software · Página ")
        r.font.size = Pt(8); r.font.color.rgb = GRIS
        _campo(p, "PAGE")
        r2 = p.add_run(" de "); r2.font.size = Pt(8); r2.font.color.rgb = GRIS
        _campo(p, "NUMPAGES")

    def caratula(self, titulo, subtitulo, version, fecha, avisos=(), lineas_extra=()):
        """Carátula institucional: universidad, facultad, carrera, asignatura, paralelo, docente,
        Grupo D, integrantes y fecha (requisito de todos los documentos)."""
        d = self.doc
        for texto, tam, negrita in ((UNIVERSIDAD, 16, True), (FACULTAD, 12, True), (CARRERA, 12, True)):
            p = d.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            r = p.add_run(texto); r.bold = negrita; r.font.size = Pt(tam); r.font.color.rgb = AZUL
        d.add_paragraph()
        p = d.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        r = p.add_run(titulo.upper()); r.bold = True; r.font.size = Pt(18); r.font.color.rgb = AZUL
        if subtitulo:
            p = d.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            r = p.add_run(subtitulo); r.italic = True; r.font.size = Pt(12)
        for aviso in avisos:
            p = d.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            r = p.add_run(aviso); r.bold = True; r.font.size = Pt(11); r.font.color.rgb = ROJO
        d.add_paragraph()
        p = d.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        r = p.add_run("GRUPO D"); r.bold = True; r.font.size = Pt(14)
        datos = [("Proyecto", PROYECTO), ("Asignatura", ASIGNATURA), ("Paralelo", PARALELO),
                 ("Período", PERIODO), ("Docente", DOCENTE), ("Versión", version), ("Fecha", fecha)]
        datos.extend(lineas_extra)
        t = d.add_table(rows=0, cols=2); t.alignment = WD_TABLE_ALIGNMENT.CENTER
        for clave, valor in datos:
            fila = t.add_row().cells
            fila[0].text = clave.upper(); fila[1].text = valor
            fila[0].paragraphs[0].runs[0].bold = True
            for c in fila:
                for par in c.paragraphs:
                    for run in par.runs:
                        run.font.size = Pt(9.5)
            fila[0].width, fila[1].width = Cm(3.5), Cm(11.5)
        d.add_paragraph()
        p = d.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        r = p.add_run("INTEGRANTES"); r.bold = True; r.font.size = Pt(10)
        for i, (nombre, _, _) in enumerate(INTEGRANTES, 1):
            p = d.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            p.paragraph_format.space_after = Pt(0)
            r = p.add_run(f"{i:02d}  {nombre}"); r.font.size = Pt(9.5)
        d.add_paragraph()
        p = d.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        r = p.add_run("Guayaquil – Ecuador · 2026"); r.font.size = Pt(10)
        self.salto_pagina()

    def indice(self):
        """Tabla de contenido (Word la actualiza al exportar con docx_a_pdf.ps1)."""
        p = self.doc.add_paragraph()  # no es un título: así no aparece dentro del propio índice
        r = p.add_run("Índice de contenidos"); r.bold = True; r.font.size = Pt(15); r.font.color.rgb = AZUL
        _campo(self.doc.add_paragraph(), 'TOC \\o "1-3" \\h \\z \\u')
        self.salto_pagina()

    def salto_pagina(self):
        self.doc.add_paragraph().add_run().add_break(WD_BREAK.PAGE)

    # ------------------------------------------------------------------ contenido
    def _estilo(self, nombre):
        """Busca un estilo por nombre sin distinguir mayúsculas (algunos .docx guardan «Heading 2»
        con otra capitalización que python-docx no encuentra por su nombre interno)."""
        for estilo in self.doc.styles:
            if getattr(estilo, "name", None) and estilo.name.lower() == nombre.lower():
                return estilo
        return None

    def titulo(self, texto, nivel=1):
        p = self.doc.add_paragraph(texto)
        estilo = self._estilo(f"Heading {nivel}")
        if estilo is not None:
            p.style = estilo
        else:
            for r in p.runs: r.bold = True; r.font.color.rgb = AZUL
        return p

    def _texto_con_marcado(self, parrafo, texto, tam=None, color=None):
        """Escribe texto con **negrita**, *cursiva* y `código`."""
        for parte in _MARCADO.split(texto):
            if not parte:
                continue
            if parte.startswith("**"):
                r = parrafo.add_run(parte[2:-2]); r.bold = True
            elif parte.startswith("`"):
                r = parrafo.add_run(parte[1:-1]); r.font.name = "Consolas"
                r._element.rPr.rFonts.set(qn("w:eastAsia"), "Consolas")
            elif parte.startswith("*"):
                r = parrafo.add_run(parte[1:-1]); r.italic = True
            else:
                r = parrafo.add_run(parte)
            if tam: r.font.size = Pt(tam)
            if color: r.font.color.rgb = color
        return parrafo

    def parrafo(self, texto, alineacion=WD_ALIGN_PARAGRAPH.JUSTIFY, tam=None, color=None):
        p = self.doc.add_paragraph(); p.alignment = alineacion
        return self._texto_con_marcado(p, texto, tam, color)

    def aviso(self, texto):
        """Párrafo destacado en rojo (borradores, bloqueos y datos por completar)."""
        p = self.doc.add_paragraph()
        return self._texto_con_marcado(p, texto, color=ROJO)

    def lista(self, elementos, numerada=False):
        estilo = self._estilo("List Number" if numerada else "List Bullet")
        for i, e in enumerate(elementos, 1):
            if estilo is not None:
                self._texto_con_marcado(self.doc.add_paragraph(style=estilo), e)
            else:  # documento sin estilos de lista: viñeta o número escritos
                p = self.doc.add_paragraph(); p.paragraph_format.left_indent = Cm(0.8)
                p.paragraph_format.first_line_indent = Cm(-0.5)
                self._texto_con_marcado(p, (f"{i}. " if numerada else "• ") + e)

    def codigo(self, texto):
        for linea in texto.strip("\n").split("\n"):
            p = self.doc.add_paragraph(); p.paragraph_format.space_after = Pt(0)
            p.paragraph_format.left_indent = Cm(0.6)
            r = p.add_run(linea if linea else " "); r.font.name = "Consolas"; r.font.size = Pt(8.5)
            r._element.rPr.rFonts.set(qn("w:eastAsia"), "Consolas")
        self.doc.add_paragraph()

    def tabla(self, encabezados, filas, anchos=None, tam=8.5, titulo=None, nota=None):
        """Tabla con encabezado sombreado. `titulo` sigue el estilo APA (Tabla N en negrita + título en cursiva)."""
        if titulo:
            numero, nombre = titulo
            p = self.doc.add_paragraph(); p.paragraph_format.space_after = Pt(0)
            r = p.add_run(f"Tabla {numero}"); r.bold = True; r.font.size = Pt(10)
            p = self.doc.add_paragraph(); r = p.add_run(nombre); r.italic = True; r.font.size = Pt(10)
        t = self.doc.add_table(rows=1, cols=len(encabezados))
        t.alignment = WD_TABLE_ALIGNMENT.CENTER
        try:
            t.style = "Table Grid"
        except KeyError:
            _bordes(t)  # documentos ajenos (el V2) no traen el estilo «Table Grid»
        for i, e in enumerate(encabezados):
            celda = t.rows[0].cells[i]; celda.text = ""
            self._texto_con_marcado(celda.paragraphs[0], str(e), tam=tam, color=RGBColor(0xFF, 0xFF, 0xFF))
            for r in celda.paragraphs[0].runs: r.bold = True
            _sombrear(celda, "1E3A5F")
        for fila in filas:
            celdas = t.add_row().cells
            for i, valor in enumerate(fila):
                celdas[i].text = ""
                self._texto_con_marcado(celdas[i].paragraphs[0], str(valor), tam=tam)
        if anchos:
            for fila in t.rows:
                for i, ancho in enumerate(anchos):
                    fila.cells[i].width = Cm(ancho)
        if nota:
            p = self.doc.add_paragraph(); self._texto_con_marcado(p, "*Nota.* " + nota, tam=8.5)
        else:
            self.doc.add_paragraph()
        return t

    def imagen(self, ruta, ancho_cm=15.5, titulo=None, nota=None):
        if titulo:
            numero, nombre = titulo
            p = self.doc.add_paragraph(); p.paragraph_format.space_after = Pt(0)
            r = p.add_run(f"Figura {numero}"); r.bold = True; r.font.size = Pt(10)
            p = self.doc.add_paragraph(); r = p.add_run(nombre); r.italic = True; r.font.size = Pt(10)
        self.doc.add_picture(str(ruta), width=Cm(ancho_cm))
        self.doc.paragraphs[-1].alignment = WD_ALIGN_PARAGRAPH.CENTER
        if nota:
            p = self.doc.add_paragraph(); self._texto_con_marcado(p, "*Nota.* " + nota, tam=8.5)

    def referencias(self, claves_o_textos, titulo="Referencias"):
        """Lista de referencias APA 7: orden alfabético y sangría francesa."""
        self.titulo(titulo, 1)
        textos = [REFERENCIAS.get(c, c) for c in claves_o_textos]
        for texto in sorted(textos, key=lambda t: t.lower().replace("*", "")):
            p = self.doc.add_paragraph()
            p.paragraph_format.left_indent = Cm(1.27)
            p.paragraph_format.first_line_indent = Cm(-1.27)
            self._texto_con_marcado(p, texto)

    def horizontal(self):
        """Cambia a una nueva sección con orientación horizontal (tablas anchas)."""
        from docx.enum.section import WD_SECTION
        s = self.doc.add_section(WD_SECTION.NEW_PAGE)
        s.orientation = WD_ORIENT.LANDSCAPE
        s.page_width, s.page_height = Cm(29.7), Cm(21.0)
        return s

    def vertical(self):
        from docx.enum.section import WD_SECTION
        s = self.doc.add_section(WD_SECTION.NEW_PAGE)
        s.orientation = WD_ORIENT.PORTRAIT
        s.page_width, s.page_height = Cm(21.0), Cm(29.7)
        return s

    def guardar(self, ruta):
        ruta = Path(ruta)
        ruta.parent.mkdir(parents=True, exist_ok=True)
        self.doc.core_properties.author = "Grupo D — Construcción de Software (UG)"
        self.doc.core_properties.title = self.titulo_corto
        self.doc.save(str(ruta))
        print("Generado:", ruta.relative_to(RAIZ))
        return ruta


def leer_casos_funcionales():
    """Extrae los 27 casos funcionales de proyecto/tests/plan_de_pruebas.md (fuente única)."""
    texto = (RAIZ / "proyecto" / "tests" / "plan_de_pruebas.md").read_text(encoding="utf-8-sig")
    casos = []
    for linea in texto.splitlines():
        m = re.match(r"^\|\s*((AUTH|CLI|PLA|EQU|FAC|SOP)-\d{2})\s*\|(.*)\|\s*$", linea)
        if not m:
            continue
        columnas = [c.strip() for c in m.group(3).split("|")]
        caso_id, prefijo = m.group(1), m.group(2)
        if prefijo == "AUTH":
            cuenta, esperado, observado, estado = columnas
            pasos = f"Ingresar con la cuenta {cuenta} y revisar el menú, los accesos rápidos y los controles de edición."
        else:
            pasos, esperado, observado, estado = columnas
        casos.append({"id": caso_id, "modulo": prefijo, "pasos": pasos, "esperado": esperado,
                      "observado": observado, "estado": estado})
    return casos


def resultados_web():
    """
    Cifras de la sesión del 05/12/2026 (aplicación web), leídas de evidencias/web/ para no copiarlas a mano:
    pruebas por categoría, cobertura por carpeta, prototipo, recorrido de Playwright y tiempos de RNF-12.
    """
    web = RAIZ / "evidencias" / "web"
    texto = (web / "08_dotnet_test_completo.txt").read_text(encoding="utf-8-sig")
    cuenta = {"unitarias": 0, "web": 0, "integracion": 0, "fallidas": 0}
    for m in re.finditer(r"^\s+(Passed|Failed) SistemaGestionISP\.Tests\.(\w+)\.(\w+)\.", texto, re.M):
        estado, espacio, clase = m.groups()
        clave = "integracion" if espacio == "Integracion" or "MySql" in clase else ("web" if espacio == "Web" else "unitarias")
        cuenta[clave] += 1
        cuenta["fallidas"] += estado == "Failed"
    cuenta["total"] = cuenta["unitarias"] + cuenta["web"] + cuenta["integracion"]
    cuenta["integracion_web"] = len(re.findall(r"^\s+Passed SistemaGestionISP\.Tests\.Web\.\w*MySql\w*\.", texto, re.M))

    cobertura = {}
    for linea in (web / "09_cobertura_completa.txt").read_text(encoding="utf-8-sig").splitlines():
        m = re.match(r"^(\S+)\s+\d+/\d+\s+([\d.]+) %", linea)
        if m:
            cobertura[m.group(1)] = m.group(2).replace(".", ",")
    cuenta["cobertura_total"] = cobertura["TOTAL"]
    cuenta["cobertura_servicios"] = cobertura["SistemaGestionISP/Servicios"]
    cuenta["cobertura_controladores"] = cobertura["SistemaGestionISP.Web/Controllers"]

    recorrido = (web / "05_recorrido_playwright.txt").read_text(encoding="utf-8")
    cuenta["verificaciones_playwright"] = recorrido.count("| verificado |")
    cuenta["capturas"] = len(list((web / "capturas").glob("*.png")))
    tiempos = [float(x) for x in re.findall(r"máx\s+([\d.]+) ms", (web / "10_rnf12_tiempos_de_respuesta.txt").read_text(encoding="utf-8"))]
    cuenta["rnf12_max_ms"] = f"{max(tiempos):.1f}".replace(".", ",")
    proto = (RAIZ / "evidencias" / "pruebas" / "03_node_test_prototipo.txt").read_text(encoding="utf-8-sig")
    cuenta["prototipo"] = int(re.search(r"ℹ pass (\d+)", proto).group(1))
    return cuenta
