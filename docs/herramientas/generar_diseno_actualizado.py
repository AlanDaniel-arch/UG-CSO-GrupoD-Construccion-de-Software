"""
generar_diseno_actualizado.py — Diseño Detallado ACTUALIZADO (versión 3.0) a partir del documento maestro V2.

Propósito: entregable de la U1·S6 («adjuntar el documento de diseño detallado ACTUALIZADO»). No se
reescribe el V2: se toma su .docx tal cual (carátula, autores, capítulos y anexos) y se le aplican
cambios trazables:
  1. reemplazos exactos de texto (versión, rutas, xUnit, ISP_DB_CONNECTION, estados);
  2. estados actualizados en las Tablas 20, 21, 25 y 32;
  3. tabla «Control de cambios de la versión 3.0» después del historial de versiones;
  4. índice de contenidos automático (campo TOC) en lugar del índice escrito a mano;
  5. capítulo 15 nuevo con la arquitectura real, CC-01, excepciones, pruebas y avance recalculado.
Cada reemplazo que no encuentra su texto se informa: así el documento no cambia en silencio.

Uso: python docs/herramientas/generar_diseno_actualizado.py
Proyecto: ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
"""
import copy
import csv
import re

from comun import RAIZ, Documento, REFERENCIAS

V2 = RAIZ / "unidad-1" / "semana-04_T1_avance-2" / "Diseno_Detallado_GrupoD_v2.docx"
DESTINO = RAIZ / "unidad-1" / "semana-06_T1_entrega-parcial" / "Diseno_Detallado_GrupoD_Actualizado.docx"
EVID = RAIZ / "evidencias"

REEMPLAZOS = [
    ("Documento maestro v2.0", "Documento maestro v3.0"),
    ("2.0 · 25 de noviembre de 2026", "3.0 · 03 de diciembre de 2026 (actualización para la entrega parcial)"),
    ("GD-CSO-ISP-DM-002", "GD-CSO-ISP-DM-003"),
    ("2.0 · Vigente para el primer parcial (Unidad 1)", "3.0 · Vigente para la entrega parcial (Unidad 1); actualiza la versión 2.0"),
    ("proyecto/src/index.html.html", "proyecto/src/prototipo-web/index.html"),
    ("proyecto/src/base_datos_isp..sql", "proyecto/database/base_datos_isp.sql"),
    ("index.html.html abierto localmente", "proyecto/src/prototipo-web/index.html abierto localmente"),
    ("proyecto/tests/plan de pruebas.md", "proyecto/tests/plan_de_pruebas.md"),
    ("xUnit o MSTest (por confirmar)", "xUnit 2.5 con coverlet (CC-03)"),
    ("node:test → xUnit/MSTest", "node:test · xUnit"),
    ("configurar la cadena de conexión en appsettings.json y ejecutar dotnet restore, dotnet build, dotnet run y dotnet test",
     "definir la variable de entorno ISP_DB_CONNECTION (CC-04) y ejecutar dotnet build proyecto/SistemaGestionISP.sln, "
     "dotnet run --project proyecto/src/SistemaGestionISP y dotnet test proyecto/SistemaGestionISP.sln (detalle en §15.6)"),
    ("Este mecanismo usa hoy bloques catch vacíos, que deben corregirse (sección 7.3).",
     "En la versión 3.0 los bloques catch vacíos se reemplazaron por registrarFallo(), que registra el error y avisa al usuario (§15.4)."),
    ("node --test proyecto/tests/prototipo.test.cjs. El resultado esperado es 16 pruebas aprobadas y 0 fallidas.",
     "node --test proyecto/tests/prototipo.test.cjs. El resultado esperado en la versión 3.0 es 26 pruebas aprobadas y 0 fallidas."),
    ("Estado de avance al 25 de noviembre de 2026", "Estado de avance al 03 de diciembre de 2026 (recalculado, §15.7)"),
    ("Cambio propuesto para la entrega parcial", "Cambio CC-01 (aplicado en la versión 3.0)"),
    ("Prueba unitaria por crear", "AuthServiceTests (xUnit)"),
    ("El diseño de «Acceso y roles» es parcial porque falta aplicar el cambio CC-01 (bloqueo de cuentas).",
     "Versión 3.0: CC-01 aplicado, por eso el diseño de «Acceso y roles» pasa a completo. El componente ASP.NET se calcula por capas y por RF (§15.7)."),
]

# Tabla 32 recalculada (ver §15.7): (módulo, diseño, prototipo, pruebas, asp.net, avance)
AVANCE = [
    ("M1 · Clientes y Contratos", "Completo", "Completo", "Completo", "Parcial: 2 de 5 RF en datos y servicios", "76 %"),
    ("M2 · Planes y Equipos", "Completo", "Completo", "Completo", "Parcial: 2 de 4 RF", "77,5 %"),
    ("M3 · Facturación y Pagos", "Completo", "Completo", "Completo", "Parcial: 5 de 6 RF", "82,5 %"),
    ("M4 · Servicio y Soporte", "Completo", "Completo", "Completo", "Parcial: 4 de 5 RF", "82 %"),
    ("Acceso y roles", "Completo", "Completo", "Completo", "Parcial: 3 de 3 RF", "85 %"),
]


def reemplazar_en_parrafo(parrafo, viejo, nuevo):
    """Reemplaza texto aunque esté repartido en varios runs, conservando el formato de los demás runs."""
    from docx.text.run import Run
    hechos = 0
    while viejo in parrafo.text:
        # Todos los runs, también los que están dentro de hipervínculos (parrafo.runs no los incluye).
        runs = [Run(r, parrafo) for r in parrafo._p.xpath(".//w:r")]
        textos = [r.text for r in runs]
        completo = "".join(textos)
        if viejo not in completo:
            break
        inicio = completo.index(viejo); fin = inicio + len(viejo)
        pos = 0
        primero = None
        for r, t in zip(runs, textos):
            a, b = pos, pos + len(t)
            pos = b
            if b <= inicio or a >= fin:
                continue
            if primero is None:
                primero = r
                r.text = t[: max(0, inicio - a)] + nuevo + (t[fin - a:] if fin <= b else "")
            else:
                r.text = t[fin - a:] if fin < b else ""
        hechos += 1
        if hechos > 5:
            break
    return hechos


def todos_los_parrafos(doc):
    for p in doc.paragraphs:
        yield p
    for seccion in doc.sections:  # encabezados y pies («Documento maestro v2.0»)
        for parte in (seccion.header, seccion.footer, seccion.first_page_header, seccion.first_page_footer):
            yield from parte.paragraphs
    for t in doc.tables:
        for fila in t.rows:
            for celda in fila.cells:
                yield from celda.paragraphs


def tabla_con(doc, *textos):
    for t in doc.tables:
        contenido = " ".join(c.text for fila in t.rows for c in fila.cells)
        if all(x in contenido for x in textos):
            return t
    raise LookupError(f"No se encontró la tabla con {textos}")


def poner_celda(celda, texto):
    """Cambia el texto de una celda conservando el formato del primer run."""
    parrafos = celda.paragraphs
    if parrafos and parrafos[0].runs:
        parrafos[0].runs[0].text = texto
        for r in parrafos[0].runs[1:]:
            r.text = ""
        for p in parrafos[1:]:
            p._p.getparent().remove(p._p)
    else:
        celda.text = texto


def fila_que_empieza(tabla, texto):
    for fila in tabla.rows:
        if fila.cells[0].text.strip().startswith(texto):
            return fila
    raise LookupError(texto)


def mover_antes(elementos, referencia):
    for e in elementos:
        referencia.addprevious(e)


def actualizar_tablas(doc):
    t20 = tabla_con(doc, "Code smell", "Evidencia en el código")
    for inicio, estado in [("Obsesión por primitivos", "Corregido en C# (v3.0)"), ("Excepciones silenciadas", "Corregido (v3.0)"),
                           ("Datos sensibles en el cliente", "Corregido en C#; el prototipo es de demostración (v3.0)"),
                           ("Lógica frágil de códigos", "Corregido en C# (v3.0)"), ("Dato redundante", "Mitigado (v3.0)")]:
        poner_celda(fila_que_empieza(t20, inicio).cells[-1], estado)
    t21 = tabla_con(doc, "Nivel", "Caja gris")
    fila = fila_que_empieza(t21, "Integración")
    poner_celda(fila.cells[-1], "Aprobado (v3.0: 14/14)")
    t25 = tabla_con(doc, "Fallo potencial", "Técnica")
    for inicio, comp, verif in [("Credenciales inválidas", None, "AuthServiceTests; evidencia de consola"),
                                ("Tres intentos fallidos", None, "AuthServiceTests; RepositoriosMySqlTests"),
                                ("Pérdida de conexión", "ConexionBD · PoliticaReintentos", "PoliticaReintentosTests; prueba con MySQL detenido")]:
        f = fila_que_empieza(t25, inicio)
        if comp: poner_celda(f.cells[2], comp)
        poner_celda(f.cells[3], verif)
        poner_celda(f.cells[4], "Implementado (v3.0)")
    t32 = tabla_con(doc, "Diseño 20 %", "Prototipo 30 %")
    for nombre, *valores in AVANCE:
        f = fila_que_empieza(t32, nombre.split(" ·")[0] if "·" in nombre else nombre)
        for i, v in enumerate(valores, 1):
            poner_celda(f.cells[i], v)
    t2 = tabla_con(doc, "27/10/2026", "Descripción del cambio")
    nueva = copy.deepcopy(t2.rows[-1]._tr)
    t2._tbl.append(nueva)
    for celda, texto in zip(t2.rows[-1].cells, ["3.0", "03/12/2026",
            "Actualización para la entrega parcial: control de cambios CC-01 a CC-12, rutas corregidas, arquitectura real implementada, "
            "excepciones propias y tolerancia a fallos, estrategia de pruebas con resultados y avance recalculado (capítulo 15).",
            "Grupo D"]):
        poner_celda(celda, texto)


def control_de_cambios(d, ancla):
    """Inserta la tabla de control de cambios v3.0 después del historial de versiones."""
    cuerpo = d.doc.element.body
    n = len(cuerpo)
    d.titulo("CONTROL DE CAMBIOS DE LA VERSIÓN 3.0", 2)
    d.parrafo("Cambios aplicados según el procedimiento de la Tabla 28. Cada cambio tiene su evidencia en el repositorio; la aprobación en reunión (paso 3) y el issue CC-NN (paso 1) quedan pendientes de registro por el grupo.")
    d.tabla(["ID", "Cambio", "Sección", "Motivo", "Evidencia", "Aprobación"], [
        ("CC-01", "Columnas intentos_fallidos y bloqueada en usuarios", "§6.4, §9.3, Anexo B", "RNF-05 y foro S6", "base_datos_isp.sql; cambios/CC-01 marcado como aplicado", "[COMPLETAR]"),
        ("CC-02", "Rutas corregidas: prototipo-web/index.html, database/base_datos_isp.sql, plan_de_pruebas.md", "§6.4, §8, §10.3", "Rutas de la v2.0 desactualizadas", "Rama alan/u1-s5-plan-de-pruebas", "[COMPLETAR]"),
        ("CC-03", "Herramienta de pruebas: xUnit 2.5 + coverlet", "Tabla 15, §8", "El V2 dejaba «xUnit o MSTest (por confirmar)»", "proyecto/tests/SistemaGestionISP.Tests", "[COMPLETAR]"),
        ("CC-04", "Cadena de conexión por la variable ISP_DB_CONNECTION (sin appsettings.json ni contraseña en el código)", "§10.3", "Seguridad: ningún secreto en el repositorio", "Data/ConexionBD.cs", "[COMPLETAR]"),
        ("CC-05", "Raíz IspException sobre AutenticacionException y 8 excepciones de dominio adicionales", "§9.3", "Captura por niveles de todos los errores del dominio", "Excepciones/ (§15.3)", "[COMPLETAR]"),
        ("CC-06", "Hash de contraseñas PBKDF2-SHA256 con sal (100 000 iteraciones)", "RNF-03", "Concreta «algoritmo con sal»; reemplaza SHA2 sin sal", "Servicios/VerificadorClavePbkdf2.cs", "[COMPLETAR]"),
        ("CC-07", "Componente ASP.NET (30 %) de la Tabla 32 calculado por capas (4) y por RF del módulo", "§12.3", "Medir con evidencia el avance de la implementación en C#", "§15.7", "[COMPLETAR]"),
        ("CC-08", "Capa de servicios e interfaces segregadas IConsultaFacturas / IRegistroFacturas (la Tabla 19 las llamaba IConsultaFacturas / IRegistroPagos)", "§6.2, §7.2", "SRP, ISP y DIP aplicados en el código", "Servicios/, Repositories/", "[COMPLETAR]"),
        ("CC-09", "Script SQL repetible (DROP DATABASE IF EXISTS)", "§6.4, §10.3", "La segunda ejecución fallaba con el error 1062", "evidencias/compilacion/02", "[COMPLETAR]"),
        ("CC-10", "Consola de verificación con inicio de sesión, permisos y módulos M2–M4, antes de MVC", "§6.3", "Probar las capas de negocio y datos mientras se construye MVC", "Consola/MenuConsola.cs", "[COMPLETAR]"),
        ("CC-11", "Aplicación ASP.NET Core MVC aplazada a la Unidad 2", "§12.2, §12.3", "Se priorizó cerrar datos, servicios y pruebas del primer parcial", "Informe final", "[COMPLETAR]"),
        ("CC-12", "Reemplazo de los datos personales reales del prototipo y del script por datos genéricos", "§2.5", "Datos de un integrante en un repositorio público", "PR alan/ci-y-plantillas", "[COMPLETAR]"),
    ], anchos=[1.2, 4.6, 2.2, 3.4, 3.2, 1.8], tam=7.5,
        nota="Aprobación: [COMPLETAR: acta de la reunión que aprueba CC-01 a CC-12 — responsable: Requelme Quinto Jostin Jair].")
    mover_antes(list(cuerpo)[n - 1:-1], ancla)


def indice_automatico(d):
    """Sustituye el índice de contenidos escrito a mano por un campo TOC que Word recalcula."""
    pars = d.doc.paragraphs
    i = next(k for k, p in enumerate(pars) if p.text.strip() == "ÍNDICE DE CONTENIDOS")
    j = next(k for k, p in enumerate(pars) if p.text.strip() == "ÍNDICE DE TABLAS")
    for p in pars[i + 1:j]:
        p._p.getparent().remove(p._p)
    cuerpo = d.doc.element.body; n = len(cuerpo)
    from comun import _campo
    _campo(d.doc.add_paragraph(), 'TOC \\o "1-3" \\h \\z \\u')
    mover_antes(list(cuerpo)[n - 1:-1], d.doc.paragraphs[i + 1]._p)


def agregar_a_indice(d, prefijo, nuevas):
    """Agrega entradas al índice de tablas o de figuras (copiando el formato de la última entrada)."""
    ultima = [p for p in d.doc.paragraphs if p.text.startswith(prefijo)][-1]
    for texto in reversed(nuevas):
        copia = copy.deepcopy(ultima._p)
        ultima._p.addnext(copia)
        from docx.text.paragraph import Paragraph
        from docx.text.run import Run
        par = Paragraph(copia, ultima._parent)
        runs = [Run(r, par) for r in copia.xpath(".//w:r")]  # incluye los runs dentro de hipervínculos
        runs[0].text = texto
        for r in runs[1:]:
            r.text = ""


def referencias(d):
    fowler = next(p for p in d.doc.paragraphs if p.text.startswith("Fowler, M. (2018)"))
    copia = copy.deepcopy(fowler._p)
    fowler._p.addprevious(copia)
    from docx.text.paragraph import Paragraph
    par = Paragraph(copia, fowler._parent)
    for r in par.runs:
        r.text = ""
    par.runs[0].text = "Avizienis, A., Laprie, J.-C., Randell, B., & Landwehr, C. (2004). "
    if len(par.runs) > 1:
        par.runs[1].text = "Basic concepts and taxonomy of dependable and secure computing"
        par.runs[1].italic = False
    par.add_run(". ")
    r = par.add_run("IEEE Transactions on Dependable and Secure Computing, 1"); r.italic = True
    par.add_run("(1), 11–33. https://doi.org/10.1109/TDSC.2004.2")


def capitulo_15(d):
    leer = lambda ruta: (EVID / ruta).read_text(encoding="utf-8-sig")
    cobertura = leer("pruebas/04_cobertura_resumen.txt")
    lineas = re.search(r"Line coverage: ([\d.]+)%", cobertura).group(1).replace(".", ",")
    with open(EVID / "pruebas" / "05_resultados_dotnet_por_prueba.csv", encoding="utf-8") as f:
        filas = list(csv.DictReader(f))
    total = len(filas); ok = sum(r["resultado"] == "Passed" for r in filas)
    integ = [r for r in filas if r["clase"] in ("RepositoriosMySqlTests", "ModulosMySqlTests")]
    js = leer("pruebas/03_node_test_prototipo.txt")
    js_total = int(re.search(r"ℹ tests (\d+)", js).group(1)); js_ok = int(re.search(r"ℹ pass (\d+)", js).group(1))

    d.titulo("15   ACTUALIZACIÓN 3.0: IMPLEMENTACIÓN, TOLERANCIA A FALLOS Y PRUEBAS", 1)
    d.parrafo("Este capítulo documenta lo construido y verificado entre la versión 2.0 (25/11/2026) y la entrega parcial. Los capítulos 1 a 14 se conservan como especificación; donde cambió algo se indica la referencia al control de cambios (CC-NN). Todas las cifras provienen de las evidencias del repositorio (carpeta evidencias/).")

    d.titulo("15.1  Arquitectura implementada", 2)
    d.parrafo("La implementación en C# (.NET 8) sigue las capas de la sección 6.2. La capa de presentación es todavía una consola de verificación (CC-10); la aplicación ASP.NET Core MVC reutilizará sin cambios las capas de servicios, repositorios y datos (CC-11). La Figura 10 muestra las capas y sus dependencias; la Tabla 46 resume los componentes.")
    d.imagen(RAIZ / "docs" / "diseno" / "arquitectura_capas.png", 16, titulo=(10, "Arquitectura en capas implementada en SistemaGestionISP"),
             nota="Elaboración propia del Grupo D. Versión Mermaid en docs/diseno/diagramas.md.")
    d.tabla(["Capa", "Componentes (proyecto/src/SistemaGestionISP)", "Principio aplicado"], [
        ("Presentación", "Program (raíz de composición), Consola/MenuConsola, Consola/EntradaConsola", "SRP: la consola solo coordina; no tiene SQL ni reglas"),
        ("Servicios", "AuthService, ClienteService, CatalogoService, FacturaService, EquipoService, SoporteService, Permisos, ValidadorCliente, VerificadorClavePbkdf2 (IVerificadorClave)", "SRP y OCP: un servicio por módulo; reglas RN-01 a RN-09"),
        ("Repositorios", "I*Repositorio e implementaciones *RepositorioMySql; IConsultaFacturas e IRegistroFacturas segregadas", "ISP y DIP: los servicios dependen de interfaces"),
        ("Datos", "IConexionBD, ConexionBD, PoliticaReintentos, AyudanteSql, FormatoCodigo", "Tolerancia a fallos: reintentos, tiempo límite, rollback"),
        ("Transversales", "Models/ (entidades y enums), Excepciones/, Infraestructura/RegistroErroresArchivo", "Sin cadenas mágicas (V2-3); errores registrados"),
    ], anchos=[2.6, 8.6, 5.2], titulo=(46, "Componentes implementados por capa"))

    d.titulo("15.2  Modelo de datos con el cambio CC-01", 2)
    d.parrafo("El script proyecto/database/base_datos_isp.sql incorpora el cambio CC-01 en la definición de la tabla usuarios y es repetible (CC-09). Las contraseñas de demostración se guardan con PBKDF2 (CC-06). La Tabla 47 complementa el diccionario de datos del Anexo B (Tabla 35).")
    d.tabla(["Campo", "Tipo", "Restricción", "Descripción"], [
        ("intentos_fallidos", "TINYINT", "NOT NULL DEFAULT 0", "Intentos fallidos consecutivos; vuelve a 0 con un ingreso correcto"),
        ("bloqueada", "BOOLEAN", "NOT NULL DEFAULT FALSE", "Cuenta bloqueada al tercer intento; solo el Administrador la desbloquea"),
        ("clave_hash", "VARCHAR(255)", "NOT NULL", "Formato pbkdf2-sha256$iteraciones$sal$hash (antes SHA2 sin sal)"),
    ], anchos=[3.2, 2.6, 3.8, 6.8], titulo=(47, "Columnas de usuarios agregadas o modificadas en la versión 3.0"))

    d.titulo("15.3  Excepciones propias implementadas", 2)
    d.parrafo("La jerarquía del §9.3 se implementó con los mismos nombres (AutenticacionException, UsuarioNoExistenteException, ContrasenaIncorrectaException, CuentaBloqueadaException y AuthService con IUsuarioRepositorio e IVerificadorClave) y se amplió con una raíz común, IspException (CC-05). Cada excepción está en su propio archivo, con constructores estándar y datos de contexto (Figura 11).")
    d.imagen(RAIZ / "docs" / "diseno" / "jerarquia_excepciones.png", 16, titulo=(11, "Jerarquía de excepciones propias"), nota="Elaboración propia del Grupo D.")
    d.parrafo("La decisión de seguridad del §9.3 se mantiene: el usuario inexistente y la contraseña incorrecta muestran el mismo mensaje («Usuario o contraseña incorrectos») y la excepción concreta queda en el log; la cuenta bloqueada se informa. El prototipo web replica la misma lógica en auth.js con UsuarioNoExistenteError, ContrasenaIncorrectaError y CuentaBloqueadaError.")

    d.titulo("15.4  Tolerancia a fallos implementada", 2)
    d.parrafo("Siguiendo la clasificación de Sommerville (2011) y de Avizienis et al. (2004) —prevención, detección, tolerancia y recuperación—, la Tabla 48 resume las técnicas y su verificación. El detalle (falla que controla, clase y método, activación y prueba) está en unidad-1/semana-06_T1_entrega-parcial/Tolerancia_a_Fallos.md.")
    d.tabla(["Técnica", "Componente", "Verificación"], [
        ("Excepciones propias (detección)", "Excepciones/, AuthService, repositorios (1062/1452 → dominio)", "AuthServiceTests, ReglasYPermisosTests; consola"),
        ("Validación defensiva (prevención)", "ValidadorCliente, servicios", "ValidadorClienteTests, ClienteServiceTests"),
        ("Reintentos con espera exponencial y tiempo límite", "PoliticaReintentos, ConexionBD.AbrirConexion", "PoliticaReintentosTests, ConexionBDTests; MySQL detenido"),
        ("Transacciones con rollback (recuperación hacia atrás)", "Repositorios (cliente+contrato+servicio; pago+factura)", "Pruebas de integración; evidencia 03"),
        ("Captura por niveles y degradación aceptable", "MenuConsola, Program", "Evidencias de consola 01 y 04"),
        ("Registro de errores", "RegistroErroresArchivo (logs/)", "RegistroErroresArchivoTests"),
        ("Bloqueo tras tres intentos", "AuthService, usuarios (CC-01); auth.js", "Pruebas unitarias, de integración y del prototipo"),
        ("Recuperación del almacenamiento y escape de HTML (prototipo)", "app.js (loadState, saveState, registrarFallo, escaparHtml)", "node --test: pruebas «tolerancia» y «seguridad»"),
    ], anchos=[5.2, 6, 5.2], titulo=(48, "Técnicas de tolerancia a fallos implementadas"))

    d.titulo("15.5  Estrategia de pruebas y resultados", 2)
    d.parrafo(f"La estrategia del capítulo 8 se ejecutó en sus niveles unitario, de integración y funcional. Las pruebas de C# usan dobles en memoria de las interfaces de repositorio (principio de sustitución de Liskov, §7.2) y las de integración crean una base aparte (isp_gestion_test) con el script oficial. El plan completo está en Plan_de_Pruebas_GrupoD_Final (.docx y .pdf).")
    d.tabla(["Batería", "Ejecutadas", "Aprobadas", "Evidencia"], [
        ("Funcionales del prototipo (Chrome, 25/11/2026)", "27", "27", "proyecto/tests/plan_de_pruebas.md"),
        ("Unitarias del prototipo (node:test)", str(js_total), str(js_ok), "evidencias/pruebas/03"),
        ("Unitarias C# (xUnit)", str(total - len(integ)), str(ok - sum(r['resultado'] == 'Passed' for r in integ)), "evidencias/pruebas/01, 02 y 05"),
        ("Integración C# contra MySQL 8.0.44", str(len(integ)), str(sum(r['resultado'] == 'Passed' for r in integ)), "evidencias/pruebas/01 y 05"),
        ("Tolerancia a fallos en ejecución (consola)", "3", "3", "evidencias/tolerancia-fallos/"),
    ], anchos=[7, 2.2, 2.2, 5], titulo=(49, "Resultados de la ejecución de pruebas al 03/12/2026"),
        nota=f"Cobertura de líneas de C#: {lineas} % (coverlet). Los servicios y repositorios superan el 90 %; la consola interactiva se verifica con evidencias de ejecución.")

    d.titulo("15.6  Cómo abrir y ejecutar (versión 3.0)", 2)
    d.lista(["Requisitos: .NET 8 SDK, Node.js 22 o posterior, MySQL 8.0, Git y Visual Studio Code con C# Dev Kit (o Visual Studio 2022).",
             "Base de datos: ejecutar proyecto/database/base_datos_isp.sql (es repetible: borra y recrea isp_gestion_db).",
             "Conexión: definir ISP_DB_CONNECTION, por ejemplo en PowerShell: $env:ISP_DB_CONNECTION = \"Server=localhost;Database=isp_gestion_db;Uid=USUARIO;Pwd=CLAVE;\".",
             "Compilar y ejecutar: dotnet build proyecto/SistemaGestionISP.sln y dotnet run --project proyecto/src/SistemaGestionISP; iniciar sesión con la opción 6 (perfiles de la Tabla 27).",
             "Pruebas: node --test proyecto/tests/prototipo.test.cjs y dotnet test proyecto/SistemaGestionISP.sln (las de integración necesitan ISP_DB_CONNECTION_PRUEBAS)."], numerada=True)

    d.titulo("15.7  Estado de avance recalculado", 2)
    d.parrafo("Se conserva el criterio de la Tabla 32 (diseño 20 %, prototipo 30 %, pruebas 20 % e implementación 30 %). Para medir con evidencia la implementación (CC-07), el componente de 30 % se reparte entre las cuatro capas del §6.2 (vista, controlador, servicios y datos): las capas de servicios y datos están implementadas y probadas para los RF que se indican; la vista y el controlador (ASP.NET Core MVC) siguen por iniciar. Por eso: componente ASP.NET = 30 % × 2/4 capas × (RF implementados / RF del módulo).")
    d.tabla(["Módulo", "RF implementados en C# (servicios + datos)", "Cálculo del componente", "Avance"], [
        ("M1", "RF-04, RF-05 (2 de 5; faltan RF-06, RF-07, RF-08)", "20 + 30 + 20 + 30 × ½ × 2/5 = 70 + 6", "76 %"),
        ("M2", "RF-11, RF-12 (2 de 4; faltan RF-09 y RF-10 en C#)", "70 + 30 × ½ × 2/4 = 70 + 7,5", "77,5 %"),
        ("M3", "RF-13 a RF-17 (5 de 6; falta RF-18 exportar PDF)", "70 + 30 × ½ × 5/6 = 70 + 12,5", "82,5 %"),
        ("M4", "RF-19 a RF-22 (4 de 5; falta RF-23 canal QR)", "70 + 30 × ½ × 4/5 = 70 + 12", "82 %"),
        ("Acceso y roles", "RF-01, RF-02, RF-03 (3 de 3); CC-01 completa el diseño", "70 + 30 × ½ × 3/3 = 70 + 15", "85 %"),
        ("Promedio del proyecto", "—", "(76 + 77,5 + 82,5 + 82 + 85) / 5", "80,6 %"),
    ], anchos=[2.4, 6.4, 5.4, 2], titulo=(50, "Cálculo del avance por módulo al 03/12/2026"),
        nota="Avance de la versión 2.0: 70 % en M1–M4 y ≈ 65 % en Acceso. El refinamiento del criterio debe aprobarse en reunión (CC-07) y copiarse en la bitácora BIT_05.")

    d.titulo("15.8  Pendientes para la Unidad 2", 2)
    d.lista(["Aplicación ASP.NET Core MVC: controladores, vistas Razor, autenticación por cookies con [Authorize(Roles = …)] reutilizando AuthService y Permisos (CC-11).",
             "RF-06, RF-07, RF-08, RF-09, RF-10, RF-18 y RF-23 en C#; medición de RNF-12 (tiempo de respuesta).",
             "Reingeniería del prototipo: olores V2-1, V2-2 y V2-4 (Code_Smells_y_Refactorizacion.md).",
             "Decisión sobre la columna redundante pagos.id_cliente (V2-8) mediante un nuevo cambio CC-NN."])


def generar():
    d = Documento.abrir(V2, "Diseño Detallado v3.0")
    faltantes = []
    for viejo, nuevo in REEMPLAZOS:
        if sum(reemplazar_en_parrafo(p, viejo, nuevo) for p in todos_los_parrafos(d.doc)) == 0:
            faltantes.append(viejo)
    actualizar_tablas(d.doc)
    # Control de cambios: justo después de la tabla del historial de versiones.
    historial = tabla_con(d.doc, "27/10/2026", "Descripción del cambio")
    siguiente = historial._tbl.getnext()
    control_de_cambios(d, siguiente)
    indice_automatico(d)
    agregar_a_indice(d, "Tabla 45.", ["Tabla 46.  Componentes implementados por capa\t15.1",
                                      "Tabla 47.  Columnas de usuarios agregadas o modificadas en la versión 3.0\t15.2",
                                      "Tabla 48.  Técnicas de tolerancia a fallos implementadas\t15.4",
                                      "Tabla 49.  Resultados de la ejecución de pruebas al 03/12/2026\t15.5",
                                      "Tabla 50.  Cálculo del avance por módulo al 03/12/2026\t15.7"])
    agregar_a_indice(d, "Figura 9.", ["Figura 10.  Arquitectura en capas implementada en SistemaGestionISP\t15.1",
                                      "Figura 11.  Jerarquía de excepciones propias\t15.3"])
    referencias(d)
    # Capítulo 15 antes de REFERENCIAS
    cuerpo = d.doc.element.body; n = len(cuerpo)
    capitulo_15(d)
    ref = next(p for p in d.doc.paragraphs if p.text.strip() == "REFERENCIAS")
    mover_antes(list(cuerpo)[n - 1:-1], ref._p)
    d.doc.core_properties.title = "Documento maestro v3.0 — ISP Manager (Grupo D)"
    d.doc.save(str(DESTINO))
    print("Generado:", DESTINO.relative_to(RAIZ))
    if faltantes:
        print("AVISO: reemplazos sin coincidencia:", faltantes)


if __name__ == "__main__":
    generar()
