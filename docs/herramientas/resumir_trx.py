"""
resumir_trx.py — Convierte el archivo de resultados de `dotnet test` (TRX) en un CSV por prueba.

Propósito: guardar en evidencias/ el resultado real de cada prueba (nombre, clase, resultado y
duración) sin los datos del equipo que trae el TRX (nombre de la máquina y del usuario).
Uso: python docs/herramientas/resumir_trx.py RUTA.trx evidencias/pruebas/05_resultados_dotnet_por_prueba.csv
Proyecto: ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
"""
import csv
import sys
import xml.etree.ElementTree as ET

NS = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}


def resumir(ruta_trx, ruta_csv):
    raiz = ET.parse(ruta_trx).getroot()
    clases = {d.get("id"): d.find("t:TestMethod", NS).get("className")
              for d in raiz.iterfind(".//t:UnitTest", NS)}
    filas = []
    for r in raiz.iterfind(".//t:UnitTestResult", NS):
        clase = clases.get(r.get("testId"), "").split(".")[-1]
        nombre = r.get("testName").split(".")[-1] if "(" not in r.get("testName") else r.get("testName").split(clase + ".")[-1]
        duracion = r.get("duration", "00:00:00")
        h, m, s = duracion.split(":")
        ms = round((int(h) * 3600 + int(m) * 60 + float(s)) * 1000, 1)
        filas.append((clase, nombre, r.get("outcome"), ms))
    filas.sort()
    with open(ruta_csv, "w", newline="", encoding="utf-8") as f:
        w = csv.writer(f)
        w.writerow(["clase", "prueba", "resultado", "duracion_ms"])
        w.writerows(filas)
    aprobadas = sum(1 for f in filas if f[2] == "Passed")
    print(f"{len(filas)} resultados ({aprobadas} aprobados) -> {ruta_csv}")


if __name__ == "__main__":
    if len(sys.argv) != 3:
        sys.exit("Uso: python resumir_trx.py RUTA.trx SALIDA.csv")
    resumir(sys.argv[1], sys.argv[2])
