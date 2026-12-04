## Qué cambia
- **`docs/informe/INFORME_FINAL_GrupoD.md`** (+ `.docx` y `.pdf`):
  - resumen antes/después;
  - lo hecho por fase, con ramas y commits;
  - mejoras de calidad, seguridad, pruebas y documentación;
  - mapa de entregables;
  - **matriz de cumplimiento docente**;
  - pendientes con responsable;
  - decisiones técnicas con su bibliografía;
  - riesgos;
  - **comandos de los tags y pasos para proteger `main`**.
- **`docs/informe/VERIFICACION_DEL_EQUIPO.md`:** checklist de cada uno de los 10 integrantes, la evidencia que debe subir desde su propia cuenta, fecha límite 13/12/2026 y tabla resumen.
- **`docs/informe/issues/`:** el cuerpo del issue de cada integrante.
- **`docs/informe/pull_requests/`:** las descripciones de los 8 PR, **`crear_prs_e_issues.ps1`** y `proteccion_main.json`.

## Por qué
Fases 8 y 9 del cierre de la U1: dejar documentado qué había, qué se hizo, qué hay ahora y por qué cada entregable cumple; y repartir la verificación humana entre los 10 integrantes.

## Cómo se probó
- `docs/herramientas/verificar_repositorio.py` sobre la rama completa: 0 enlaces rotos (incluidas las anclas), 0 `.docx` sin `.pdf`, 0 `catch` vacíos, 0 secretos reales y 0 datos personales (`evidencias/verificacion-final/04_verificacion_final.txt`).
- El informe en `.docx` y `.pdf` se genera con `docs/herramientas/generar_informe.py`.

## Pendiente fuera del repositorio
Ejecutar `crear_prs_e_issues.ps1` (con `gh auth login`), proteger `main` y crear los tags tras unir los PR (§9 del informe).

Base: `alan/ci-y-plantillas`.
