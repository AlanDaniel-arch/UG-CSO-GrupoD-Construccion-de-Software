"""
generar_diseno_actualizado.py — Diseño Detallado ACTUALIZADO (versión 3.1) a partir del documento maestro V2.

Propósito: entregable de la U1·S6 («adjuntar el documento de diseño detallado ACTUALIZADO»). No se
reescribe el V2: se toma su .docx tal cual (carátula, autores, capítulos y anexos) y se le aplican
cambios trazables:
  1. reemplazos exactos de texto (versión, rutas, xUnit, ISP_DB_CONNECTION, estados);
  2. estados actualizados en las Tablas 20, 21, 25 y 32;
  3. tabla «Control de cambios» (CC-01 a CC-17) después del historial de versiones;
  4. índice de contenidos automático (campo TOC) en lugar del índice escrito a mano;
  5. capítulo 15 nuevo con la arquitectura real (consola y aplicación web ASP.NET Core MVC), CC-01,
     excepciones, rutas y roles de la web, tolerancia a fallos, pruebas y avance recalculado.
Versiones: 3.0 (03/12/2026, entrega parcial) y 3.1 (05/12/2026, aplicación web y RF pendientes).
Cada reemplazo que no encuentra su texto se informa: así el documento no cambia en silencio.

Uso: python docs/herramientas/generar_diseno_actualizado.py
Proyecto: ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
"""
import copy
import csv
import re

from docx.shared import RGBColor

from comun import RAIZ, Documento, REFERENCIAS, resultados_web

V2 = RAIZ / "unidad-1" / "semana-04_T1_avance-2" / "Diseno_Detallado_GrupoD_v2.docx"
DESTINO = RAIZ / "unidad-1" / "semana-06_T1_entrega-parcial" / "Diseno_Detallado_GrupoD_Actualizado.docx"
EVID = RAIZ / "evidencias"

REEMPLAZOS = [
    ("GD-CSO-ISP-DM-002", "GD-CSO-ISP-DM-003"),
    ("2.0 · Vigente para el primer parcial (Unidad 1)", "3.1 · Vigente para la entrega parcial (Unidad 1); actualiza las versiones 2.0 y 3.0"),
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
    ("Estado de avance al 25 de noviembre de 2026", "Estado de avance al 05 de diciembre de 2026 (recalculado, §15.8)"),
    ("Cambio propuesto para la entrega parcial", "Cambio CC-01 (aplicado en la versión 3.0)"),
    ("Prueba unitaria por crear", "AuthServiceTests (xUnit)"),
    ("El diseño de «Acceso y roles» es parcial porque falta aplicar el cambio CC-01 (bloqueo de cuentas).",
     "Versión 3.0: CC-01 aplicado, por eso el diseño de «Acceso y roles» pasa a completo. Versión 3.1: la aplicación ASP.NET Core MVC implementa las cuatro capas y los 24 RF; el cálculo está en §15.8."),
]

# Tabla 32 recalculada (ver §15.8): (módulo, diseño, prototipo, pruebas, asp.net, avance)
AVANCE = [
    ("M1 · Clientes y Contratos", "Completo", "Completo", "Completo", "Completo: 5 de 5 RF en las 4 capas", "100 %"),
    ("M2 · Planes y Equipos", "Completo", "Completo", "Completo", "Completo: 4 de 4 RF", "100 %"),
    ("M3 · Facturación y Pagos", "Completo", "Completo", "Completo", "Completo: 6 de 6 RF", "100 %"),
    ("M4 · Servicio y Soporte", "Completo", "Completo", "Completo", "Completo: 5 de 5 RF", "100 %"),
    ("Acceso y roles", "Completo", "Completo", "Completo", "Completo: 3 de 3 RF", "100 %"),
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
        color = parrafos[0].runs[0].font.color
        if color is not None and color.type is not None and str(color.rgb) == "B42318":
            color.rgb = RGBColor(0x0F, 0x7A, 0x4D)  # el estado pasa a completo: verde de «completo» del V2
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
    poner_celda(fila.cells[-1], "Aprobado (v3.1: 26/26, incluye la web)")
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
    for version in [["3.0", "03/12/2026",
                     "Actualización para la entrega parcial: control de cambios CC-01 a CC-12, rutas corregidas, arquitectura real implementada, "
                     "excepciones propias y tolerancia a fallos, estrategia de pruebas con resultados y avance recalculado (capítulo 15).",
                     "Grupo D"],
                    ["3.1", "05/12/2026",
                     "Aplicación ASP.NET Core MVC (CC-11, CC-13) con inicio de sesión, roles y los módulos M1–M4; RF-06 a RF-10, RF-18, "
                     "RF-23 y RF-24 implementados; tolerancia a fallos en la web; pruebas web y medición de RNF-12; cambios CC-13 a CC-17.",
                     "Grupo D"]]:
        t2._tbl.append(copy.deepcopy(t2.rows[-1]._tr))
        for celda, texto in zip(t2.rows[-1].cells, version):
            poner_celda(celda, texto)


def control_de_cambios(d, ancla):
    """Inserta la tabla de control de cambios (versiones 3.0 y 3.1) después del historial de versiones."""
    cuerpo = d.doc.element.body
    n = len(cuerpo)
    d.titulo("CONTROL DE CAMBIOS DE LAS VERSIONES 3.0 Y 3.1", 2)
    d.parrafo("Cambios aplicados según el procedimiento de la Tabla 28. Cada cambio tiene su issue en GitHub (paso 1: CC-01 a CC-12 en los issues #23 a #34) y su evidencia en el repositorio. La columna «Aprobación» registra la fecha del acta de la reunión que lo aprueba (paso 3).")
    d.tabla(["ID", "Cambio", "Sección", "Motivo", "Evidencia", "Aprobación"], [
        ("CC-01", "Columnas intentos_fallidos y bloqueada en usuarios", "§6.4, §9.3, Anexo B", "RNF-05 y foro S6", "base_datos_isp.sql; cambios/CC-01 marcado como aplicado", ""),
        ("CC-02", "Rutas corregidas: prototipo-web/index.html, database/base_datos_isp.sql, plan_de_pruebas.md", "§6.4, §8, §10.3", "Rutas de la v2.0 desactualizadas", "Rama alan/u1-s5-plan-de-pruebas", ""),
        ("CC-03", "Herramienta de pruebas: xUnit 2.5 + coverlet", "Tabla 15, §8", "El V2 dejaba «xUnit o MSTest (por confirmar)»", "proyecto/tests/SistemaGestionISP.Tests", ""),
        ("CC-04", "Cadena de conexión por la variable ISP_DB_CONNECTION (sin appsettings.json ni contraseña en el código)", "§10.3", "Seguridad: ningún secreto en el repositorio", "Data/ConexionBD.cs", ""),
        ("CC-05", "Raíz IspException sobre AutenticacionException y 8 excepciones de dominio adicionales", "§9.3", "Captura por niveles de todos los errores del dominio", "Excepciones/ (§15.3)", ""),
        ("CC-06", "Hash de contraseñas PBKDF2-SHA256 con sal (100 000 iteraciones)", "RNF-03", "Concreta «algoritmo con sal»; reemplaza SHA2 sin sal", "Servicios/VerificadorClavePbkdf2.cs", ""),
        ("CC-07", "Componente ASP.NET (30 %) de la Tabla 32 calculado por capas (4) y por RF del módulo", "§12.3", "Medir con evidencia el avance de la implementación en C#", "§15.7", ""),
        ("CC-08", "Capa de servicios e interfaces segregadas IConsultaFacturas / IRegistroFacturas (la Tabla 19 las llamaba IConsultaFacturas / IRegistroPagos)", "§6.2, §7.2", "SRP, ISP y DIP aplicados en el código", "Servicios/, Repositories/", ""),
        ("CC-09", "Script SQL repetible (DROP DATABASE IF EXISTS)", "§6.4, §10.3", "La segunda ejecución fallaba con el error 1062", "evidencias/compilacion/02", ""),
        ("CC-10", "Consola de verificación con inicio de sesión, permisos y módulos M2–M4, antes de MVC", "§6.3", "Probar las capas de negocio y datos mientras se construye MVC", "Consola/MenuConsola.cs", ""),
        ("CC-11", "Aplicación ASP.NET Core MVC: aplazada en la v3.0 e implementada en la v3.1 (05/12/2026)", "§12.2, §12.3", "Completar el componente ASP.NET de la Tabla 32", "PR #36, #37 y #38", ""),
        ("CC-12", "Reemplazo de los datos personales reales del prototipo y del script por datos genéricos", "§2.5", "Datos de un integrante en un repositorio público", "PR #11", ""),
        ("CC-13", "La web es un proyecto aparte (SistemaGestionISP.Web) que reutiliza por inyección de dependencias los servicios y repositorios de SistemaGestionISP; la autorización usa la matriz Permisos (PermisoAttribute) además de [Authorize(Roles)]", "§6.2, §6.3, Tabla 21", "Una sola fuente de reglas y permisos para la consola y la web", "§15.1, §15.5", ""),
        ("CC-14", "RF-18 (PDF) con QuestPDF y RF-23 (QR) con QRCoder, generados en el servidor (el prototipo usaba jsPDF y qrcode.js desde un CDN)", "§6.1, Tabla 21", "Funcionan sin Internet y se pueden probar", "Reportes/, Infraestructura/CodigoQr.cs", ""),
        ("CC-15", "Pruebas web con WebApplicationFactory (Microsoft.AspNetCore.Mvc.Testing) y recorrido automatizado con Playwright", "§8, Tabla 15", "Probar rutas, filtros, roles y vistas reales", "proyecto/tests/…/Web, evidencias/web/", ""),
        ("CC-16", "Al editar el contrato (RF-07), el servicio se sincroniza: contrato Activo → servicio Activo; Suspendido o Cancelado → servicio Suspendido", "§5 (RN-07)", "Mismo comportamiento del prototipo; evita estados incoherentes", "EstadoContrato.AEstadoServicio", ""),
        ("CC-17", "Cultura fija es-EC con punto decimal en la web", "§6.1, RNF-01", "Los montos en USD se leen igual en cualquier servidor", "Program.cs, Opciones.Cultura", ""),
    ], anchos=[1.2, 4.6, 2.2, 3.4, 3.2, 1.8], tam=7.5,
        )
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
    r = resultados_web()

    d.titulo("15   ACTUALIZACIÓN 3.0–3.1: IMPLEMENTACIÓN, APLICACIÓN WEB, TOLERANCIA A FALLOS Y PRUEBAS", 1)
    d.parrafo("Este capítulo documenta lo construido y verificado después de la versión 2.0 (25/11/2026): la versión 3.0 (03/12/2026) cerró datos, servicios, excepciones y pruebas en C#, y la versión 3.1 (05/12/2026) agregó la aplicación ASP.NET Core MVC y los requerimientos que faltaban. Los capítulos 1 a 14 se conservan como especificación; donde cambió algo se indica el cambio (CC-NN). Todas las cifras provienen de las evidencias del repositorio (carpeta evidencias/).")

    d.titulo("15.1  Arquitectura implementada", 2)
    d.parrafo("La implementación en C# (.NET 8) sigue las capas de la sección 6.2. Hay dos presentaciones sobre las mismas capas de negocio y datos: la aplicación web SistemaGestionISP.Web (ASP.NET Core MVC, la presentación principal) y la consola de verificación (CC-10). La web no duplica lógica: su contenedor de inyección de dependencias entrega a los controladores los mismos servicios y repositorios que arma la consola (CC-13). La Figura 10 muestra las capas y la Tabla 46 resume los componentes.")
    d.imagen(RAIZ / "docs" / "diseno" / "arquitectura_capas.png", 16, titulo=(10, "Arquitectura en capas implementada: aplicación web y consola"),
             nota="Elaboración propia del Grupo D. Versión Mermaid en docs/diseno/diagramas.md.")
    d.tabla(["Capa", "Componentes", "Principio aplicado"], [
        ("Presentación web (SistemaGestionISP.Web)", "Controladores Cuenta, Inicio, Clientes, Planes, Equipos, Facturas, Servicios, Soporte, Contacto y Error; vistas Razor con Bootstrap; Infraestructura/ (ComposicionServicios, PermisoAttribute, SesionUsuario, FiltroExcepciones, ControladorBase, Navegacion); Reportes/ReporteFacturacionPdf", "SRP: un controlador por módulo, sin SQL ni reglas; DIP: todo llega por el contenedor"),
        ("Presentación de consola", "Program (raíz de composición), Consola/MenuConsola, Consola/EntradaConsola", "SRP: la consola solo coordina"),
        ("Servicios", "AuthService, ClienteService, CatalogoService, FacturaService, EquipoService, SoporteService, ContactoService, PanelService, Permisos, ValidadorCliente, VerificadorClavePbkdf2 (IVerificadorClave)", "SRP y OCP: un servicio por módulo; reglas RN-01 a RN-09"),
        ("Repositorios", "I*Repositorio e implementaciones *RepositorioMySql (incluye IContactoRepositorio e IPanelRepositorio); IConsultaFacturas e IRegistroFacturas segregadas", "ISP y DIP: los servicios dependen de interfaces"),
        ("Datos", "IConexionBD, ConexionBD, PoliticaReintentos, AyudanteSql, FormatoCodigo", "Tolerancia a fallos: reintentos, tiempo límite, rollback"),
        ("Transversales", "Models/ (entidades y enums), Excepciones/, Infraestructura/RegistroErroresArchivo", "Sin cadenas mágicas (V2-3); errores registrados"),
    ], anchos=[3.2, 8.4, 4.8], titulo=(46, "Componentes implementados por capa"))

    d.titulo("15.2  Modelo de datos con el cambio CC-01", 2)
    d.parrafo("El script proyecto/database/base_datos_isp.sql incorpora el cambio CC-01 en la definición de la tabla usuarios y es repetible (CC-09). Las contraseñas de demostración se guardan con PBKDF2 (CC-06). La Tabla 47 complementa el diccionario de datos del Anexo B (Tabla 35). La versión 3.1 no cambia el esquema: RF-23 lee la tabla configuracion_contacto que ya existía.")
    d.tabla(["Campo", "Tipo", "Restricción", "Descripción"], [
        ("intentos_fallidos", "TINYINT", "NOT NULL DEFAULT 0", "Intentos fallidos consecutivos; vuelve a 0 con un ingreso correcto"),
        ("bloqueada", "BOOLEAN", "NOT NULL DEFAULT FALSE", "Cuenta bloqueada al tercer intento; solo el Administrador la desbloquea"),
        ("clave_hash", "VARCHAR(255)", "NOT NULL", "Formato pbkdf2-sha256$iteraciones$sal$hash (antes SHA2 sin sal)"),
    ], anchos=[3.2, 2.6, 3.8, 6.8], titulo=(47, "Columnas de usuarios agregadas o modificadas en la versión 3.0"))

    d.titulo("15.3  Excepciones propias implementadas", 2)
    d.parrafo("La jerarquía del §9.3 se implementó con los mismos nombres (AutenticacionException, UsuarioNoExistenteException, ContrasenaIncorrectaException, CuentaBloqueadaException y AuthService con IUsuarioRepositorio e IVerificadorClave) y se amplió con una raíz común, IspException (CC-05). Cada excepción está en su propio archivo, con constructores estándar y datos de contexto (Figura 11).")
    d.imagen(RAIZ / "docs" / "diseno" / "jerarquia_excepciones.png", 16, titulo=(11, "Jerarquía de excepciones propias"), nota="Elaboración propia del Grupo D.")
    d.parrafo("La decisión de seguridad del §9.3 se mantiene en la consola y en la web: el usuario inexistente y la contraseña incorrecta muestran el mismo mensaje («Usuario o contraseña incorrectos.») y la excepción concreta queda en el log; la cuenta bloqueada se informa y el Administrador la desbloquea desde /Cuenta/Desbloquear. El prototipo web replica la misma lógica en auth.js.")

    d.titulo("15.4  Tolerancia a fallos implementada", 2)
    d.parrafo("Siguiendo la clasificación de Sommerville (2011) y de Avizienis et al. (2004) —prevención, detección, tolerancia y recuperación—, la Tabla 48 resume las técnicas y su verificación. El detalle está en unidad-1/semana-06_T1_entrega-parcial/Tolerancia_a_Fallos.md.")
    d.tabla(["Técnica", "Componente", "Verificación"], [
        ("Excepciones propias (detección)", "Excepciones/, AuthService, repositorios (1062/1452 → dominio)", "AuthServiceTests, CuentaWebTests; consola y web"),
        ("Validación defensiva (prevención)", "DataAnnotations en los modelos de vista + validación en el servidor (ModelState) + ValidadorCliente y servicios", "ValidadorClienteTests; pruebas web de formularios"),
        ("Reintentos con espera exponencial y tiempo límite", "PoliticaReintentos, ConexionBD.AbrirConexion", "PoliticaReintentosTests; MySQL detenido en consola y en la web (3 intentos registrados)"),
        ("Transacciones con rollback (recuperación hacia atrás)", "Repositorios (cliente+contrato+servicio; pago+factura; contrato+servicio)", "Pruebas de integración"),
        ("Captura por niveles y degradación aceptable", "Consola: MenuConsola y Program. Web: ControladorBase (errores corregibles al formulario) → FiltroExcepciones (403/404/400/503/500) → UseExceptionHandler", "Pruebas web; página 503 con MySQL detenido (evidencias/web/06)"),
        ("Mensajes sin detalles internos", "FiltroExcepciones y ErrorController: mensaje para el usuario y código de referencia; la traza solo en el log", "CuentaWebTests (503 sin traza); evidencias/web/07_log_web.txt"),
        ("Registro de errores", "RegistroErroresArchivo (logs/), con usuario, ruta y referencia en la web", "RegistroErroresArchivoTests; log del recorrido"),
        ("Bloqueo tras tres intentos", "AuthService, usuarios (CC-01); auth.js", "Pruebas unitarias, web e integración; recorrido de Playwright"),
        ("Protección de la sesión y de los formularios", "Cookie HttpOnly y SameSite=Strict, token anti-CSRF en todo POST, returnUrl solo local, cabeceras de seguridad", "CuentaWebTests (sin token → 400; redirección externa ignorada)"),
        ("Recuperación del almacenamiento y escape de HTML (prototipo)", "app.js (loadState, saveState, registrarFallo, escaparHtml)", "node --test: pruebas «tolerancia» y «seguridad»"),
    ], anchos=[4.6, 6.8, 5], titulo=(48, "Técnicas de tolerancia a fallos implementadas"))

    d.titulo("15.5  Aplicación web: rutas, controladores y roles", 2)
    d.parrafo("Cada módulo tiene su controlador (V2 Tabla 21). La autorización se aplica en el servidor (RNF-04) con una política global que exige sesión, [Authorize(Roles = \"Administrador\")] para el desbloqueo y PermisoAttribute, que consulta la misma matriz Permisos de la Tabla 10 para consultar o editar (CC-13). Un rol sin permiso recibe 403 aunque escriba la dirección a mano. La Tabla 49 resume las rutas y la Figura 12 muestra el panel general.")
    d.tabla(["Controlador", "Rutas principales", "RF / RN", "Consultan", "Editan"], [
        ("CuentaController", "/Cuenta/Login, /Cuenta/Logout, /Cuenta/Desbloquear, /Cuenta/AccesoDenegado", "RF-01, RF-03, RNF-05", "Todos", "Desbloqueo: Administrador"),
        ("InicioController", "/ (panel general)", "RF-02, RF-24", "Todos", "—"),
        ("ClientesController", "/Clientes?q=, /Clientes/Crear, /Clientes/Editar/{id}, /Clientes/Contratos/{id}, /Clientes/EditarContrato/{id}", "RF-04 a RF-08, RN-01, RN-02", "Administrador, Gerente, Secretario", "Administrador, Secretario"),
        ("PlanesController", "/Planes, /Planes/Crear, /Planes/Editar/{id}, /Planes/AlternarEstado/{id}", "RF-09, RF-10", "Administrador, Gerente, Técnico", "Administrador, Técnico"),
        ("EquiposController", "/Equipos, /Equipos/Crear, /Equipos/CambiarEstado/{id}", "RF-11, RF-12, RN-03", "Administrador, Gerente, Técnico", "Administrador, Técnico"),
        ("FacturasController", "/Facturas?estado=&idCliente=, /Facturas/Emitir, /Facturas/Pagar/{id}, /Facturas/Pagos, /Facturas/ExportarPdf", "RF-13 a RF-18, RN-04, RN-05", "Administrador, Gerente, Cajero", "Administrador, Cajero"),
        ("ServiciosController", "/Servicios, /Servicios/CambiarEstado/{id}", "RF-19, RF-20, RN-07", "Administrador, Gerente, Secretario, Técnico", "Administrador, Secretario, Técnico"),
        ("SoporteController", "/Soporte, /Soporte/Crear, /Soporte/Avanzar/{id}", "RF-21, RF-22, RN-06", "Administrador, Gerente, Secretario, Técnico", "Administrador, Secretario, Técnico"),
        ("ContactoController", "/Contacto (QR hacia WhatsApp)", "RF-23", "Todos", "—"),
    ], anchos=[3.2, 5.8, 2.6, 2.6, 2.4], tam=7.5, titulo=(49, "Rutas, controladores y permisos de la aplicación web"))
    d.imagen(RAIZ / "evidencias" / "web" / "capturas" / "04_admin_panel.png", 15, titulo=(12, "Panel general de la aplicación web (rol Administrador)"),
             nota="Captura del recorrido automatizado del 05/12/2026 (evidencias/web/capturas/).")

    d.titulo("15.6  Estrategia de pruebas y resultados", 2)
    d.parrafo(f"La estrategia del capítulo 8 se ejecutó en los niveles unitario, de integración, web y funcional. Las pruebas de C# usan dobles en memoria de las interfaces de repositorio (principio de sustitución de Liskov, §7.2); las pruebas web arrancan la aplicación real en memoria con WebApplicationFactory (CC-15); las de integración crean una base aparte (isp_gestion_test) con el script oficial e incluyen {r['integracion_web']} flujos web de punta a punta. El plan completo está en Plan_de_Pruebas_GrupoD_Final (.docx y .pdf).")
    d.tabla(["Batería", "Ejecutadas", "Aprobadas", "Evidencia"], [
        ("Funcionales del prototipo (Chrome, 25/11/2026)", "27", "27", "proyecto/tests/plan_de_pruebas.md"),
        ("Unitarias del prototipo (node:test)", str(r["prototipo"]), str(r["prototipo"]), "evidencias/pruebas/03"),
        ("Unitarias C# (xUnit)", str(r["unitarias"]), str(r["unitarias"]), "evidencias/web/08"),
        ("Web C# (WebApplicationFactory, repositorios en memoria)", str(r["web"]), str(r["web"]), "evidencias/web/08"),
        ("Integración C# contra MySQL 8.0.44 (incluye flujos web)", str(r["integracion"]), str(r["integracion"]), "evidencias/web/08"),
        ("Recorrido web automatizado con cada rol (Playwright)", str(r["verificaciones_playwright"]), str(r["verificaciones_playwright"]), "evidencias/web/05 y capturas/"),
        ("Tolerancia a fallos en ejecución (consola y web con MySQL detenido)", "4", "4", "evidencias/tolerancia-fallos/, evidencias/web/06"),
    ], anchos=[7, 2.2, 2.2, 5], titulo=(50, "Resultados de la ejecución de pruebas al 05/12/2026"),
        nota=f"Cobertura de líneas de C#: {r['cobertura_total']} % en total, {r['cobertura_servicios']} % en servicios y {r['cobertura_controladores']} % en controladores (coverlet). RNF-12: el listado más lento respondió en {r['rnf12_max_ms']} ms con los datos de prueba (criterio: menos de 2 s; evidencias/web/10).")

    d.titulo("15.7  Cómo abrir y ejecutar (versión 3.1)", 2)
    d.lista(["Requisitos: .NET 8 SDK, Node.js 22 o posterior, MySQL 8.0, Git y Visual Studio Code con C# Dev Kit (o Visual Studio 2022).",
             "Base de datos: ejecutar proyecto/database/base_datos_isp.sql (es repetible: borra y recrea isp_gestion_db).",
             "Conexión: definir ISP_DB_CONNECTION, por ejemplo en PowerShell: $env:ISP_DB_CONNECTION = \"Server=localhost;Database=isp_gestion_db;Uid=USUARIO;Pwd=CLAVE;\". El archivo appsettings.json no lleva contraseñas.",
             "Aplicación web: dotnet run --project proyecto/src/SistemaGestionISP.Web --launch-profile http y abrir http://localhost:5213 (perfiles de la Tabla 27).",
             "Consola de verificación: dotnet run --project proyecto/src/SistemaGestionISP.",
             "Pruebas: node --test proyecto/tests/prototipo.test.cjs y dotnet test proyecto/SistemaGestionISP.sln (las de integración necesitan ISP_DB_CONNECTION_PRUEBAS)."], numerada=True)

    d.titulo("15.8  Estado de avance recalculado", 2)
    d.parrafo("Se conserva el criterio de la Tabla 32 (diseño 20 %, prototipo 30 %, pruebas 20 % e implementación ASP.NET 30 %) con el refinamiento CC-07: el componente de 30 % se reparte entre las cuatro capas del §6.2 (vista, controlador, servicios y datos) y entre los RF del módulo. En la versión 3.0 solo estaban las capas de servicios y datos (2/4) y parte de los RF; en la versión 3.1 las cuatro capas existen y los RF de cada módulo están implementados y probados. Componente ASP.NET = 30 % × capas implementadas/4 × RF implementados/RF del módulo.")
    d.tabla(["Módulo", "RF implementados en las cuatro capas", "Cálculo", "Avance"], [
        ("M1", "RF-04 a RF-08 (5 de 5)", "20 + 30 + 20 + 30 × 4/4 × 5/5", "100 %"),
        ("M2", "RF-09 a RF-12 (4 de 4)", "70 + 30 × 4/4 × 4/4", "100 %"),
        ("M3", "RF-13 a RF-18 (6 de 6)", "70 + 30 × 4/4 × 6/6", "100 %"),
        ("M4", "RF-19 a RF-23 (5 de 5)", "70 + 30 × 4/4 × 5/5", "100 %"),
        ("Acceso y roles", "RF-01 a RF-03 (3 de 3)", "70 + 30 × 4/4 × 3/3", "100 %"),
        ("Promedio del proyecto", "RF-24 (panel) también implementado", "(100 × 5) / 5", "100 %"),
    ], anchos=[2.4, 6.4, 5.4, 2], titulo=(51, "Cálculo del avance por módulo al 05/12/2026"),
        nota="Avance anterior: 70 % (v2.0, 25/11) y 80,6 % (v3.0, 03/12). El 100 % mide el criterio de la Tabla 32; no incluye lo que solo pueden hacer las personas (firmas de las bitácoras, plantilla oficial del plan de pruebas, ejecución manual en Edge, foros) ni la aprobación de CC-07, que se registra en BIT_07.")

    d.titulo("15.9  Pendientes", 2)
    d.lista(["Grupo: aprobación de CC-01 a CC-17 en reunión; registro de fechas y firmas de las bitácoras; plantilla oficial del plan de pruebas; ejecución manual en Microsoft Edge (RNF-11); revisión del artículo preliminar.",
             "Unidad 2 (mantenimiento): olores W7 y W8 (Code_Smells_y_Refactorizacion.md); decisión sobre la columna redundante pagos.id_cliente (V2-8); retiro o conservación del prototipo; asignación de técnico al registrar una solicitud desde la web."])


def generar():
    d = Documento.abrir(V2, "Diseño Detallado v3.1")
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
                                      "Tabla 49.  Rutas, controladores y permisos de la aplicación web\t15.5",
                                      "Tabla 50.  Resultados de la ejecución de pruebas al 05/12/2026\t15.6",
                                      "Tabla 51.  Cálculo del avance por módulo al 05/12/2026\t15.8"])
    agregar_a_indice(d, "Figura 9.", ["Figura 10.  Arquitectura en capas implementada: aplicación web y consola\t15.1",
                                      "Figura 11.  Jerarquía de excepciones propias\t15.3",
                                      "Figura 12.  Panel general de la aplicación web (rol Administrador)\t15.5"])
    referencias(d)
    # Capítulo 15 antes de REFERENCIAS
    cuerpo = d.doc.element.body; n = len(cuerpo)
    capitulo_15(d)
    ref = next(p for p in d.doc.paragraphs if p.text.strip() == "REFERENCIAS")
    mover_antes(list(cuerpo)[n - 1:-1], ref._p)
    # Carátula oficial: el V2 ya la tiene; aquí se cambian sus campos para la versión 3.1.
    from caratula import aplicar
    aplicar(d.doc, "Documento maestro del proyecto grupal: diseño detallado ACTUALIZADO",
            "Unidad 1 · Semana 6 · Tarea 1 · Entrega parcial", "3.1", "05/12/2026")
    d.doc.core_properties.title = "Documento maestro v3.1 — ISP Manager (Grupo D)"
    d.doc.save(str(DESTINO))
    print("Generado:", DESTINO.relative_to(RAIZ))
    if faltantes:
        print("AVISO: reemplazos sin coincidencia:", faltantes)


if __name__ == "__main__":
    generar()
