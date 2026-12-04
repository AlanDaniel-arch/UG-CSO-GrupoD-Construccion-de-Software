"""
generar_informe.py — Versión Word del informe final (docs/informe/INFORME_FINAL_GrupoD.md).

Propósito: entregar el informe en .docx y .pdf además de Markdown, sin copiarlo a mano. Convierte el
Markdown con un intérprete pequeño (títulos, párrafos, listas, tablas, bloques de código y citas) y
le antepone la carátula institucional común.
Uso: python docs/herramientas/generar_informe.py
Proyecto: ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
"""
import re

from comun import RAIZ, Documento

ORIGEN = RAIZ / "docs" / "informe" / "INFORME_FINAL_GrupoD.md"
DESTINO = ORIGEN.with_suffix(".docx")


def sin_enlaces(texto):
    """[texto](url) → texto (url) si es externo; texto solo si es una ruta interna del repositorio."""
    def rep(m):
        etiqueta, url = m.group(1), m.group(2)
        return f"{etiqueta} ({url})" if url.startswith("http") else etiqueta
    return re.sub(r"\[([^\]]+)\]\(([^)]+)\)", rep, texto)


def filas_tabla(lineas):
    filas = []
    for l in lineas:
        celdas = [c.strip() for c in l.strip().strip("|").split("|")]
        if all(re.fullmatch(r":?-{3,}:?", c) for c in celdas):
            continue
        filas.append([sin_enlaces(c) for c in celdas])
    return filas


def generar():
    lineas = ORIGEN.read_text(encoding="utf-8").splitlines()
    d = Documento("Informe final U1")
    d.caratula("Informe final del cierre de la Unidad 1",
               "Lo que había, lo que se hizo, lo que se mejoró, lo que hay ahora y la matriz de cumplimiento",
               "1.0", "04 de diciembre de 2026")
    d.indice()
    i = 0
    while i < len(lineas):
        l = lineas[i]
        if i == 0 and l.startswith("# "):  # el título ya está en la carátula
            i += 1; continue
        if l.startswith("```"):
            bloque = []; i += 1
            while i < len(lineas) and not lineas[i].startswith("```"):
                bloque.append(lineas[i]); i += 1
            d.codigo("\n".join(bloque)); i += 1; continue
        if l.startswith("|"):
            bloque = []
            while i < len(lineas) and lineas[i].startswith("|"):
                bloque.append(lineas[i]); i += 1
            filas = filas_tabla(bloque)
            n = len(filas[0])
            d.tabla(filas[0], [f + [""] * (n - len(f)) for f in filas[1:]], tam=7.5 if n > 4 else 8.5)
            continue
        m = re.match(r"^(#{2,4})\s+(.*)", l)
        if m:
            d.titulo(sin_enlaces(m.group(2)), len(m.group(1)) - 1); i += 1; continue
        if re.match(r"^\s*[-*] ", l):
            elementos = []
            while i < len(lineas) and re.match(r"^\s*[-*] ", lineas[i]):
                elementos.append(sin_enlaces(re.sub(r"^\s*[-*] ", "", lineas[i]))); i += 1
            d.lista(elementos); continue
        if re.match(r"^\d+\. ", l):
            elementos = []
            while i < len(lineas) and re.match(r"^\d+\. ", lineas[i]):
                elementos.append(sin_enlaces(re.sub(r"^\d+\. ", "", lineas[i]))); i += 1
            d.lista(elementos, numerada=True); continue
        if l.startswith(">"):
            d.aviso(sin_enlaces(l.lstrip("> ").strip())); i += 1; continue
        if l.strip() in ("", "---"):
            i += 1; continue
        # Las referencias (sección final) llevan sangría francesa.
        if re.match(r"^[A-ZÁÉÍÓÚ][a-záéíóúñ]+, [A-Z]\.", l):
            p = d.parrafo(sin_enlaces(l))
            from docx.shared import Cm
            p.paragraph_format.left_indent = Cm(1.27); p.paragraph_format.first_line_indent = Cm(-1.27)
            i += 1; continue
        d.parrafo(sin_enlaces(l)); i += 1
    return d.guardar(DESTINO)


if __name__ == "__main__":
    generar()
