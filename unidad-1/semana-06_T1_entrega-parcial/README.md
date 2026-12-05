# U1 · Semana 6 · Tarea 1 (GRUPAL)
## ENTREGA PROYECTO PARCIAL con PLAN DE PRUEBAS y TOLERANCIA A FALLOS

| | |
|---|---|
| Cierre en el aula virtual | jueves 17 de diciembre de 2026, 05:09 (cierre interno: 15/12/2026) |
| Tiempo estimado | 7 horas por integrante |
| Estado | 🔍 Material completo en el repositorio (03/12/2026). Pendiente: revisión y merge de los PR, verificación humana (issues) y aprobación del artículo en borrador |
| Tag de la entrega | `U1-S06-entrega-parcial` (comando en el [informe final](../../docs/informe/INFORME_FINAL_GrupoD.md)) |

### Qué pide la actividad (lista de control)

- [x] **PLAN DE PRUEBAS** del proyecto, versión final del parcial con resultados reales → [`Plan_de_Pruebas_GrupoD_Final.pdf`](Plan_de_Pruebas_GrupoD_Final.pdf) · [`.docx`](Plan_de_Pruebas_GrupoD_Final.docx). *Estructura provisional: hay que ajustarla a la plantilla oficial (Martínez).*
- [x] **DOCUMENTO DE DISEÑO DETALLADO (ACTUALIZADO)**, versión 3.0, con control de cambios CC-01 a CC-12 y capítulo 15 → [`Diseno_Detallado_GrupoD_Actualizado.pdf`](Diseno_Detallado_GrupoD_Actualizado.pdf) · [`.docx`](Diseno_Detallado_GrupoD_Actualizado.docx)
- [x] **TOLERANCIA A FALLOS** implementada (9 técnicas) y documentada (técnica, falla que controla, clase y método, activación, prueba) → [`Tolerancia_a_Fallos.md`](Tolerancia_a_Fallos.md)
- [x] **Artículo de investigación** → [`Articulo_Investigacion_GrupoD.pdf`](Articulo_Investigacion_GrupoD.pdf) · [`.docx`](Articulo_Investigacion_GrupoD.docx). ⚠️ **BORRADOR: el grupo debe revisarlo y aprobarlo** (Tenegusñay).
- [x] Porcentaje de avance **parcial** en la bitácora → [`BIT_05_GRUPO-D_03122026`](../../bitacoras/BIT_05_GRUPO-D_03122026.pdf): 80,6 % con el criterio de la Tabla 32 y su cálculo. *Faltan la fecha real, las horas, la asistencia y las firmas (Requelme).*
- [x] Código fuente **comentado**, en [`/proyecto/src`](../../proyecto/src): cabecera de propósito en cada archivo y documentación XML obligatoria (0 advertencias).
- [x] Instrucciones para abrir el proyecto en el IDE → [README principal](../../README.md#cómo-abrir-y-ejecutar-el-proyecto)
- [x] Bitácora con los módulos implementados y su **porcentaje de avance** → [`/bitacoras`](../../bitacoras)

### Evidencias de ejecución

- [`evidencias/tolerancia-fallos/`](../../evidencias/tolerancia-fallos/):
  - consola con los 3 casos de inicio de sesión;
  - MySQL detenido (reintentos y mensaje);
  - rollback y RN-07 verificados en la base.
- [`evidencias/pruebas/`](../../evidencias/pruebas/): `dotnet test` 126/126, `node --test` 26/26 y cobertura de 69,3 %.
- [`evidencias/modulos/`](../../evidencias/modulos/): M2, M3 y M4 en la consola con permisos por rol.

### Responsables

| Parte | Integrante(s) | Estado |
|---|---|---|
| Plan de pruebas final, tolerancia a fallos | Mina Guacho Andrea Rosario · Olvera Suarez Jefferson Lenin (V2 §12.1) | 🔍 Implementado e integrado (con la autoría de Jefferson). Verificación en ejecución: Mina y Olvera (issues) |
| Diseño detallado actualizado | Grupo D (preparado por Gutiérrez Muñoz Alan Daniel) | 🔍 Revisión: Alvarado Vargas Jostin Paul |
| Artículo de investigación | Grupo D | 📝 Borrador. Revisión y aprobación: Tenegusñay Tiban Belinda Elizabeth |
| Bitácora BIT_05 | Requelme Quinto Jostin Jair | 🔍 Completar los datos de la reunión y las firmas |

### Archivos de esta entrega

- [`Plan_de_Pruebas_GrupoD_Final.pdf`](Plan_de_Pruebas_GrupoD_Final.pdf) · [`.docx`](Plan_de_Pruebas_GrupoD_Final.docx)
- [`Diseno_Detallado_GrupoD_Actualizado.pdf`](Diseno_Detallado_GrupoD_Actualizado.pdf) · [`.docx`](Diseno_Detallado_GrupoD_Actualizado.docx)
- [`Articulo_Investigacion_GrupoD.pdf`](Articulo_Investigacion_GrupoD.pdf) · [`.docx`](Articulo_Investigacion_GrupoD.docx) (borrador)
- [`Tolerancia_a_Fallos.md`](Tolerancia_a_Fallos.md)
- [`/bitacoras/BIT_05_GRUPO-D_03122026`](../../bitacoras/BIT_05_GRUPO-D_03122026.pdf) y [`BIT_06_GRUPO-D_25112026`](../../bitacoras/BIT_06_GRUPO-D_25112026.pdf)
