"""
generar_plan_mantenimiento.py — Plan de Mantenimiento v1 (BORRADOR anticipado de la Unidad 2).

Propósito: adelantar la base del Avance 5 (U2·S9, cierre 24/02/2027) a partir del documento maestro
(§10.4 y §11). NO es una entrega: el docente aún no la pide. El grupo debe revisarlo y completarlo.
Versión 0.2 (05/12/2026): actualizada con lo que pasó de pendiente a hecho (aplicación web y RF completos).
Uso: python docs/herramientas/generar_plan_mantenimiento.py
Proyecto: ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
"""
from comun import RAIZ, Documento

DESTINO = RAIZ / "unidad-2" / "semana-09_T1_avance-5-plan-de-mantenimiento" / "Plan_de_Mantenimiento_GrupoD_v1.docx"


def generar():
    d = Documento("Plan de Mantenimiento v1 (borrador)")
    d.caratula("Plan de Mantenimiento del Software", "ISP Manager · Política de mantenimiento, control de cambios y versionado",
               "0.2 · BORRADOR anticipado para la Unidad 2 (Avance 5)", "05 de diciembre de 2026",
               avisos=["BORRADOR — no entregado: el Avance 5 cierra el 24/02/2027 y el grupo debe revisarlo y completarlo"])
    d.indice()

    d.titulo("1. Propósito y alcance", 1)
    d.parrafo("Este plan define cómo se mantiene ISP Manager después de la entrega parcial de la Unidad 1: qué tipos de mantenimiento se aplican, cómo se solicita y aprueba un cambio, cómo se versiona el producto y qué reingeniería queda pendiente. Desarrolla las secciones 10.4 y 11 del documento maestro y sigue la clasificación de la norma ISO/IEC/IEEE 14764:2022. Lehman (1980) observó que un sistema en uso debe cambiar de forma continua y que su complejidad crece salvo que se trabaje para reducirla; este plan organiza ese trabajo.")

    d.titulo("2. Tipos de mantenimiento", 1)
    d.tabla(["Tipo", "Definición", "Acciones en ISP Manager", "Estado al 05/12/2026"], [
        ("Correctivo", "Corrige defectos encontrados después de la entrega.", "INC-01 consola con salida redirigida; INC-02 códigos truncados desde el id 1000; INC-03 script SQL no repetible; INC-06 error 1267 de MySQL en filtros con NULL.", "Realizado (U1)"),
        ("Adaptativo", "Adapta el software a cambios del entorno.", "Presentación en ASP.NET Core MVC (hecho el 05/12/2026, CC-11); adaptar la facturación a la facturación electrónica del SRI.", "Web: hecho · SRI: pendiente (posterior)"),
        ("Perfectivo", "Mejora o agrega funciones pedidas por los usuarios.", "RF-06 búsqueda, RF-07 edición, RF-08 contratos por cliente, RF-09/RF-10 planes, RF-18 PDF, RF-23 QR y RF-24 panel (hechos el 05/12/2026); pendientes: reportes de cartera vencida, pagos parciales, asignar técnico desde la web.", "RF del V2: hechos · mejoras: pendientes"),
        ("Preventivo", "Mejora la mantenibilidad para evitar fallos futuros.", "Refactorizaciones N1–N3 y W1–W6; pruebas de regresión (226 C# + 26 JS); CI en cada PR; documentación XML obligatoria; pendientes W7 y W8.", "En curso"),
    ], anchos=[2.4, 4, 6.6, 3.3], titulo=(1, "Tipos de mantenimiento y acciones previstas"))

    d.titulo("3. Proceso de solicitud de cambio", 1)
    d.parrafo("Todo cambio al alcance, a los requerimientos, al diseño o a la base de datos sigue el procedimiento de la Tabla 28 del documento maestro. La Tabla 2 lo aplica al cambio CC-01 (bloqueo de cuentas), que recorrió el proceso completo entre la versión 2.0 y la 3.0.")
    d.tabla(["Paso", "Actividad", "Evidencia en CC-01"], [
        ("1", "Registrar la solicitud con su motivo (issue CC-NN)", "Motivo: RNF-05 y foro S6; registrado en el documento maestro v2.0 (§6.4), en cambios/CC-01_bloqueo_cuentas.sql y en el issue #23 de GitHub"),
        ("2", "Analizar el impacto en requerimientos, diseño, código y pruebas", "Afecta a usuarios (2 columnas), AuthService, IUsuarioRepositorio, datos iniciales y pruebas"),
        ("3", "Aprobar o rechazar en reunión", "[COMPLETAR: acta de aprobación — Requelme]"),
        ("4", "Implementar en una rama propia y actualizar las pruebas", "Rama alan/u1-s6-tolerancia-fallos-integrada; AuthServiceTests y pruebas de integración"),
        ("5", "Revisar e integrar con un Pull Request con pruebas aprobadas", "PR #7 con la CI en verde; unido sin revisión previa por decisión del grupo del 05/12/2026 (verificación posterior en los issues)"),
        ("6", "Actualizar el documento maestro y su historial", "Diseño Detallado v3.0 y v3.1: control de cambios y §15.2"),
    ], anchos=[1.2, 6, 9.1], titulo=(2, "Procedimiento de control de cambios aplicado a CC-01"))

    d.titulo("4. Versionado y etiquetas", 1)
    d.parrafo("El producto se versiona con el documento maestro (1.0 alcance, 2.0 documento maestro, 3.0 entrega parcial y 3.1 aplicación web). Cada entrega del aula se congela con una etiqueta anotada de Git sobre el commit de merge que la completa (V2 §3.3), de modo que el docente pueda revisar exactamente lo entregado aunque el repositorio siga cambiando.")
    d.tabla(["Etiqueta", "Entrega", "Momento de creación"], [
        ("U1-S02-alcance", "Alcance del proyecto", "Al cerrar la U1, sobre el historial ya limpio de datos personales"),
        ("U1-S03-avance-1", "Avance 1", "Ídem"),
        ("U1-S04-avance-2", "Avance 2", "Ídem"),
        ("U1-S05-avance-3", "Avance 3 · plan de pruebas", "Ídem"),
        ("U1-S06-entrega-parcial", "Entrega parcial", "Ídem"),
        ("U2-S09-avance-5 / U2-S10-avance-6", "Avances 5 y 6 · plan de mantenimiento", "Al cerrar cada avance"),
    ], anchos=[5, 6, 5.3], titulo=(3, "Etiquetas de entrega"))

    d.titulo("5. Soportabilidad", 1)
    d.lista(["**Código analizable:** comentario de propósito en cada archivo y documentación XML obligatoria en los miembros públicos (el compilador avisa si falta).",
             "**Regresión automática:** `dotnet test` y `node --test` con un solo comando; integración continua en cada push y Pull Request.",
             "**Diagnóstico:** registro de errores en `logs/` con el tipo de excepción, la causa y la pila.",
             "**Configuración externa:** la cadena de conexión se toma de `ISP_DB_CONNECTION`; ningún secreto en el repositorio.",
             "**Base de datos reproducible:** el script oficial es repetible y crea los mismos datos de demostración."])

    d.titulo("6. Reingeniería pendiente", 1)
    d.parrafo("Pressman (2013) describe la reingeniería como un ciclo de análisis de inventario, reestructuración de documentos, ingeniería inversa, reestructuración de código y de datos e ingeniería hacia adelante. La Tabla 4 sitúa los pendientes en ese ciclo.")
    d.tabla(["Pendiente", "Actividad de reingeniería", "Prioridad"], [
        ("V2-2 · datos globales del prototipo (`state`, `currentUser`)", "Resuelto en la web: sesión del servidor con cookie y datos en MySQL; queda en el prototipo de demostración", "Baja"),
        ("V2-8 · columna redundante `pagos.id_cliente`", "Reestructuración de datos: eliminarla o mantenerla con su validación (nuevo CC-NN)", "Media"),
        ("Migración del prototipo a ASP.NET Core MVC", "Ingeniería hacia adelante: controlador y vistas Razor por módulo, reutilizando servicios y repositorios", "Hecho (05/12/2026)"),
        ("V2-1 / V2-4 · archivos grandes y formularios duplicados", "Resuelto en la web con vistas parciales Razor; falta decidir si el prototipo se retira o se conserva como demostración", "Baja"),
        ("W7 · consultas que leen la lista completa para tomar un elemento", "Reestructuración de código: Obtener(id) en los repositorios de equipos y planes", "Baja"),
        ("W8 · estado del contrato como texto en ClienteResumen", "Reestructuración de código: usar el enum EstadoContrato", "Baja"),
    ], anchos=[6, 7.6, 2.7], titulo=(4, "Reingeniería pendiente"))
    d.aviso("[COMPLETAR por el grupo antes del 24/02/2027: responsables, calendario de la Unidad 2 y métricas de mantenimiento — responsables del Avance 5 por asignar (V2 Tabla 31).]")
    d.referencias(["iso14764", "pressman", "v2",
                   "Lehman, M. M. (1980). Programs, life cycles, and laws of software evolution. *Proceedings of the IEEE, 68*(9), 1060–1076. https://doi.org/10.1109/PROC.1980.11805"])
    return d.guardar(DESTINO)


if __name__ == "__main__":
    generar()
