"""
verificar_repositorio.py — Comprobaciones automáticas de calidad del repositorio antes de una entrega.

Propósito (Fase 7 del cierre de la U1): detectar de forma reproducible lo que una revisión manual pasa
por alto:
  1. enlaces relativos rotos en los archivos .md (incluidas las anclas #sección);
  2. documentos .docx sin su .pdf (regla del grupo);
  3. bloques catch vacíos en C# y JavaScript (V2 §7.1);
  4. posibles secretos (pwd=, password) — cada coincidencia se clasifica como marcador de posición
     documentado o como hallazgo real;
  5. datos personales conocidos que no deben volver a publicarse.
Uso: python docs/herramientas/verificar_repositorio.py [raiz]   (código de salida 1 si hay hallazgos)
Proyecto: ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
"""
import hashlib
import re
import subprocess
import sys
import unicodedata
from pathlib import Path
from urllib.parse import unquote

RAIZ = Path(sys.argv[1]).resolve() if len(sys.argv) > 1 else Path(__file__).resolve().parents[2]
EXCLUIR = {".git", "bin", "obj", "node_modules", "logs", "__pycache__", "lib"}  # lib: librerías de terceros (wwwroot/lib)

# Valores de ejemplo que sí pueden aparecer: no son contraseñas reales.
MARCADORES_PERMITIDOS = [
    "Pwd=TU_CLAVE", "Pwd=CLAVE", "Pwd=p;", "Pwd=USUARIO",           # marcadores en instrucciones y pruebas
    "current-password", "type=\"password\"", "login-pass",           # atributos HTML del formulario de ingreso
    "MYSQL_ALLOW_EMPTY_PASSWORD",                                    # contenedor desechable del CI (sin contraseña)
    "(user, password)", "[user, password]", "login(user, password)",  # nombres de parámetros en las pruebas JS
    "`Pwd=root`", "CadenaPorDefecto",                                # documentación del valor por defecto ELIMINADO (E2)
    "DataType.Password",                                             # atributo del campo de contraseña del formulario web
]
# Huellas SHA-256 de los datos personales que se borraron del historial (05/12/2026). Solo se guardan las
# huellas: así el verificador no vuelve a publicar los datos que busca. Teléfono: sus últimos 9 dígitos.
# Correo: los primeros 21 caracteres del usuario, en minúsculas.
HUELLAS_TELEFONO = {"907a0098e8046b3082690f9e0f9b5627de394eb4c66cfe6aeb1608c601d190a2"}
HUELLAS_CORREO = {"aa1e16ad3290026608df749f4cbb332285583f17eea3e28055348f00a8fa2f72"}
LARGO_CORREO = 21


def archivos(patron):
    for ruta in RAIZ.rglob(patron):
        if not EXCLUIR.intersection(ruta.relative_to(RAIZ).parts):
            yield ruta


def ancla_github(titulo):
    """Convierte un título Markdown en el ancla que genera GitHub."""
    texto = titulo.strip().lower()
    texto = re.sub(r"[^\w\- ]", "", texto, flags=re.UNICODE)
    return texto.replace(" ", "-")


def anclas_de(md):
    return {ancla_github(m.group(2)) for m in re.finditer(r"^(#{1,6})\s+(.+?)\s*$", md.read_text(encoding="utf-8-sig"), re.M)}


def verificar_enlaces():
    fallos, total = [], 0
    for md in archivos("*.md"):
        texto = md.read_text(encoding="utf-8-sig")
        texto = re.sub(r"```.*?```", "", texto, flags=re.S)  # los bloques de código no tienen enlaces
        for m in re.finditer(r"\[[^\]]*\]\(([^)\s]+)\)", texto):
            destino = m.group(1)
            if re.match(r"^(https?:|mailto:)", destino):
                continue
            total += 1
            ruta_txt, _, ancla = destino.partition("#")
            objetivo = (md.parent / unquote(ruta_txt)).resolve() if ruta_txt else md
            if not objetivo.exists():
                fallos.append(f"{md.relative_to(RAIZ)} → {destino} (no existe)")
            elif ancla and objetivo.suffix == ".md" and unicodedata.normalize("NFC", unquote(ancla)) not in anclas_de(objetivo):
                fallos.append(f"{md.relative_to(RAIZ)} → {destino} (ancla inexistente)")
    return total, fallos


def verificar_pdf():
    faltan = [str(d.relative_to(RAIZ)) for d in archivos("*.docx")
              if "herramientas" not in d.parts and not d.with_suffix(".pdf").exists()]
    return faltan


def verificar_catch():
    patron = re.compile(r"catch\s*(\([^)]*\))?\s*\{\s*\}")
    hallazgos = []
    for ext in ("*.cs", "*.js", "*.cjs"):
        for f in archivos(ext):
            for n, linea in enumerate(f.read_text(encoding="utf-8-sig").splitlines(), 1):
                if patron.search(linea):
                    hallazgos.append(f"{f.relative_to(RAIZ)}:{n}: {linea.strip()}")
    return hallazgos


def verificar_secretos():
    salida = subprocess.run(["git", "grep", "-n", "-I", "-i", "-E", "pwd=|password", "--", ".",
                             ":(exclude)docs/herramientas/verificar_repositorio.py",   # este script contiene el patrón
                             ":(exclude)evidencias/verificacion-final",              # y sus propias salidas guardadas
                             ":(exclude)proyecto/src/SistemaGestionISP.Web/wwwroot/lib"], cwd=RAIZ,  # librerías de terceros
                            capture_output=True, text=True, encoding="utf-8").stdout.splitlines()
    reales, permitidos = [], []
    for linea in salida:
        (permitidos if any(m.lower() in linea.lower() for m in MARCADORES_PERMITIDOS) else reales).append(linea)
    return reales, permitidos


def verificar_datos_personales():
    """
    Busca en todos los archivos de texto versionados los datos personales borrados del historial, comparando
    huellas: números de 9 o más dígitos (sin espacios, guiones ni «+») y palabras del largo del correo.
    """
    huella = lambda texto: hashlib.sha256(texto.encode("utf-8")).hexdigest()
    rutas = subprocess.run(["git", "ls-files", "-z"], cwd=RAIZ, capture_output=True, text=True, encoding="utf-8").stdout.split("\0")
    hallazgos = []
    for relativa in filter(None, rutas):
        ruta = RAIZ / relativa
        try:
            texto = ruta.read_text(encoding="utf-8-sig")
        except (UnicodeDecodeError, OSError):
            continue  # binarios (imágenes, .docx, .pdf): se revisan aparte, al reescribir el historial
        for n, linea in enumerate(texto.splitlines(), 1):
            numeros = (re.sub(r"\D", "", t) for t in re.findall(r"\+?\d[\d\s-]{7,16}\d", linea))
            palabras = (t.lower()[:LARGO_CORREO] for t in re.findall(rf"[A-Za-z0-9._%+-]{{{LARGO_CORREO},}}", linea))
            if any(len(d) >= 9 and huella(d[-9:]) in HUELLAS_TELEFONO for d in numeros) or \
                    any(huella(w) in HUELLAS_CORREO for w in palabras):
                hallazgos.append(f"{relativa}:{n} (valor oculto)")
    return hallazgos


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    hay_fallos = False
    total, rotos = verificar_enlaces()
    print(f"1. Enlaces relativos revisados: {total} · rotos: {len(rotos)}")
    for r in rotos: print("   ✗", r)
    faltan = verificar_pdf()
    print(f"2. Documentos .docx sin .pdf: {len(faltan)}")
    for f in faltan: print("   ✗", f)
    vacios = verificar_catch()
    print(f"3. Bloques catch vacíos (C# y JS): {len(vacios)}")
    for v in vacios: print("   ✗", v)
    reales, permitidos = verificar_secretos()
    print(f"4. Coincidencias de 'pwd=|password': {len(reales) + len(permitidos)} · marcadores de ejemplo: {len(permitidos)} · a revisar: {len(reales)}")
    for p in permitidos: print("   · (ejemplo)", p[:150])
    for r in reales: print("   ✗", r[:150])
    personales = verificar_datos_personales()
    print(f"5. Datos personales conocidos en archivos versionados: {len(personales)}")
    for p in personales: print("   ✗", p[:150])
    hay_fallos = bool(rotos or faltan or vacios or reales or personales)
    print("RESULTADO:", "CON HALLAZGOS" if hay_fallos else "OK, sin hallazgos")
    return 1 if hay_fallos else 0


if __name__ == "__main__":
    sys.exit(main())
