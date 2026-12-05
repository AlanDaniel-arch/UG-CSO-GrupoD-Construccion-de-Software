# Bitácoras de actividades (minutas de reunión)

Plantilla del docente: [`/plantillas/FRPB-CSO-PLANTILLA-BITACORA.doc`](../plantillas/FRPB-CSO-PLANTILLA-BITACORA.doc)

**Nombre del archivo:** `BIT_NN_GRUPO-D_DDMMAAAA` (subir en `.docx` y en `.pdf`).

Cada bitácora contiene:
- tema, institución, autor, fecha, hora de inicio y fin, lugar y referencias;
- participantes con función y firma;
- aspectos tratados y lista de acciones (responsable y fecha);
- **módulos implementados con su porcentaje de avance**.

Antes de subirla hay que borrar el texto guía en cursiva y azul de la plantilla.

| N.º | Fecha | Tema | Entrega | Archivo | Pendiente |
|---|---|---|---|---|---|
| 01 | 27/10/2026 *(provisional)* | Organización del grupo, elección del proyecto y alcance | U1 · S2 | [`.pdf`](BIT_01_GRUPO-D_27102026.pdf) · [`.docx`](BIT_01_GRUPO-D_27102026.docx) | Fecha real, horas, lugar, autor, asistencia y firmas |
| 02 | 25/11/2026 | Coordinación técnica, arquitectura inicial y entrega del Avance 1 | U1 · S3 | [`.pdf`](BIT_02_GRUPO-D_25112026.pdf) · [`.docx`](BIT_02_GRUPO-D_25112026.docx) | — (acta histórica; ver la nota) |
| 03 | 25/11/2026 | Code smells, refactorización y organización del repositorio (Avance 2) | U1 · S4 | [`.pdf`](BIT_03_GRUPO-D_25112026.pdf) · [`.docx`](BIT_03_GRUPO-D_25112026.docx) | Hora de inicio y fin, y asistentes |
| 04 | 03/12/2026 *(provisional)* | Avance 3: plan de pruebas y pruebas automatizadas | U1 · S5 | [`.pdf`](BIT_04_GRUPO-D_03122026.pdf) · [`.docx`](BIT_04_GRUPO-D_03122026.docx) | Fecha real, horas, lugar, autor, asistencia y firmas |
| 05 | 03/12/2026 *(provisional)* | Entrega parcial: tolerancia a fallos, módulos, diseño actualizado y artículo | U1 · S6 | [`.pdf`](BIT_05_GRUPO-D_03122026.pdf) · [`.docx`](BIT_05_GRUPO-D_03122026.docx) | Fecha real, horas, lugar, autor, asistencia y firmas |
| 06 | 25/11/2026 | Coordinación de la entrega parcial con plan de pruebas y tolerancia a fallos | U1 · S6 | [`.pdf`](BIT_06_GRUPO-D_25112026.pdf) · [`.docx`](BIT_06_GRUPO-D_25112026.docx) | Revisión de Olvera (su autor) |
| 07 | 05/12/2026 *(provisional)* | Cierre de la U1: unión de los PR, aplicación web, RF completos y limpieza del historial | U1 · S6 | [`.pdf`](BIT_07_GRUPO-D_05122026.pdf) · [`.docx`](BIT_07_GRUPO-D_05122026.docx) | Fecha real, horas, lugar, autor, asistencia, firmas y quiénes aprobaron cada decisión |

**Responsable de completar y firmar:** Requelme Quinto Jostin Jair (coordinación y bitácoras, V2 §12.1), con fecha límite 13/12/2026. Si la fecha real de una reunión no coincide con la del nombre del archivo, hay que renombrar el `.docx` y el `.pdf` y actualizar esta tabla.

## Notas sobre la numeración y los porcentajes

- **Cómo se generaron BIT_01, BIT_04 y BIT_05 (03/12/2026).** Se usó la plantilla oficial y se escribieron con lo que consta en el repositorio y en Git (temas, acciones, responsables y avance). La fecha del nombre es la del hito documentado: BIT_01 toma la del alcance v1.0 (27/10/2026) y BIT_04 y BIT_05 la del trabajo registrado en Git (03/12/2026). Todo lo que depende de las personas está marcado `[COMPLETAR]`.
- **Por qué BIT_06 tiene fecha anterior a BIT_04 y BIT_05.** Jefferson Olvera creó BIT_06 el 25/11/2026 en su rama de la entrega parcial (S6), antes de que existieran las minutas de las semanas 5 y 6. Para no cambiar la autoría de su archivo no se renumeró. El orden por número no es cronológico.
- **Porcentajes.**
  - BIT_02 usa los porcentajes antiguos (30/25/15/40 % de una aplicación de consola); se reemplazaron por el criterio de la **Tabla 32 del documento maestro**, que aplica BIT_03 (M1–M4 = 70 %, Acceso ≈ 65 %).
  - BIT_04 (75,4 %), BIT_05 (80,6 %) y BIT_07 (**100 %**, con la aplicación web y los 24 RF) usan el refinamiento **CC-07** del diseño v3.0: el componente ASP.NET (30 %) se reparte entre cuatro capas y según los RF implementados, con el cálculo a la vista. Ese refinamiento debe aprobarse en reunión.
  - BIT_06 menciona un «avance global de 59 %» sin tabla de cálculo; prevalece el criterio del documento maestro.
