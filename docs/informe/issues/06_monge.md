Verificación humana del cierre de la Unidad 1 · **fecha límite: 13/12/2026** (cierre interno: 15/12/2026).
Contexto completo: `docs/informe/VERIFICACION_DEL_EQUIPO.md`.

@esthermonge1515-beep

- [ ] `node --test proyecto/tests/` → 26 aprobadas. Captura.
- [ ] Ejecutar los **27 casos funcionales** de [`plan_de_pruebas.md`](https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software/blob/main/proyecto/tests/plan_de_pruebas.md) en **Chrome y Edge**.
- [ ] Confirmar que el escape de HTML no rompió ninguna vista: crear un cliente con el nombre `<b>Prueba</b>`; debe mostrarse como texto, no en negrita.
- [ ] Confirmar que ya **no aparecen datos personales** en el módulo de soporte (contacto genérico).
- [ ] Llenar la columna «Edge» del plan de pruebas final. Si hace falta, ajustar `generar_plan_pruebas.py` con los resultados y regenerar.
- [ ] Confirmar las tareas individuales y los foros.
- **Evidencia:** `evidencias/verificacion/monge/` (capturas por módulo y navegador).

Sube la evidencia **desde tu propia cuenta** (commit en `evidencias/verificacion/<apellido>/` o comentario/aprobación en el PR) y marca aquí cada casilla. Si algo falla, coméntalo en este issue.
