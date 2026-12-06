# U1 · Semana 6 · Tarea 1 (GRUPAL)
## ENTREGA PROYECTO PARCIAL con PLAN DE PRUEBAS y TOLERANCIA A FALLOS

| | |
|---|---|
| Cierre en el aula virtual | jueves 17 de diciembre de 2026, 05:09 (cierre interno: 15/12/2026) |
| Tiempo estimado | 7 horas por integrante |
| Estado | 🔍 Material completo y unido en `main` (05/12/2026), con la aplicación web y los 24 RF; en revisión |
| Tag de la entrega | `U1-S06-entrega-parcial` (ver el [informe de cumplimiento](../../docs/informe/INFORME_FINAL_GrupoD.md), §9.7) |

### Qué pide la actividad (lista de control)

- [x] **PLAN DE PRUEBAS** del proyecto, versión final del parcial (v2.1, con la web) con resultados reales → [`Plan_de_Pruebas_GrupoD_Final.pdf`](Plan_de_Pruebas_GrupoD_Final.pdf) · [`.docx`](Plan_de_Pruebas_GrupoD_Final.docx). Estructura IEEE 829.
- [x] **DOCUMENTO DE DISEÑO DETALLADO (ACTUALIZADO)**, versión 3.1, con control de cambios CC-01 a CC-17 y capítulo 15 (arquitectura web, rutas y roles, tolerancia a fallos, pruebas y avance) → [`Diseno_Detallado_GrupoD_Actualizado.pdf`](Diseno_Detallado_GrupoD_Actualizado.pdf) · [`.docx`](Diseno_Detallado_GrupoD_Actualizado.docx)
- [x] **TOLERANCIA A FALLOS** implementada (9 técnicas en la consola y la capa de negocio, más su versión en la web) y documentada (técnica, falla que controla, clase y método, activación, prueba) → [`Tolerancia_a_Fallos.md`](Tolerancia_a_Fallos.md)
- [x] **Artículo de investigación** → [`Articulo_Investigacion_GrupoD.pdf`](Articulo_Investigacion_GrupoD.pdf) · [`.docx`](Articulo_Investigacion_GrupoD.docx). (en revisión)
- [x] Porcentaje de avance en la bitácora, con el criterio de la Tabla 32 y su cálculo → [`BIT_05_GRUPO-D_03122026`](../../bitacoras/BIT_05_GRUPO-D_03122026.pdf) (80,6 %, 03/12) y [`BIT_07_GRUPO-D_05122026`](../../bitacoras/BIT_07_GRUPO-D_05122026.pdf) (**100 %**, 05/12).
- [x] Código fuente **comentado**, en [`/proyecto/src`](../../proyecto/src): cabecera de propósito en cada archivo y documentación XML obligatoria (0 advertencias).
- [x] Instrucciones para abrir el proyecto en el IDE → [README principal](../../README.md#cómo-abrir-y-ejecutar-el-proyecto)
- [x] Bitácora con los módulos implementados y su **porcentaje de avance** → [`/bitacoras`](../../bitacoras)

### Evidencias de ejecución

- [`evidencias/tolerancia-fallos/`](../../evidencias/tolerancia-fallos/):
  - consola con los 3 casos de inicio de sesión;
  - MySQL detenido (reintentos y mensaje);
  - rollback y RN-07 verificados en la base.
- [`evidencias/pruebas/`](../../evidencias/pruebas/): `dotnet test` 126/126, `node --test` 26/26 y cobertura de 69,3 % (03/12/2026).
- [`evidencias/web/`](../../evidencias/web/): `dotnet test` **226/226** y cobertura de **81,5 %** (05/12/2026); recorrido de la aplicación web con los 5 roles (31 capturas); MySQL detenido → página 503; RNF-12 medido.
- [`evidencias/modulos/`](../../evidencias/modulos/): M2, M3 y M4 en la consola con permisos por rol.

### Responsables

| Parte | Integrante(s) |
|---|---|
| Plan de pruebas final, tolerancia a fallos | Mina Guacho Andrea Rosario · Olvera Suarez Jefferson Lenin (V2 §12.1) |
| Diseño detallado actualizado | Grupo D (preparado por Gutiérrez Muñoz Alan Daniel; revisión: Alvarado Vargas Jostin Paul) |
| Artículo de investigación | Grupo D (revisión: Tenegusñay Tiban Belinda Elizabeth) |
| Aplicación web ASP.NET Core MVC | Grupo D (preparada por Gutiérrez Muñoz Alan Daniel) |
| Bitácoras BIT_05 y BIT_07 | Requelme Quinto Jostin Jair |

### Archivos de esta entrega

- [`Plan_de_Pruebas_GrupoD_Final.pdf`](Plan_de_Pruebas_GrupoD_Final.pdf) · [`.docx`](Plan_de_Pruebas_GrupoD_Final.docx)
- [`Diseno_Detallado_GrupoD_Actualizado.pdf`](Diseno_Detallado_GrupoD_Actualizado.pdf) · [`.docx`](Diseno_Detallado_GrupoD_Actualizado.docx)
- [`Articulo_Investigacion_GrupoD.pdf`](Articulo_Investigacion_GrupoD.pdf) · [`.docx`](Articulo_Investigacion_GrupoD.docx) (en revisión)
- [`Tolerancia_a_Fallos.md`](Tolerancia_a_Fallos.md)
- [`/bitacoras/BIT_05_GRUPO-D_03122026`](../../bitacoras/BIT_05_GRUPO-D_03122026.pdf), [`BIT_06_GRUPO-D_25112026`](../../bitacoras/BIT_06_GRUPO-D_25112026.pdf) y [`BIT_07_GRUPO-D_05122026`](../../bitacoras/BIT_07_GRUPO-D_05122026.pdf)
