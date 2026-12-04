## Qué cambia
Documentos académicos de la entrega parcial. Todos van en `.docx` y `.pdf`, con carátula institucional y referencias APA 7.

- **Diseño Detallado ACTUALIZADO v3.0** (`unidad-1/semana-06_T1_entrega-parcial/`). Parte del V2 **sin cambiar autores ni capítulos**:
  - control de cambios CC-01 a CC-12;
  - rutas corregidas;
  - estados actualizados en las Tablas 20, 21, 25 y 32;
  - índice automático;
  - capítulo 15 nuevo: arquitectura real con diagramas, esquema con CC-01, excepciones, tolerancia a fallos, pruebas con resultados y **Tabla 32 recalculada con el cálculo a la vista (80,6 %)**.
- **Artículo de investigación**, construido sobre los avances 1 y 2. ⚠️ **Es un BORRADOR**: el grupo debe revisarlo y hacerlo suyo. Solo cita fuentes verificables: los libros de los avances y dos DOI comprobados en Crossref. Corrige el dato de «4 roles» del Avance 1 (son 5).
- **Bitácoras BIT_01, BIT_04 y BIT_05** con la **plantilla oficial**, sin el texto guía azul, con la tabla de módulos y su porcentaje calculado. La fecha real, las horas, el lugar, la asistencia y las firmas quedan **[COMPLETAR]** para Requelme. `bitacoras/README.md` explica la numeración (BIT_06 es anterior a BIT_04 y BIT_05).
- **Plan de mantenimiento v1:** **borrador anticipado** de la Unidad 2, no marcado como entregado.
- **Plan de pruebas final:** ahora incluye los casos de M2, M3 y M4.
- **READMEs:**
  - el principal: estado, tecnologías y un «Cómo abrir y ejecutar» completo;
  - el de cada semana: checklist con enlaces y responsables;
  - `NOTAS_PARA_EL_EQUIPO`, `proyecto/src`, `database` y `tests`.
- `docs/herramientas/`: los generadores. `generar_todo.ps1` reconstruye todos los documentos a partir de `evidencias/`.
- PDF del alcance v1, que no existía (el `.docx` original no se tocó).

## Por qué
U1·S6 pide adjuntar el **diseño detallado ACTUALIZADO**, el plan de pruebas, la bitácora con el porcentaje parcial y el **artículo**. U1·S2 pedía BIT_01. Además, todas las tareas exigen instrucciones del IDE y bitácora con su porcentaje.

## Cómo se probó
- Cada documento se generó con su script y se exportó a PDF con Word; las páginas clave se revisaron visualmente (carátula, índice, capítulo 15, tablas).
- Las cifras se leen de `evidencias/`, no se escriben a mano.
- Comprobación de que ningún documento escrito por los integrantes cambió (`git status`).

## Revisión sugerida
- @JxstinAlvarado: diseño y alcance.
- @elizabethbelindat-del: artículo.
- @requelemejair15-svg: bitácoras.

Base: `alan/implementacion-modulos`.
