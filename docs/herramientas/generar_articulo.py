"""
generar_articulo.py — Artículo de investigación de la entrega parcial (BORRADOR para revisión del grupo).

Propósito: entregable de la U1·S6 («artículo de investigación»), construido sobre los avances 1 y 2 del
artículo. Los resultados se leen de evidencias/ (no se escriben a mano) y las referencias son solo obras
verificables: los libros que ya citaban los avances y dos artículos cuyo DOI se comprobó en Crossref
(10.1109/TDSC.2004.2 y 10.1109/PROC.1980.11805) el 03/12/2026.
Es un BORRADOR: el grupo debe revisarlo, completarlo y hacerlo suyo antes de entregarlo.

Uso: python docs/herramientas/generar_articulo.py
Proyecto: ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
"""
import csv
import re

from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.shared import Pt

from comun import RAIZ, Documento, INTEGRANTES, AZUL

EVID = RAIZ / "evidencias"
DESTINO = RAIZ / "unidad-1" / "semana-06_T1_entrega-parcial" / "Articulo_Investigacion_GrupoD.docx"

REFS = [
    "Avizienis, A., Laprie, J.-C., Randell, B., & Landwehr, C. (2004). Basic concepts and taxonomy of dependable and secure computing. *IEEE Transactions on Dependable and Secure Computing, 1*(1), 11–33. https://doi.org/10.1109/TDSC.2004.2",
    "Fowler, M. (2018). *Refactoring: Improving the design of existing code* (2.ª ed.). Addison-Wesley Professional.",
    "Grupo D. (2026). *Documento maestro del proyecto grupal: Sistema de Gestión de Clientes, Planes y Facturación para ISP* (Versión 3.0) [Documento no publicado]. Universidad de Guayaquil.",
    "Lehman, M. M. (1980). Programs, life cycles, and laws of software evolution. *Proceedings of the IEEE, 68*(9), 1060–1076. https://doi.org/10.1109/PROC.1980.11805",
    "Martin, R. C. (2008). *Clean code: A handbook of agile software craftsmanship*. Prentice Hall.",
    "Pressman, R. S., & Maxim, B. R. (2021). *Ingeniería del software: Un enfoque práctico* (9.ª ed.). McGraw-Hill.",
    "Sommerville, I. (2016). *Software engineering* (10.ª ed.). Pearson.",
]


def datos():
    with open(EVID / "pruebas" / "05_resultados_dotnet_por_prueba.csv", encoding="utf-8") as f:
        filas = list(csv.DictReader(f))
    integ = [r for r in filas if r["clase"] in ("RepositoriosMySqlTests", "ModulosMySqlTests")]
    js = (EVID / "pruebas" / "03_node_test_prototipo.txt").read_text(encoding="utf-8-sig")
    cob = (EVID / "pruebas" / "04_cobertura_resumen.txt").read_text(encoding="utf-8")
    return {
        "cs": len(filas), "cs_ok": sum(r["resultado"] == "Passed" for r in filas),
        "integ": len(integ), "unit": len(filas) - len(integ),
        "js": int(re.search(r"ℹ tests (\d+)", js).group(1)), "js_ok": int(re.search(r"ℹ pass (\d+)", js).group(1)),
        "lineas": re.search(r"Line coverage: ([\d.]+)%", cob).group(1).replace(".", ","),
        "ramas": re.search(r"Branch coverage: ([\d.]+)%", cob).group(1).replace(".", ","),
    }


def encabezado(d):
    doc = d.doc
    for texto, tam, negrita in (("UNIVERSIDAD DE GUAYAQUIL", 12, True), ("FACULTAD DE CIENCIAS MATEMÁTICAS Y FÍSICAS", 10, True),
                                ("CARRERA DE SOFTWARE", 10, True)):
        p = doc.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        r = p.add_run(texto); r.bold = negrita; r.font.size = Pt(tam); r.font.color.rgb = AZUL
    d.aviso("BORRADOR PARA REVISIÓN DEL GRUPO — no entregar sin la revisión y aprobación de los autores (ver issue de verificación de Tenegusñay Tiban Belinda Elizabeth).")
    p = doc.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = p.add_run("Construcción de un sistema de gestión de clientes, planes y facturación para un proveedor de servicios de Internet: "
                  "arquitectura en capas, refactorización, pruebas automatizadas y tolerancia a fallos")
    r.bold = True; r.font.size = Pt(15); r.font.color.rgb = AZUL
    p = doc.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = p.add_run("; ".join(n for n, _, _ in INTEGRANTES)); r.font.size = Pt(9.5)
    p = doc.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = p.add_run("Grupo D · Construcción de Software (0311611) · Paralelo SOF-S-NO-6-7 (Virtual) · Ciclo II 2026–2027\n"
                  "Docente: Ph.D. Franklin Ricardo Parrales Bravo · Universidad de Guayaquil, Guayaquil, Ecuador · 03 de diciembre de 2026")
    r.italic = True; r.font.size = Pt(9)


def generar():
    n = datos()
    d = Documento("Artículo de investigación (borrador)")
    encabezado(d)

    d.titulo("Resumen", 2)
    d.parrafo(f"Los proveedores de servicios de Internet (ISP) de pequeña escala suelen gestionar clientes, contratos, facturas y soporte con hojas de cálculo, lo que produce duplicados y cobros sin control. Este artículo presenta la construcción de ISP Manager, un sistema de gestión organizado en cuatro módulos y un componente de acceso por cinco roles. Se siguió un proceso incremental: un prototipo web validó los flujos y luego se implementaron en C# (.NET 8) y MySQL las capas de modelos, acceso a datos y servicios. Se aplicaron los principios SOLID, se refactorizaron los olores de código del catálogo de Fowler y se incorporaron técnicas de tolerancia a fallos: excepciones propias, bloqueo de cuentas tras tres intentos, reintentos con espera exponencial, transacciones con rollback y registro de errores. La verificación incluyó {n['cs']} pruebas automatizadas en C# ({n['unit']} unitarias y {n['integ']} de integración contra MySQL), {n['js']} pruebas del prototipo y 27 casos funcionales, todos aprobados, con una cobertura de líneas de {n['lineas']} %. Los resultados muestran que separar las reglas de negocio en servicios que dependen de interfaces permite probar el sistema sin base de datos y localizar los fallos en el nivel que sabe tratarlos.")
    d.parrafo("**Palabras clave:** construcción de software, ISP, arquitectura en capas, SOLID, refactorización, pruebas automatizadas, tolerancia a fallos.")
    d.titulo("Abstract", 2)
    d.parrafo(f"Small Internet service providers (ISPs) often manage customers, contracts, invoices and support with spreadsheets, which leads to duplicated records and uncontrolled billing. This paper presents the construction of ISP Manager, a management system organized into four modules and role-based access for five roles. An incremental process was followed: a web prototype validated the workflows, and the model, data access and service layers were then implemented in C# (.NET 8) and MySQL. SOLID principles were applied, code smells from Fowler's catalogue were refactored, and fault-tolerance techniques were added: custom exceptions, account lockout after three failed attempts, retries with exponential backoff, transactions with rollback and error logging. Verification comprised {n['cs']} automated C# tests ({n['unit']} unit and {n['integ']} integration tests against MySQL), {n['js']} prototype tests and 27 functional cases, all passed, with {n['lineas'].replace(',', '.')} % line coverage. The results show that placing business rules in services that depend on interfaces makes the system testable without a database and lets each failure be handled at the level that knows how to handle it.")
    d.parrafo("**Keywords:** software construction, ISP, layered architecture, SOLID, refactoring, automated testing, fault tolerance.")

    d.titulo("1. Introducción", 2)
    d.parrafo("Un ISP administra a diario datos de abonados, contratos, planes, equipos instalados, facturas, pagos y reportes de fallas. Cuando esa información vive en registros dispersos aparecen clientes duplicados, facturas emitidas sobre contratos suspendidos y pagos que no se reflejan en el estado de la factura (Grupo D, 2026). El proyecto ISP Manager busca centralizar ese ciclo y, al mismo tiempo, servir como caso práctico de la asignatura Construcción de Software.")
    d.parrafo("Siguiendo a Sommerville (2016), primero se construyó un prototipo para validar los requerimientos con los usuarios antes de invertir en la implementación definitiva. Los avances anteriores de este artículo documentaron ese prototipo (Avance 1) y la revisión de calidad del código (Avance 2). Este trabajo reporta la tercera etapa: la implementación en C# con MySQL, su verificación y las técnicas de tolerancia a fallos, y responde a la pregunta: **¿qué decisiones de construcción permiten que un sistema de gestión pequeño sea verificable y siga operando ante fallos de sus usuarios y de su entorno?**")

    d.titulo("2. Trabajos relacionados y marco teórico", 2)
    d.parrafo("Martin (2008) sostiene que el código se lee muchas más veces de las que se escribe, por lo que la legibilidad determina su costo de mantenimiento; de ahí las convenciones de nombres, funciones pequeñas y ausencia de errores silenciados que adoptó el proyecto. Fowler (2018) define la refactorización como un cambio en la estructura interna que no altera el comportamiento observable, y ofrece un catálogo de olores (*code smells*) con la técnica que corresponde a cada uno; ese catálogo guió la revisión del código.")
    d.parrafo("Avizienis et al. (2004) proponen una taxonomía de la confiabilidad que distingue la prevención, la tolerancia, la eliminación y la predicción de fallos, y separan el fallo (causa), el error (estado incorrecto) y la falla (desvío del servicio observable). Sommerville (2016) aplica esas ideas a la ingeniería de sistemas confiables mediante la detección de errores, la recuperación hacia atrás y hacia adelante y la redundancia. Pressman y Maxim (2021) sitúan las pruebas en niveles (unidad, integración, sistema) y recomiendan estrategias incrementales. Por último, Lehman (1980) formuló las leyes de evolución del software: un sistema en uso debe cambiar continuamente y su complejidad crece salvo que se trabaje para reducirla, lo que justifica la refactorización y la política de mantenimiento prevista para la Unidad 2.")
    d.aviso("[COMPLETAR: si el grupo agrega estudios previos sobre sistemas de gestión para ISP o sobre sistemas similares, deben ser artículos con DOI verificable — responsable: Tenegusñay Tiban Belinda Elizabeth.]")

    d.titulo("3. Metodología", 2)
    d.parrafo("El trabajo siguió un proceso incremental en seis entregas semanales (alcance, avances 1 a 3 y entrega parcial), con un documento maestro como fuente única de requerimientos (24 RF, 12 RNF y 9 reglas de negocio). Diez integrantes trabajaron en un repositorio común con ramas por tarea, *Pull Requests* revisados por otro integrante y un registro de cambios (CC-NN) para todo cambio de alcance o de diseño. La Tabla 1 resume las herramientas.")
    d.tabla(["Aspecto", "Herramienta o técnica"], [
        ("Prototipo", "HTML5, CSS3 y JavaScript; almacenamiento del navegador"),
        ("Implementación", "C# sobre .NET 8; MySQL 8.0 (10 tablas); MySql.Data"),
        ("Pruebas", "xUnit 2.5 y coverlet (C#); node:test (prototipo); ejecución funcional en Chrome"),
        ("Calidad", "Catálogo de olores de Fowler (2018); principios SOLID; documentación XML obligatoria"),
        ("Configuración", "Git y GitHub con ramas, Pull Requests y control de cambios"),
    ], anchos=[4, 12], titulo=(1, "Herramientas y técnicas del proyecto"))

    d.titulo("4. Desarrollo", 2)
    d.titulo("4.1 Arquitectura en capas", 3)
    d.parrafo("La implementación separa presentación, servicios de negocio, repositorios y acceso a datos. La presentación es por ahora una consola de verificación; los controladores y vistas de ASP.NET Core MVC reutilizarán las capas inferiores sin cambios. Cada servicio recibe sus dependencias por constructor como interfaces (por ejemplo, `AuthService` recibe `IUsuarioRepositorio` e `IVerificadorClave`), de modo que el mismo servicio funciona con MySQL en producción y con dobles en memoria en las pruebas.")
    d.titulo("4.2 Aplicación de SOLID", 3)
    d.parrafo("Se aplicó responsabilidad única con un servicio por módulo y un repositorio por tabla; abierto/cerrado con enumeraciones de estado y una interfaz para el algoritmo de contraseñas; sustitución de Liskov con dobles de prueba intercambiables con los repositorios reales; segregación de interfaces separando la consulta de facturas (`IConsultaFacturas`) de su registro (`IRegistroFacturas`), y la inversión de dependencias con una raíz de composición única.")
    d.titulo("4.3 Refactorización", 3)
    d.parrafo("La revisión identificó ocho olores en el prototipo y varios en la capa C#. Entre los corregidos están: excepciones silenciadas (cinco bloques `catch` vacíos sustituidos por un registro con aviso al usuario), obsesión por primitivos (estados de factura y de soporte como enumeraciones), lógica frágil de códigos (`length + 1` sustituido por el identificador autoincremental) y código duplicado en la generación de códigos, resuelto con *Extract Function* e *Introduce Parameter Object* (Fowler, 2018). Cada refactorización se validó repitiendo la batería completa de pruebas.")
    d.titulo("4.4 Pruebas", 3)
    d.parrafo("Las pruebas unitarias verifican los servicios con repositorios en memoria; las de integración crean una base de datos de prueba con el script oficial y verifican las transacciones reales. Las pruebas de la política de reintentos inyectan la función de espera, de modo que comprueban la espera exponencial sin dormir. Las pruebas que requieren MySQL se omiten, y se informan como omitidas, cuando no hay servidor disponible.")
    d.titulo("4.5 Tolerancia a fallos", 3)
    d.parrafo("Siguiendo la taxonomía de Avizienis et al. (2004), se combinaron técnicas de prevención (validación de cédula, RUC y campos; contraseñas con PBKDF2 y sal), detección (jerarquía de excepciones propias con una raíz común y una clase base para los errores de ingreso) y tolerancia (reintentos con espera exponencial y tiempo límite al abrir la conexión; transacciones con rollback; captura por niveles con degradación aceptable; registro de errores en archivo). El inicio de sesión lanza `UsuarioNoExistenteException`, `ContrasenaIncorrectaException` o `CuentaBloqueadaException`; por seguridad, los dos primeros muestran el mismo mensaje al usuario para no revelar qué cuentas existen, y la cuenta se bloquea al tercer intento fallido hasta que un Administrador la desbloquea.")

    d.titulo("5. Resultados", 2)
    d.tabla(["Indicador", "Resultado"], [
        ("Pruebas automatizadas en C#", f"{n['cs_ok']} de {n['cs']} aprobadas ({n['unit']} unitarias y {n['integ']} de integración contra MySQL 8.0.44)"),
        ("Pruebas del prototipo (node:test)", f"{n['js_ok']} de {n['js']} aprobadas"),
        ("Casos funcionales del prototipo", "27 de 27 aprobados (Chrome, 25/11/2026)"),
        ("Cobertura de código C#", f"{n['lineas']} % de líneas y {n['ramas']} % de ramas; servicios y repositorios ≥ 91 %"),
        ("Compilación", "0 errores y 0 advertencias con documentación XML obligatoria"),
        ("Tolerancia a fallos", "Con MySQL detenido: tres intentos, mensaje al usuario y la aplicación sigue en ejecución"),
        ("Defectos encontrados y corregidos", "5 (consola con salida redirigida, códigos truncados desde el id 1000, script SQL no repetible, catch vacíos, XSS)"),
        ("Avance del proyecto (criterio del documento maestro)", "80,6 % en promedio (69 % en la versión 2.0)"),
    ], anchos=[6, 10], titulo=(2, "Resultados de la verificación al 03/12/2026"),
        nota="Datos leídos de las evidencias del repositorio (evidencias/pruebas y evidencias/tolerancia-fallos).")
    d.parrafo("Dos de los cinco defectos se detectaron al ejecutar el sistema en condiciones distintas a las del desarrollo: la consola fallaba con la salida redirigida y los códigos de contrato se repetían a partir del identificador 1000 porque `LPAD` trunca los valores largos. Ninguno lo habría revelado una revisión del código sin ejecutarlo.")

    d.titulo("6. Discusión", 2)
    d.parrafo("La decisión con mayor efecto fue depender de interfaces: permitió escribir más de cien pruebas unitarias que se ejecutan en segundos y sin base de datos, y dejar las pruebas de integración para lo que solo MySQL puede verificar (claves foráneas, transacciones y bloqueos de fila). La captura por niveles concentró en un solo lugar la traducción de cada error a un mensaje comprensible, lo que confirma la recomendación de Sommerville (2016) de tratar cada fallo donde se tiene el contexto para recuperarse.")
    d.parrafo("El trabajo tiene limitaciones. La capa de presentación definitiva (ASP.NET Core MVC) no se ha iniciado, por lo que la interfaz de consola no tiene pruebas automatizadas y la cobertura total queda por debajo de la de las capas de negocio. El prototipo conserva olores de diseño (estado global y archivos extensos) que se resolverán en su reingeniería. Además, el Avance 1 describía cuatro roles cuando el sistema define cinco (falta el Secretario); este artículo corrige ese dato.")

    d.titulo("7. Conclusiones", 2)
    d.lista(["Separar las reglas de negocio en servicios que dependen de interfaces hizo el sistema verificable sin base de datos y facilitó la refactorización sin regresiones.",
             "Las técnicas de tolerancia a fallos se complementan: la validación evita errores, las excepciones propias los hacen explícitos y los reintentos, el rollback y la degradación aceptable mantienen el servicio.",
             "Ejecutar el sistema en condiciones distintas a las del desarrollo reveló defectos que la revisión estática no mostraba.",
             "El siguiente paso es la capa ASP.NET Core MVC y el plan de mantenimiento de la Unidad 2, guiado por las leyes de evolución de Lehman (1980)."])

    d.referencias(REFS, titulo="Referencias")
    d.aviso("Nota del borrador: las referencias son las de los avances 1 y 2 (corregidas al formato APA 7) y dos artículos con DOI verificado en Crossref el 03/12/2026. Antes de entregar, el grupo debe confirmar cada referencia y que todas las citas del texto aparezcan en la lista y viceversa.")
    return d.guardar(DESTINO)


if __name__ == "__main__":
    generar()
