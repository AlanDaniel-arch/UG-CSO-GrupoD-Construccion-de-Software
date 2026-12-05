# Plan de verificación humana — Grupo D (cierre de la Unidad 1)

**Para qué sirve.** El trabajo del cierre de la U1 se preparó y se probó de forma automática (ver el [informe final](INFORME_FINAL_GrupoD.md)), pero falta la revisión de las personas. Cada integrante verifica una parte concreta en su computadora, sube la evidencia **desde su propia cuenta de GitHub** (así su aporte queda en el historial) y marca su checklist.

| | |
|---|---|
| **Fecha límite de verificación** | **domingo 13/12/2026** (margen de corrección hasta el cierre interno del 15/12/2026) |
| Cierre del aula (todas las actividades de la U1) | jueves 17/12/2026, 05:09 |
| Dónde subir la evidencia | Opción A: un commit en `evidencias/verificacion/<apellido>/` (capturas `.png` y salidas `.txt`) en una rama `nombre/verificacion` con su PR. Opción B: un comentario con capturas o una **aprobación** en el Pull Request indicado |
| Dónde marcar | En tu **issue de verificación** (etiqueta `verificacion`) o, si no existe, en la tabla final de este archivo mediante un PR |

**Pull Requests:** los 8 PR del cierre (#5 a #12) y los 5 de la sesión del 05/12 (#35 a #39) **ya están unidos**. El grupo aprobó unirlos sin revisión previa por la fecha de cierre; la revisión de cada integrante se hace **ahora**, en su issue. El detalle de cada PR está en [`pull_requests/`](pull_requests/) y en GitHub.

## Actualización 05/12/2026 — qué hay de nuevo para revisar

**Para todos, primero:** el historial de Git se reescribió el 05/12/2026 (datos personales borrados). **Vuelve a clonar** el repositorio antes de verificar nada y **no subas nada desde una copia anterior** ([instrucciones](../../NOTAS_PARA_EL_EQUIPO.md#0-vuelve-a-clonar-el-repositorio-obligatorio)). Marca «Volví a clonar» en tu issue.

| Integrante | Issue | Qué revisar ahora (detalle en el issue) |
|---|---|---|
| Alvarado Vargas Jostin Paul | #13 | Diseño v3.1: CC-13 a CC-17, §15.5 (rutas y roles) y §15.8 (avance); captura redactada del alcance v1 |
| Castillo Torres Aaron Andrés | #14 | **Compilación de la web en su máquina (1):** build, 200 pruebas sin MySQL y la web con dos roles |
| Gutiérrez Muñoz Alan Daniel | #15 | Mensaje a GitHub Support, borrar el respaldo local, protección de `main`, enlace en el aula |
| Martínez Tomalá Marcos Williams | #16 | Plan de pruebas final v2.1 (TC-RF, TC-WEB, TC-E2E) y plantilla oficial |
| Mina Guacho Andrea Rosario | #17 | **Tolerancia a fallos en la web:** bloqueo y desbloqueo, MySQL detenido → 503 y log, página 404 |
| Monge Dorado Esther Betzabeth | #18 | **La web con cada rol en Chrome y Edge** (RNF-11), PDF y QR |
| Olvera Suarez Jefferson Lenin | #19 | **Compilación de la web en su máquina (2)** y reintentos en la web; su rama fue reescrita |
| Ordoñez Zeas Luis Alberto | #20 | Cifras de `evidencias/web/` |
| Requelme Quinto Jostin Jair | #21 | BIT_07 (datos, firmas y decisiones) y acta de CC-01 a CC-17 |
| Tenegusñay Tiban Belinda Elizabeth | #22 | Artículo actualizado (borrador) |

Cómo ejecutar la web: [README, sección E](../../README.md#e-aplicación-aspnet-core-mvc-proyectosrcsistemagestionispweb).

> **Para todos (no verificable desde el repositorio).** Confirma en tu issue que entregaste en el aula tus tareas individuales y foros: **S1 T1, S1 T2, S1 Foro, S2 T1, S2 Foro, S3 Foro, S4 Foro y la lección en línea de S5**. No se sube su contenido al repositorio; basta con marcar la casilla.

---

## 1. Alvarado Vargas Jostin Paul — `@JxstinAlvarado` · Documentos de la S2 y diseño actualizado

- [ ] Abrir el alcance V1 ([`.docx`](../../unidad-1/semana-02_T2_alcance-del-proyecto/SISTEMA_DE_GESTION_ISP.docx) y [`.pdf`](../../unidad-1/semana-02_T2_alcance-del-proyecto/SISTEMA_DE_GESTION_ISP.pdf)) y el [Diseño Detallado ACTUALIZADO v3.0](../../unidad-1/semana-06_T1_entrega-parcial/Diseno_Detallado_GrupoD_Actualizado.pdf).
- [ ] Revisar que los módulos (M1–M4), los requerimientos (RF/RNF/RN) y las tecnologías del documento coincidan con el código real ([`proyecto/src/README.md`](../../proyecto/src/README.md)).
- [ ] Comprobar que las rutas citadas existen (§10.3 y §15.6) y que está la carátula completa.
- [ ] Revisar el control de cambios CC-01 a CC-12 y el capítulo 15 (sobre todo el cálculo del avance del §15.7).
- [ ] Abrir los PDF **en GitHub** (vista web) y confirmar que se ven bien.
- [ ] Revisar y **aprobar** el PR de documentos (`alan/u1-s6-documentos`).
- [ ] Confirmar las tareas individuales y los foros (ver arriba).
- **Evidencia:** aprobación o comentario en el PR de documentos con lo encontrado.

## 2. Castillo Torres Aaron Andrés — `@aa1218-a` · Compilación de C# (máquina 1)

- [ ] Clon limpio: `git clone …` y `git checkout alan/informe-final` (o `main` una vez unidos los PR).
- [ ] `dotnet build proyecto/SistemaGestionISP.sln` → 0 errores. Captura.
- [ ] `dotnet test proyecto/SistemaGestionISP.sln --filter "Categoria!=Integracion"` → 112 aprobadas. Captura.
- [ ] Crear la base con `proyecto/database/base_datos_isp.sql`, definir `ISP_DB_CONNECTION` y ejecutar `dotnet run --project proyecto/src/SistemaGestionISP`.
- [ ] En la opción 6, probar los 3 casos del foro: `noexiste/x`, `cajero` con 3 claves malas (la 3.ª bloquea), `cajero/cajero123` sigue bloqueada. Captura de cada uno.
- [ ] Revisar el PR de compilación (`alan/compilacion-csharp`): él escribió el código base.
- [ ] Confirmar las tareas individuales y los foros.
- **Evidencia:** `evidencias/verificacion/castillo/` (capturas) y aprobación del PR de compilación.

## 3. Gutiérrez Muñoz Alan Daniel — `@AlanDaniel-arch` · Administración de GitHub

- [ ] **Abrir los 8 Pull Requests** con `docs/informe/pull_requests/crear_prs_e_issues.ps1`, o a mano con las descripciones de [`pull_requests/`](pull_requests/).
- [ ] Activar la **protección de `main`** con los pasos del [informe final, §9.2](INFORME_FINAL_GrupoD.md#92-protección-de-main-pasos-exactos).
- [ ] Confirmar que el **CI está en verde** en cada PR.
- [ ] Revisar que los PR #1–#4 estén cerrados y unidos, y que los nuevos se unan en orden **después de la aprobación de otro integrante**.
- [ ] Crear los **tags** de cada entrega con los comandos del [informe final, §9.1](INFORME_FINAL_GrupoD.md#91-tags-de-entrega-ejecutar-después-de-unir-los-pr).
- [ ] Confirmar que el **mismo enlace** del repositorio está subido en todas las tareas grupales del aula (S2 T2, S3 T1, S4 T1, S5 T1 y S6 T1).
- [ ] Crear los issues `CC-01` a `CC-12` del control de cambios (Tabla 28, paso 1).
- [ ] Confirmar las tareas individuales y los foros.
- **Evidencia:** capturas de la regla de protección y del CI en verde en `evidencias/verificacion/gutierrez/`.

## 4. Martínez Tomalá Marcos Williams — `@MarckT17` · Plantilla y plan de pruebas

- [ ] Descargar del aula la **plantilla oficial del plan de pruebas** y subirla a `plantillas/` desde tu cuenta.
- [ ] Comparar [`Plan_de_Pruebas_GrupoD`](../../unidad-1/semana-05_T1_avance-3-plan-de-pruebas/Plan_de_Pruebas_GrupoD.pdf) y la [versión final](../../unidad-1/semana-06_T1_entrega-parcial/Plan_de_Pruebas_GrupoD_Final.pdf) con la plantilla. Si cambian las secciones o el orden, ajustar `docs/herramientas/generar_plan_pruebas.py` (o pedir ayuda) y regenerar.
- [ ] Publicar los casos de [`Casos_de_Prueba_Foro.md`](../../unidad-1/semana-05_foro_casos-de-prueba/Casos_de_Prueba_Foro.md) en el **foro S5** y **comentar a 2 grupos distintos**.
- [ ] Confirmar las tareas individuales y los foros.
- **Evidencia:** commit de la plantilla en `plantillas/` y captura del foro en `evidencias/verificacion/martinez/`.

## 5. Mina Guacho Andrea Rosario — `@andreathv2` · Tolerancia a fallos en ejecución

- [ ] En la **consola** (opción 6): usuario inexistente, contraseña incorrecta (quedan 2 y luego 1 intentos, en el log `logs/`) y bloqueo al 3.er intento.
- [ ] En el **prototipo** (`index.html`): los mismos 3 casos, y que «Restaurar» (Administrador) desbloquea.
- [ ] **Detener MySQL** y repetir la opción 6: deben aparecer 3 reintentos, el mensaje `[SIN CONEXIÓN]` y la consola sigue abierta.
- [ ] Contrastar lo observado con [`Tolerancia_a_Fallos.md`](../../unidad-1/semana-06_T1_entrega-parcial/Tolerancia_a_Fallos.md).
- [ ] Publicar [`Codigo_Foro_Excepciones.md`](../../unidad-1/semana-06_foro_tolerancia-a-fallos/Codigo_Foro_Excepciones.md) en el **foro S6** con el título «GRUPO D: ISP Manager — Sistema de Gestión de Clientes, Planes y Facturación para ISP» y **comentar a 2 compañeros**.
- [ ] Confirmar las tareas individuales y los foros.
- **Evidencia:** `evidencias/verificacion/mina/` (capturas de consola, prototipo y foro) y comentario en el PR de tolerancia a fallos.

## 6. Monge Dorado Esther Betzabeth — `@esthermonge1515-beep` · Prototipo web

- [ ] `node --test proyecto/tests/` → 26 aprobadas. Captura.
- [ ] Ejecutar los **27 casos funcionales** de [`plan_de_pruebas.md`](../../proyecto/tests/plan_de_pruebas.md) en **Chrome y Edge**.
- [ ] Confirmar que el escape de HTML no rompió ninguna vista: crear un cliente con el nombre `<b>Prueba</b>`; debe mostrarse como texto, no en negrita.
- [ ] Confirmar que ya **no aparecen datos personales** en el módulo de soporte (contacto genérico).
- [ ] Llenar la columna «Edge» del plan de pruebas final. Si hace falta, ajustar `generar_plan_pruebas.py` con los resultados y regenerar.
- [ ] Confirmar las tareas individuales y los foros.
- **Evidencia:** `evidencias/verificacion/monge/` (capturas por módulo y navegador).

## 7. Olvera Suarez Jefferson Lenin — `@jeydevs` · Compilación de C# (máquina 2) y su rama integrada

- [ ] Clon limpio en otra máquina: `dotnet build` y `dotnet test` (unitarias, y de integración si tiene MySQL).
- [ ] Confirmar que la integración conserva su lógica:
  - `PoliticaReintentos`: 3 intentos, 0,5 s → 1 s, errores transitorios;
  - `ValidadorCliente`: módulo 10;
  - la cadena de `catch` por niveles.
- [ ] Confirmar que su **autoría** aparece en el historial: `git log --author=JeyDevs` (3 commits) y `Co-authored-by` en 3 commits más.
- [ ] Revisar `BIT_06` y la nota de [`bitacoras/README.md`](../../bitacoras/README.md) sobre el «59 %».
- [ ] Revisar y **aprobar** el PR de tolerancia a fallos (`alan/u1-s6-tolerancia-fallos-integrada`).
- [ ] Confirmar las tareas individuales y los foros.
- **Evidencia:** aprobación del PR y capturas en `evidencias/verificacion/olvera/`.

## 8. Ordoñez Zeas Luis Alberto — `@luisalberto95xx` · Evidencias de pruebas

- [ ] Ejecutar `dotnet test proyecto/SistemaGestionISP.sln --collect:"XPlat Code Coverage"` y `node --test proyecto/tests/`.
- [ ] Generar capturas para `evidencias/pruebas/`.
- [ ] Comprobar que los números del **plan de pruebas final**, del **artículo**, de la **BIT_05** y del **informe** coinciden con lo ejecutado: 126 C# (112 + 14), 26 JS y 69,3 % de cobertura.
- [ ] Comprobar que la **matriz RF → casos** está completa y que los RF sin caso están marcados como pendientes.
- [ ] Confirmar las tareas individuales y los foros.
- **Evidencia:** `evidencias/verificacion/ordonez/` y aprobación del PR del plan de pruebas (`alan/u1-s5-plan-de-pruebas`).

## 9. Requelme Quinto Jostin Jair — `@requelemejair15-svg` · Bitácoras

- [ ] Completar **fecha real, hora de inicio y fin, lugar, autor, asistencia y firmas** en BIT_01, BIT_03, BIT_04 y BIT_05. Están en el `.docx` como `[COMPLETAR]`.
- [ ] Si la fecha real difiere, **renombrar** el `.docx` y el `.pdf` (`BIT_NN_GRUPO-D_DDMMAAAA`) y actualizar [`bitacoras/README.md`](../../bitacoras/README.md).
- [ ] Revisar la numeración (la nota de BIT_06), que no quede texto guía azul y que los porcentajes sigan la Tabla 32 (cálculo CC-07).
- [ ] Redactar el acta de aprobación de **CC-01 a CC-12** (paso 3 de la Tabla 28).
- [ ] Volver a exportar el PDF de cada bitácora modificada (Word → Guardar como PDF) para que cada `.docx` tenga su `.pdf`.
- [ ] Confirmar las tareas individuales y los foros.
- **Evidencia:** commit de las bitácoras completas desde su cuenta.

## 10. Tenegusñay Tiban Belinda Elizabeth — `@elizabethbelindat-del` · Artículos

- [ ] Leer los artículos del [Avance 1](../../unidad-1/semana-03_T1_avance-1/Articulo_Avance1_GrupoD.pdf), del [Avance 2](../../unidad-1/semana-04_T1_avance-2/Articulo_Avance2_GrupoD.pdf) y el [artículo de investigación](../../unidad-1/semana-06_T1_entrega-parcial/Articulo_Investigacion_GrupoD.pdf) (**borrador**).
- [ ] Revisar la coherencia, la ortografía, el formato y los autores.
- [ ] Comprobar que **cada referencia existe de verdad** (los DOI 10.1109/TDSC.2004.2 y 10.1109/PROC.1980.11805 resuelven) y que todas las citas están en la lista.
- [ ] Comprobar que los resultados citados coinciden con `evidencias/`.
- [ ] Agregar, si el grupo quiere, trabajos relacionados con **DOI verificable** (sección 2).
- [ ] Hacer suyo el texto y **aprobar** el PR de documentos.
- [ ] Confirmar las tareas individuales y los foros.
- **Evidencia:** aprobación o comentario en el PR de documentos y la versión revisada del artículo subida desde su cuenta.

---

## Tabla resumen

| # | Integrante | Issue | Estado | Fecha de cierre |
|:-:|---|---|---|---|
| 1 | Alvarado Vargas Jostin Paul | [COMPLETAR: n.º de issue] | ⏳ Pendiente | |
| 2 | Castillo Torres Aaron Andrés | [COMPLETAR: n.º de issue] | ⏳ Pendiente | |
| 3 | Gutiérrez Muñoz Alan Daniel | [COMPLETAR: n.º de issue] | ⏳ Pendiente | |
| 4 | Martínez Tomalá Marcos Williams | [COMPLETAR: n.º de issue] | ⏳ Pendiente | |
| 5 | Mina Guacho Andrea Rosario | [COMPLETAR: n.º de issue] | ⏳ Pendiente | |
| 6 | Monge Dorado Esther Betzabeth | [COMPLETAR: n.º de issue] | ⏳ Pendiente | |
| 7 | Olvera Suarez Jefferson Lenin | [COMPLETAR: n.º de issue] | ⏳ Pendiente | |
| 8 | Ordoñez Zeas Luis Alberto | [COMPLETAR: n.º de issue] | ⏳ Pendiente | |
| 9 | Requelme Quinto Jostin Jair | [COMPLETAR: n.º de issue] | ⏳ Pendiente | |
| 10 | Tenegusñay Tiban Belinda Elizabeth | [COMPLETAR: n.º de issue] | ⏳ Pendiente | |

> Los issues se crean con `docs/informe/pull_requests/crear_prs_e_issues.ps1` (o a mano con el texto de cada sección). Al crearlos, anota aquí el número.
