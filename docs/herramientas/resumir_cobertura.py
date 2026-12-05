# Archivo:   docs/herramientas/resumir_cobertura.py
# Propósito: Resume uno o varios coverage.cobertura.xml (coverlet) por carpeta del código: líneas y ramas
#            cubiertas. Si hay varios archivos (por ejemplo, del proyecto de pruebas y del de la web), une
#            la cobertura línea por línea: una línea cuenta como cubierta si algún archivo la cubre.
# Uso:       python docs/herramientas/resumir_cobertura.py <carpeta-o-xml> [...] > evidencias/.../cobertura.txt
# Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
import sys
import xml.etree.ElementTree as ET
from collections import defaultdict
from pathlib import Path


def archivos_xml(argumentos):
    """Devuelve los coverage.cobertura.xml indicados directamente o encontrados dentro de carpetas."""
    for arg in argumentos:
        ruta = Path(arg)
        if ruta.is_dir():
            yield from sorted(ruta.rglob("coverage.cobertura.xml"))
        else:
            yield ruta


def carpeta_de(paquete, nombre_archivo):
    """Agrupa por ensamblado y primera carpeta: «SistemaGestionISP/Servicios», «SistemaGestionISP.Web/Controllers»…"""
    partes = Path(nombre_archivo.replace("\\", "/")).parts
    if partes and partes[0] == paquete:
        partes = partes[1:]  # con varios proyectos, coverlet usa como raíz la carpeta común (proyecto/src)
    carpeta = partes[0] if len(partes) > 1 else "(raíz)"
    return f"{paquete}/{carpeta}"


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    lineas = defaultdict(dict)      # archivo -> {número: cubierta}
    ramas = defaultdict(dict)       # archivo -> {número: (cubiertas, total)}
    for xml in archivos_xml(sys.argv[1:]):
        clases = ((p.get("name"), c) for p in ET.parse(xml).getroot().iter("package") for c in p.iter("class"))
        for paquete, clase in clases:
            archivo = paquete + "|" + clase.get("filename")
            if "/obj/" in archivo.replace("\\", "/") or archivo.endswith(".cshtml"):
                continue  # código generado (Razor, AssemblyInfo)
            for linea in clase.iter("line"):
                n = int(linea.get("number"))
                cubierta = int(linea.get("hits")) > 0
                lineas[archivo][n] = lineas[archivo].get(n, False) or cubierta
                cond = linea.get("condition-coverage")
                if cond:
                    cub, tot = cond.split("(")[1].rstrip(")").split("/")
                    previo = ramas[archivo].get(n, (0, int(tot)))
                    ramas[archivo][n] = (max(previo[0], int(cub)), int(tot))

    grupos = defaultdict(lambda: [0, 0, 0, 0])
    for archivo, mapa in lineas.items():
        paquete, relativo = archivo.split("|", 1)
        g = grupos[carpeta_de(paquete, relativo)]
        g[0] += sum(mapa.values())
        g[1] += len(mapa)
        g[2] += sum(c for c, _ in ramas[archivo].values())
        g[3] += sum(t for _, t in ramas[archivo].values())

    def pct(a, b):
        return f"{100 * a / b:5.1f} %" if b else "    —  "

    print(f"{'Carpeta':45} {'Líneas':>17} {'Ramas':>17}")
    total = [0, 0, 0, 0]
    for nombre in sorted(grupos):
        g = grupos[nombre]
        total = [t + v for t, v in zip(total, g)]
        print(f"{nombre:45} {g[0]:4}/{g[1]:<4} {pct(g[0], g[1])} {g[2]:4}/{g[3]:<4} {pct(g[2], g[3])}")
    print(f"{'TOTAL':45} {total[0]:4}/{total[1]:<4} {pct(total[0], total[1])} {total[2]:4}/{total[3]:<4} {pct(total[2], total[3])}")


if __name__ == "__main__":
    main()
