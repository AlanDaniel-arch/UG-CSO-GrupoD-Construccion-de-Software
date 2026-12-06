"""
verificar_formato.py — Comprueba el formato de los documentos Word y PDF antes de una entrega.

Propósito: que cada entregable tenga la carátula oficial del grupo y no lleve texto de relleno, avisos de
color ni notas internas (anexo de formato del Grupo D, §5). Revisa:
  1. colores y resaltados prohibidos en los .docx y en los .pdf (rojo de avisos #B01E1E, rojo puro y el
     azul #0000FF del texto guía de la plantilla del docente); no cuenta los hipervínculos. Los colores de la
     carátula y los de contenido (tablas, código, estados) están permitidos y se listan como censo;
  2. marcadores de relleno en .docx, .pdf y .md: [COMPLETAR], «por completar», TODO, XXX, «borrador» y
     «provisional». TODO y XXX se buscan con mayúsculas exactas («Todo» es una palabra del español). Los
     textos de VERSIÓN «Preliminar, en revisión del grupo» y «0.2 · anticipado para el Avance 5» solo se
     aceptan en el artículo y en el plan de mantenimiento;
  3. que cada .docx tenga su .pdf;
  4. que la primera página de cada PDF tenga los textos fijos de la carátula y que la carátula ocupe una
     sola página (la página 2 ya numera «Página 2 de N»). Las bitácoras usan la plantilla del docente y no
     llevan carátula;
  5. enlaces relativos rotos en los .md (con verificar_repositorio.py) y referencias a los archivos internos
     que se borraron (solo pueden quedar en evidencias/, en la foto inicial y en el texto de BIT_03).
Además guarda la primera página de cada PDF como imagen y una hoja de comparación con la carátula modelo.
Uso: python docs/herramientas/verificar_formato.py [carpeta_de_salida]   (código de salida 1 si hay hallazgos)
Proyecto: ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
"""
import ctypes
import re
import subprocess
import sys
import zipfile
from pathlib import Path

import pypdfium2 as pdfium
import pypdfium2.raw as pdfium_c

sys.path.insert(0, str(Path(__file__).parent))
import verificar_repositorio as repo  # noqa: E402  (reutiliza la revisión de enlaces)

RAIZ = Path(__file__).resolve().parents[2]
SALIDA = Path(sys.argv[1]).resolve() if len(sys.argv) > 1 else RAIZ / "evidencias" / "formato"
MODELO_PDF = RAIZ / "plantillas" / "Caratula_GrupoD.pdf"
repo.RAIZ = RAIZ  # verificar_repositorio toma la raíz de sys.argv[1], que aquí es la carpeta de salida

# Carpetas que no son entregables del grupo: plantillas del docente y modelo, generadores y salidas reales.
EXCLUIR = ("evidencias/", "plantillas/", "docs/herramientas/")
COLORES_PROHIBIDOS = {"B01E1E": "rojo de avisos", "FF0000": "rojo puro", "0000FF": "azul del texto guía"}
MARCADORES = [
    (re.compile(r"\[\s*COMPLETAR", re.I), "[COMPLETAR"),
    (re.compile(r"COMPLETAR\s*[:—-]"), "COMPLETAR:"),
    (re.compile(r"por completar", re.I), "por completar"),
    (re.compile(r"\bTODO\b"), "TODO"),
    (re.compile(r"\bXXX\b"), "XXX"),
    (re.compile(r"borrador", re.I), "borrador"),
    (re.compile(r"provisional", re.I), "provisional"),
]
VERSIONES_ESPECIALES = {
    "Preliminar, en revisión del grupo": "Articulo_Investigacion_GrupoD",
    "0.2 · anticipado para el Avance 5": "Plan_de_Mantenimiento_GrupoD_v1",
}
TEXTOS_CARATULA = [
    "UNIVERSIDAD DE GUAYAQUIL", "FACULTAD DE CIENCIAS MATEMÁTICAS Y FÍSICAS", "CARRERA DE SOFTWARE", "ASIGNATURA",
    "CONSTRUCCIÓN DE SOFTWARE", "GRUPO", "ACTIVIDAD", "VERSIÓN", "FECHA", "DOCENTE", "Ph.D. Franklin Ricardo Parrales Bravo",
    "CÓDIGO / PARALELO", "611 · SOF-S-NO-6-7 (Virtual)", "NIVEL / JORNADA", "PERÍODO LECTIVO", "Ciclo II 2026 – 2027",
    "REPOSITORIO", "INTEGRANTES", "Guayaquil – Ecuador",
    "Alvarado Vargas Jostin Paul", "Castillo Torres Aaron Andrés", "Gutiérrez Muñoz Alan Daniel",
    "Martínez Tomalá Marcos Williams", "Mina Guacho Andrea Rosario", "Monge Dorado Esther Betzabeth",
    "Olvera Suarez Jefferson Lenin", "Ordoñez Zeas Luis Alberto", "Requelme Quinto Jostin Jair",
    "Tenegusñay Tiban Belinda Elizabeth",
]
BORRADOS = r"NOTAS_PARA_EL_EQUIPO|VERIFICACION_DEL_EQUIPO|informe/issues|pull_requests/|mensaje_github_support"

W = "{http://schemas.openxmlformats.org/wordprocessingml/2006/main}"


def rel(ruta):
    return ruta.relative_to(RAIZ).as_posix()


def entregables(patron):
    rutas = subprocess.run(["git", "ls-files", "-co", "--exclude-standard", patron], cwd=RAIZ,
                           capture_output=True, text=True, encoding="utf-8").stdout.splitlines()
    return sorted(RAIZ / r for r in rutas if not r.startswith(EXCLUIR) and (RAIZ / r).exists())


def compacto(texto):
    """Mayúsculas sin espacios: la carátula usa espaciado entre letras («C A R R E R A»)."""
    return re.sub(r"\s+", "", texto).upper()


# ---------- .docx ----------

def partes_docx(ruta):
    from lxml import etree
    with zipfile.ZipFile(ruta) as z:
        for nombre in z.namelist():
            if re.fullmatch(r"word/(document|header\d*|footer\d*|footnotes|endnotes)\.xml", nombre):
                yield nombre, etree.fromstring(z.read(nombre))


def texto_docx(ruta):
    lineas = []
    for _, raiz in partes_docx(ruta):
        for p in raiz.iter(W + "p"):
            t = "".join(x.text or "" for x in p.iter(W + "t"))
            if t.strip():
                lineas.append(t)
    return lineas


def colores_docx(ruta):
    """Devuelve (hallazgos, censo de colores) de las corridas de texto, sin contar hipervínculos."""
    hallazgos, censo = [], {}
    for nombre, raiz in partes_docx(ruta):
        for r in raiz.iter(W + "r"):
            if r.getparent().tag == W + "hyperlink":
                continue
            rpr = r.find(W + "rPr")
            if rpr is None:
                continue
            estilo = rpr.find(W + "rStyle")
            if estilo is not None and "hyperlink" in (estilo.get(W + "val") or "").lower():
                continue
            texto = "".join(x.text or "" for x in r.iter(W + "t"))
            color = rpr.find(W + "color")
            if color is not None and (color.get(W + "val") or "").upper() not in ("", "AUTO"):
                valor = color.get(W + "val").upper()
                censo[valor] = censo.get(valor, 0) + 1
                if valor in COLORES_PROHIBIDOS and texto.strip():
                    hallazgos.append(f"{nombre}: color #{valor} ({COLORES_PROHIBIDOS[valor]}) en «{texto.strip()[:60]}»")
            resaltado = rpr.find(W + "highlight")
            if resaltado is not None and resaltado.get(W + "val") not in (None, "none") and texto.strip():
                hallazgos.append(f"{nombre}: resaltado {resaltado.get(W + 'val')} en «{texto.strip()[:60]}»")
    return hallazgos, censo


# ---------- .pdf ----------

def texto_pagina(pagina):
    tp = pagina.get_textpage()
    return tp.get_text_range()


def colores_pdf(documento):
    """Busca caracteres con color de relleno prohibido (rojo de avisos, rojo puro o azul del texto guía)."""
    objetivo = {(0xB0, 0x1E, 0x1E): "B01E1E", (0xFF, 0, 0): "FF0000", (0, 0, 0xFF): "0000FF"}
    hallazgos = []
    for n in range(len(documento)):
        tp = documento[n].get_textpage()
        r, g, b, a = (ctypes.c_uint() for _ in range(4))
        encontrados = {}
        for i in range(tp.count_chars()):
            if pdfium_c.FPDFText_GetFillColor(tp, i, ctypes.byref(r), ctypes.byref(g), ctypes.byref(b), ctypes.byref(a)):
                clave = objetivo.get((r.value, g.value, b.value))
                if clave:
                    encontrados.setdefault(clave, []).append(tp.get_text_range(i, 1))
        for clave, letras in encontrados.items():
            muestra = "".join(letras).strip()
            # Los enlaces de los PDF se pintan en azul: solo cuenta el azul si no es una URL.
            if clave == "0000FF" and re.fullmatch(r"[\w:/.\-#%?=&~@]+", muestra.replace(" ", "")):
                continue
            hallazgos.append(f"página {n + 1}: color #{clave} en «{muestra[:60]}»")
    return hallazgos


# ---------- revisiones ----------

def revisar_marcadores(nombre, lineas, informe):
    hallazgos = []
    for linea in lineas:
        for patron, etiqueta in MARCADORES:
            if patron.search(linea):
                hallazgos.append(f"«{etiqueta}» en «{linea.strip()[:90]}»")
        for texto, dueno in VERSIONES_ESPECIALES.items():
            if texto in linea and dueno not in nombre:
                hallazgos.append(f"texto de VERSIÓN reservado «{texto}» fuera de {dueno}")
    for h in hallazgos:
        informe.append(f"   ✗ {nombre}: {h}")
    return len(hallazgos)


def revisar_caratula(pdf_ruta, documento, informe, imagenes):
    nombre = rel(pdf_ruta)
    p1 = compacto(texto_pagina(documento[0]))
    faltan = [t for t in TEXTOS_CARATULA if compacto(t) not in p1]
    p2 = texto_pagina(documento[1]) if len(documento) > 1 else ""
    una_pagina = re.search(r"Página\s*2\s*de\s*\d+", p2) is not None and "INTEGRANTES" not in re.sub(r"\s+", "", p2)
    imagen = documento[0].render(scale=1.0).to_pil()
    imagenes.append((nombre, imagen))
    if faltan or not una_pagina:
        if faltan:
            informe.append(f"   ✗ {nombre}: faltan en la página 1: {', '.join(faltan)}")
        if not una_pagina:
            informe.append(f"   ✗ {nombre}: la página 2 no numera «Página 2 de N» o repite la carátula")
        return 1
    informe.append(f"   ✓ {nombre}: carátula completa en la página 1 ({len(documento)} páginas)")
    return 0


def revisar_borrados(informe):
    salida = subprocess.run(["git", "grep", "-n", "-I", "-E", BORRADOS, "--", ".",
                             ":(exclude)evidencias", ":(exclude)docs/informe/00_estado_inicial.md",
                             ":(exclude)docs/herramientas/verificar_formato.py"],
                            cwd=RAIZ, capture_output=True, text=True, encoding="utf-8").stdout.splitlines()
    # En generar_bitacoras.py solo se aceptan las líneas del texto de BIT_03 (registro de esa reunión).
    gen = (RAIZ / "docs/herramientas/generar_bitacoras.py").read_text(encoding="utf-8").splitlines()
    inicio = next(i for i, l in enumerate(gen, 1) if l.startswith("BITACORA_03 = {"))
    fin = next(i for i, l in enumerate(gen, 1) if i > inicio and l.startswith("}"))
    hallazgos = []
    for linea in salida:
        archivo, numero, _ = linea.split(":", 2)
        if archivo == "docs/herramientas/generar_bitacoras.py" and inicio <= int(numero) <= fin:
            continue
        hallazgos.append(linea)
    # Texto de los documentos: solo BIT_03 puede nombrar esos archivos.
    for ruta in entregables("*.docx"):
        if "BIT_03" in ruta.name:
            continue
        for l in texto_docx(ruta):
            if re.search(BORRADOS, l):
                hallazgos.append(f"{rel(ruta)}: «{l.strip()[:80]}»")
    for h in hallazgos:
        informe.append(f"   ✗ {h}")
    return hallazgos


def hoja(imagenes, destino, columnas=4, ancho=420):
    from PIL import Image, ImageDraw
    if not imagenes:
        return
    escaladas = [(t, im.resize((ancho, int(im.height * ancho / im.width)))) for t, im in imagenes]
    alto = max(im.height for _, im in escaladas) + 24
    filas = -(-len(escaladas) // columnas)
    lienzo = Image.new("RGB", (ancho * columnas, alto * filas), "white")
    dibujo = ImageDraw.Draw(lienzo)
    for i, (titulo, im) in enumerate(escaladas):
        x, y = (i % columnas) * ancho, (i // columnas) * alto
        lienzo.paste(im, (x, y + 22))
        dibujo.text((x + 6, y + 4), titulo.split("/")[-1], fill=(0, 0, 0))
    lienzo.save(destino)


def comparar_con_modelo(imagenes, destino):
    """Modelo, carátula y diferencia (en rojo lo que cambia): solo deben cambiar los campos variables."""
    from PIL import Image, ImageChops
    modelo = pdfium.PdfDocument(str(MODELO_PDF))[0].render(scale=1.0).to_pil().convert("RGB")
    filas = []
    for titulo, im in imagenes:
        im = im.convert("RGB").resize(modelo.size)
        dif = ImageChops.difference(modelo, im).convert("L").point(lambda v: 255 if v > 40 else 0)
        rojo = Image.new("RGB", modelo.size, (220, 30, 30))
        marcada = Image.composite(rojo, Image.blend(modelo, im, 0.5), dif)
        filas.append((titulo, im, marcada))
    if not filas:
        return
    w, h = modelo.size
    escala = 0.45
    sw, sh = int(w * escala), int(h * escala)
    lienzo = Image.new("RGB", (sw * 3, sh * len(filas)), "white")
    for k, (_, im, marcada) in enumerate(filas):
        lienzo.paste(modelo.resize((sw, sh)), (0, k * sh))
        lienzo.paste(im.resize((sw, sh)), (sw, k * sh))
        lienzo.paste(marcada.resize((sw, sh)), (2 * sw, k * sh))
    lienzo.save(destino)


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    SALIDA.mkdir(parents=True, exist_ok=True)
    informe, total = [], 0

    docx = entregables("*.docx")
    pdfs = entregables("*.pdf")

    informe.append(f"1. Colores y resaltados prohibidos ({', '.join('#' + c for c in COLORES_PROHIBIDOS)}; sin hipervínculos)")
    n = 0
    for ruta in docx:
        hallazgos, censo = colores_docx(ruta)
        lista = ", ".join(f"#{c}×{k}" for c, k in sorted(censo.items(), key=lambda x: -x[1])) or "sin colores explícitos"
        informe.append(f"   {'✗' if hallazgos else '✓'} {rel(ruta)} · censo: {lista}")
        for h in hallazgos:
            informe.append(f"      ✗ {h}")
        n += len(hallazgos)
    for ruta in pdfs:
        hallazgos = colores_pdf(pdfium.PdfDocument(str(ruta)))
        informe.append(f"   {'✗' if hallazgos else '✓'} {rel(ruta)}")
        for h in hallazgos:
            informe.append(f"      ✗ {h}")
        n += len(hallazgos)
    informe.append(f"   Hallazgos: {n}")
    total += n

    informe.append("2. Marcadores de relleno ([COMPLETAR], por completar, TODO, XXX, borrador, provisional) y textos de VERSIÓN reservados")
    n = 0
    for ruta in docx:
        n += revisar_marcadores(rel(ruta), texto_docx(ruta), informe)
    for ruta in pdfs:
        documento = pdfium.PdfDocument(str(ruta))
        lineas = [l for k in range(len(documento)) for l in texto_pagina(documento[k]).splitlines()]
        n += revisar_marcadores(rel(ruta), lineas, informe)
    for ruta in entregables("*.md"):
        if rel(ruta) == "docs/informe/00_estado_inicial.md":
            continue  # foto del estado inicial: no se edita (anexo §4.4)
        n += revisar_marcadores(rel(ruta), ruta.read_text(encoding="utf-8-sig").splitlines(), informe)
    informe.append(f"   Revisados: {len(docx)} .docx, {len(pdfs)} .pdf y los .md · hallazgos: {n}")
    total += n

    sin_pdf = [rel(d) for d in docx if not d.with_suffix(".pdf").exists()]
    informe.append(f"3. Documentos .docx sin .pdf: {len(sin_pdf)}")
    informe.extend(f"   ✗ {f}" for f in sin_pdf)
    total += len(sin_pdf)

    informe.append("4. Carátula oficial en la página 1 de cada PDF (las bitácoras usan la plantilla del docente)")
    imagenes, n = [], 0
    for ruta in pdfs:
        if rel(ruta).startswith("bitacoras/"):
            continue
        n += revisar_caratula(ruta, pdfium.PdfDocument(str(ruta)), informe, imagenes)
    informe.append(f"   Hallazgos: {n}")
    total += n
    hoja(imagenes, SALIDA / "02_portadas.png")
    comparar_con_modelo(imagenes, SALIDA / "03_comparacion_con_el_modelo.png")
    informe.append("   Imágenes: 02_portadas.png (página 1 de cada PDF) y 03_comparacion_con_el_modelo.png "
                   "(modelo | documento | diferencias en rojo)")

    enlaces, rotos = repo.verificar_enlaces()
    informe.append(f"5. Enlaces relativos revisados: {enlaces} · rotos: {len(rotos)}")
    informe.extend(f"   ✗ {r}" for r in rotos)
    total += len(rotos)
    informe.append("   Referencias a los archivos internos borrados (permitidas solo en evidencias/, en la foto inicial y en BIT_03):")
    borrados = revisar_borrados(informe)
    informe.append(f"   Hallazgos: {len(borrados)}")
    total += len(borrados)

    informe.append(f"\nTOTAL DE HALLAZGOS: {total}")
    texto = "\n".join(informe)
    print(texto)
    (SALIDA / "01_verificar_formato.txt").write_text(texto + "\n", encoding="utf-8")
    sys.exit(1 if total else 0)


if __name__ == "__main__":
    main()
