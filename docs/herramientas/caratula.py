"""
caratula.py — Carátula oficial del Grupo D a partir de la carátula modelo (caratula_modelo.docx).

Propósito: que todos los entregables tengan la misma carátula, el mismo encabezado y el mismo pie
(anexo de formato, §1). No se redibuja nada: se copia el modelo (logo, fondo, recuadro GRUPO D, tabla
de datos, integrantes) y solo se cambian los campos variables:
  - título del documento (línea 7 del modelo, en lugar de «Proyecto grupal · Repositorio único…»);
  - filas nuevas ACTIVIDAD, VERSIÓN y FECHA al inicio de la tabla de datos, con el estilo de sus filas;
  - año de la última línea.
Como la carátula se monta delante de documentos con estilos propios, cada párrafo y cada corrida de la
carátula lleva su formato explícito (Calibri, tamaño y espaciado del modelo): así se ve igual en todos.

Uso como módulo:
    from caratula import aplicar
    aplicar("ruta.docx", titulo=..., actividad=..., version=..., fecha=..., quitar_portada=True)
    aplicar(doc_python_docx, ...)  → devuelve el documento compuesto (sin guardar)
Uso por línea de comandos (carátula sola, para compararla con el modelo):
    python docs/herramientas/caratula.py SALIDA.docx "Título" "Actividad" "Versión" "Fecha"
Proyecto: ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
"""
import copy
import textwrap
import sys
from pathlib import Path

from docx import Document
from docx.oxml import OxmlElement
from docx.oxml.ns import qn

MODELO = Path(__file__).with_name("caratula_modelo.docx")
LINEA_7 = "Proyecto grupal · Repositorio único de entregas"
# Márgenes del cuerpo del modelo (sección 2, en twips): superior, inferior, izquierdo, derecho, encabezado, pie.
MARGENES_CUERPO = {"top": "1500", "bottom": "1300", "left": "1440", "right": "1440", "header": "600", "footer": "600"}


def _hijo(padre, etiqueta, primero=False):
    """Devuelve el hijo w:etiqueta del elemento, creándolo si no existe."""
    el = padre.find(qn(etiqueta))
    if el is None:
        el = OxmlElement(etiqueta)
        if primero:
            padre.insert(0, el)
        else:
            padre.append(el)
    return el


def _fijar_formato(raiz):
    """
    Hace explícito el formato que el modelo toma de sus valores por defecto (Calibri 11, interlineado
    sencillo, espaciado 0), para que el documento anfitrión no lo cambie con su propio estilo Normal.
    """
    for p in raiz.iter(qn("w:p")):
        ppr = _hijo(p, "w:pPr", primero=True)
        esp = ppr.find(qn("w:spacing"))
        if esp is None:
            esp = OxmlElement("w:spacing")
            # w:spacing va después de pStyle/keepNext… y antes de w:jc; insertarlo antes de jc basta aquí.
            jc = ppr.find(qn("w:jc"))
            (jc.addprevious(esp) if jc is not None else ppr.append(esp))
        for atributo, valor in (("w:before", "0"), ("w:after", "0"), ("w:line", "240"), ("w:lineRule", "auto")):
            if esp.get(qn(atributo)) is None:
                esp.set(qn(atributo), valor)
        if ppr.find(qn("w:ind")) is None:  # sin sangría aunque el estilo Normal del anfitrión la tenga
            ind = OxmlElement("w:ind")
            ind.set(qn("w:left"), "0"); ind.set(qn("w:right"), "0"); ind.set(qn("w:firstLine"), "0")
            esp.addnext(ind)  # orden del esquema: spacing → ind → … → jc
    for r in raiz.iter(qn("w:r")):
        rpr = _hijo(r, "w:rPr", primero=True)
        fuentes = rpr.find(qn("w:rFonts"))
        if fuentes is None:
            fuentes = OxmlElement("w:rFonts")
            rpr.insert(0, fuentes)
        for atributo in ("w:ascii", "w:hAnsi", "w:eastAsia", "w:cs"):
            fuentes.set(qn(atributo), "Calibri")
        if rpr.find(qn("w:sz")) is None:
            sz = OxmlElement("w:sz"); sz.set(qn("w:val"), "22"); rpr.append(sz)
            szcs = OxmlElement("w:szCs"); szcs.set(qn("w:val"), "22"); rpr.append(szcs)
        if rpr.find(qn("w:kern")) is None:
            # Sin interletraje, como el modelo: algunos anfitriones lo activan por defecto (w:kern 2) y
            # estrechan los títulos de la carátula. Orden del esquema: … spacing, w, kern, position, sz …
            kern = OxmlElement("w:kern"); kern.set(qn("w:val"), "0")
            siguiente = next((rpr.find(qn(t)) for t in ("w:position", "w:sz", "w:szCs", "w:highlight", "w:u",
                                                       "w:effect", "w:bdr", "w:shd", "w:fitText", "w:vertAlign",
                                                       "w:rtl", "w:cs", "w:em", "w:lang", "w:eastAsianLayout")
                              if rpr.find(qn(t)) is not None), None)
            (siguiente.addprevious(kern) if siguiente is not None else rpr.append(kern))


def _elementos_portada(doc):
    """Elementos del cuerpo que forman la carátula: hasta el párrafo que cierra su sección, incluido."""
    for el in doc.element.body:
        yield el
        if el.tag == qn("w:p") and el.find(".//" + qn("w:sectPr")) is not None:
            return


def _texto_celda(celda, texto):
    """Cambia el texto de la celda conservando el formato de su primera corrida."""
    p = celda.paragraphs[0]
    for extra in celda.paragraphs[1:]:
        extra._p.getparent().remove(extra._p)
    corridas = p._p.findall(".//" + qn("w:r"))
    for r in corridas[1:]:
        r.getparent().remove(r)
    for h in p._p.findall(qn("w:hyperlink")):  # la fila modelo no debe arrastrar un hipervínculo
        h.getparent().remove(h)
    if corridas:
        corridas[0].find(qn("w:t")).text = texto
    else:
        p.add_run(texto)


def construir(titulo, actividad, version, fecha=None, anio="2026"):
    """Devuelve la carátula (documento de 2 secciones: carátula y cuerpo vacío) con los campos variables."""
    d = Document(str(MODELO))
    parrafos = d.paragraphs
    linea7 = next(p for p in parrafos if p.text.strip() == LINEA_7)
    linea7.runs[0].text = titulo
    for r in linea7.runs[1:]:
        r.text = ""
    anio_p = next(p for p in parrafos if p.text.strip() == "2026")
    anio_p.runs[0].text = str(anio)

    datos = next(t for t in d.tables if t.rows[0].cells[0].text.strip() == "DOCENTE")
    modelo_fila = datos.rows[0]._tr
    nuevas = [("ACTIVIDAD", actividad), ("VERSIÓN", version)] + ([("FECHA", fecha)] if fecha else [])
    from docx.table import _Row
    for etiqueta, valor in nuevas:  # se insertan en orden, todas antes de la fila DOCENTE
        fila = copy.deepcopy(modelo_fila)
        modelo_fila.addprevious(fila)
        celdas = _Row(fila, datos).cells
        _texto_celda(celdas[0], etiqueta)
        _texto_celda(celdas[1], valor)

    # El cuerpo del modelo trae un separador vacío: el documento anfitrión pone su propio contenido.
    cuerpo = d.element.body
    sect_final = cuerpo[-1]
    corte = next(i for i, el in enumerate(cuerpo) if el.find(".//" + qn("w:sectPr")) is not None)
    for el in list(cuerpo)[corte + 1:-1]:
        cuerpo.remove(el)
    _compactar(d, titulo)
    _fijar_formato(cuerpo)
    assert sect_final.tag == qn("w:sectPr")
    return d


def _compactar(d, titulo, por_linea=90, alto_linea=276):
    """Si el título ocupa más de una línea, quita ese alto de los espacios verticales de la carátula.

    Así la lista de integrantes no baja hasta los arcos del fondo y la carátula sigue en una sola página.
    Se recorta, en este orden, el espacio después de «CARRERA DE SOFTWARE», los dos separadores vacíos
    que siguen a las tablas y el que precede a «Guayaquil – Ecuador», sin bajar de un mínimo legible.
    """
    extra = (max(1, len(textwrap.wrap(titulo, por_linea))) - 1) * alto_linea
    if not extra:
        return
    pars = d.paragraphs
    carrera = next(p for p in pars if p.text.strip() == "CARRERA DE SOFTWARE")
    ciudad = next(p for p in pars if p.text.strip().startswith("Guayaquil"))
    cuerpo = d.element.body
    vacios = [el for el in cuerpo if el.tag == qn("w:p") and not "".join(t.text or "" for t in el.iter(qn("w:t"))).strip()
              and el.getprevious() is not None and el.getprevious().tag == qn("w:tbl")]
    huecos = [(carrera._p, 300)] + [(v, 160) for v in vacios[:2]] + [(ciudad._p.getprevious(), 300)]
    for parrafo, minimo in huecos:
        sp = parrafo.find(qn("w:pPr") + "/" + qn("w:spacing"))
        if sp is None or extra <= 0:
            continue
        actual = int(sp.get(qn("w:after"), "0"))
        quitar = min(extra, max(0, actual - minimo))
        sp.set(qn("w:after"), str(actual - quitar))
        extra -= quitar


def tiene_caratula_oficial(doc):
    """Indica si el documento ya empieza con la carátula oficial (tabla de datos con ACTIVIDAD y CÓDIGO / PARALELO)."""
    for t in doc.tables[:4]:
        etiquetas = [f.cells[0].text.strip() for f in t.rows]
        if "ACTIVIDAD" in etiquetas and "CÓDIGO / PARALELO" in etiquetas:
            return True
    return False


def actualizar(doc, titulo, actividad, version, fecha=None, anio="2026"):
    """Cambia los campos variables de una carátula oficial ya montada (por ejemplo, la del V2 en el diseño v3.1)."""
    parrafos = doc.paragraphs
    i = next(k for k, p in enumerate(parrafos) if p.text.strip() == "CONSTRUCCIÓN DE SOFTWARE")
    linea7 = parrafos[i + 1]
    linea7.runs[0].text = titulo
    for r in linea7.runs[1:]:
        r.text = ""
    datos = next(t for t in doc.tables[:4] if any(f.cells[0].text.strip() == "ACTIVIDAD" for f in t.rows))
    valores = {"ACTIVIDAD": actividad, "VERSIÓN": version, "FECHA": fecha}
    for fila in datos.rows:
        etiqueta = fila.cells[0].text.strip()
        if etiqueta in valores and valores[etiqueta] is not None:
            _texto_celda(fila.cells[1], valores[etiqueta])
    anio_p = next(p for p in parrafos[i:] if p.text.strip().isdigit() and len(p.text.strip()) == 4)
    anio_p.runs[0].text = str(anio)
    return doc


def _quitar_portada(doc):
    """Borra la portada anterior: todo lo que hay antes del primer salto de página o de sección."""
    cuerpo = doc.element.body
    for i, el in enumerate(cuerpo):
        tiene_salto = any(br.get(qn("w:type")) == "page" for br in el.iter(qn("w:br"))) \
            or el.find(".//" + qn("w:sectPr")) is not None or el.find(".//" + qn("w:pageBreakBefore")) is not None
        if tiene_salto:
            fin = i if el.find(".//" + qn("w:pageBreakBefore")) is not None and el.find(".//" + qn("w:sectPr")) is None \
                and not any(br.get(qn("w:type")) == "page" for br in el.iter(qn("w:br"))) else i + 1
            for e in list(cuerpo)[:fin]:
                cuerpo.remove(e)
            return fin
    raise ValueError("El documento no tiene salto de página ni de sección: no se puede ubicar su portada")


def _quitar_hasta(doc, inicio_cuerpo):
    """Borra la portada anterior cuando no termina en un salto: todo lo que precede al párrafo que empieza
    con el texto indicado (el primer párrafo del cuerpo)."""
    cuerpo = doc.element.body
    for i, el in enumerate(cuerpo):
        texto = "".join(t.text or "" for t in el.iter(qn("w:t"))).strip()
        if texto.startswith(inicio_cuerpo):
            for e in list(cuerpo)[:i]:
                cuerpo.remove(e)
            return i
    raise ValueError(f"No se encontró el inicio del cuerpo «{inicio_cuerpo}»")


def _reasignar_secciones(doc):
    """
    Las secciones del cuerpo usan el encabezado y el pie del modelo (los de la última sección, que es la del
    modelo) y sus márgenes; la sección de la carátula conserva el fondo y no lleva pie.
    """
    secciones = list(doc.element.body.iter(qn("w:sectPr")))
    final = secciones[-1]
    refs_modelo = [copy.deepcopy(r) for r in final if r.tag in (qn("w:headerReference"), qn("w:footerReference"))]
    for s in secciones[1:]:  # la primera es la de la carátula
        for r in list(s):
            if r.tag in (qn("w:headerReference"), qn("w:footerReference"), qn("w:titlePg")):
                s.remove(r)
        for r in reversed(refs_modelo):
            s.insert(0, copy.deepcopy(r))
        pgmar = s.find(qn("w:pgMar"))
        if pgmar is not None:
            for k, v in MARGENES_CUERPO.items():
                pgmar.set(qn("w:" + k), v)
        tipo = s.find(qn("w:pgNumType"))
        if tipo is not None:
            s.remove(tipo)  # numeración continua y arábiga: la carátula cuenta como página 1 (anexo §1.6)


def _parte_tema(doc):
    """Parte del tema de Office del documento (word/theme/theme1.xml) o None."""
    for rel in doc.part.rels.values():
        if rel.reltype.endswith("/theme"):
            return rel.target_part
    return None


def _vacio(el):
    """Párrafo sin texto, sin imágenes, sin campos y sin salto de sección."""
    texto = "".join(t.text or "" for t in el.iter(qn("w:t"))).strip()
    return (el.tag == qn("w:p") and not texto
            and el.find(".//" + qn("w:drawing")) is None and el.find(".//" + qn("w:sectPr")) is None
            and el.find(".//" + qn("w:fldChar")) is None and el.find(".//" + qn("w:br")) is None)


def normalizar(doc):
    """
    Ajustes de forma comunes a todos los documentos con la carátula oficial (no tocan el contenido):
    encabezado, pie y márgenes del modelo en el cuerpo; fuente explícita en el encabezado y el pie; y sin
    párrafos vacíos de espaciado justo antes de un «salto de página antes» (con los márgenes del modelo
    dejaban páginas en blanco).
    """
    _reasignar_secciones(doc)
    seccion = doc.sections[-1]
    _fijar_formato(seccion.header._element)
    _fijar_formato(seccion.footer._element)
    cuerpo = doc.element.body
    for el in list(cuerpo):
        if el.tag == qn("w:p") and el.find(qn("w:pPr") + "/" + qn("w:pageBreakBefore")) is not None:
            anterior = el.getprevious()
            while anterior is not None and _vacio(anterior):
                siguiente = anterior.getprevious()
                cuerpo.remove(anterior)
                anterior = siguiente
    return doc


def aplicar(documento, titulo, actividad, version, fecha=None, anio="2026", quitar_portada=False, destino=None):
    """
    Monta la carátula oficial delante del documento. quitar_portada: False (no tiene portada), True (la portada
    termina en el primer salto de página o de sección) o el texto con que empieza el cuerpo. Los estilos del cuerpo son los del documento (se copian
    a la carátula antes de componer), así que el contenido no cambia de aspecto.
    documento: ruta a un .docx o un objeto Document. Si es ruta y no hay destino, se sobrescribe.
    """
    from docxcompose.composer import Composer
    ruta = None
    if isinstance(documento, (str, Path)):
        ruta = Path(documento)
        documento = Document(str(ruta))
    if tiene_caratula_oficial(documento):
        actualizar(documento, titulo, actividad, version, fecha, anio)
        for el in list(_elementos_portada(documento)):
            _fijar_formato(el)
        normalizar(documento)
        if destino or ruta:
            documento.save(str(destino or ruta))
        return documento
    if isinstance(quitar_portada, str):
        _quitar_hasta(documento, quitar_portada)
    elif quitar_portada:
        _quitar_portada(documento)
    portada = construir(titulo, actividad, version, fecha, anio)
    # Los estilos del anfitrión pasan a la carátula: la carátula no los usa (todo es explícito) y así el
    # compositor no cambia el aspecto del cuerpo al combinar estilos con el mismo nombre.
    portada.part._styles_part._element = copy.deepcopy(documento.part._styles_part._element)
    # Igual con el tema: los títulos usan sus fuentes (majorHAnsi/minorHAnsi); la carátula tiene fuentes explícitas.
    tema_anfitrion = _parte_tema(documento)
    tema_portada = _parte_tema(portada)
    if tema_anfitrion is not None and tema_portada is not None:
        tema_portada._blob = tema_anfitrion.blob
    compositor = Composer(portada)
    compositor.append(documento)
    resultado = compositor.doc
    normalizar(resultado)
    resultado.core_properties.title = titulo
    if destino or ruta:
        resultado.save(str(destino or ruta))
    return resultado


if __name__ == "__main__":
    if len(sys.argv) < 5:
        sys.exit("Uso: python caratula.py SALIDA.docx TITULO ACTIVIDAD VERSION [FECHA] [AÑO]")
    construir(*sys.argv[2:5], *(sys.argv[5:7])).save(sys.argv[1])
    print("Carátula:", sys.argv[1])
