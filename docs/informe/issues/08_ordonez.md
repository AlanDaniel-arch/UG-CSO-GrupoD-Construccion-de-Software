Verificación humana del cierre de la Unidad 1 · **fecha límite: 13/12/2026** (cierre interno: 15/12/2026).
Contexto completo: `docs/informe/VERIFICACION_DEL_EQUIPO.md`.

@luisalberto95xx

- [ ] Ejecutar `dotnet test proyecto/SistemaGestionISP.sln --collect:"XPlat Code Coverage"` y `node --test proyecto/tests/`.
- [ ] Generar capturas para `evidencias/pruebas/`.
- [ ] Comprobar que los números del **plan de pruebas final**, del **artículo**, de la **BIT_05** y del **informe** coinciden con lo ejecutado: 126 C# (112 + 14), 26 JS y 69,3 % de cobertura.
- [ ] Comprobar que la **matriz RF → casos** está completa y que los RF sin caso están marcados como pendientes.
- [ ] Confirmar las tareas individuales y los foros.
- **Evidencia:** `evidencias/verificacion/ordonez/` y aprobación del PR del plan de pruebas (`alan/u1-s5-plan-de-pruebas`).

Sube la evidencia **desde tu propia cuenta** (commit en `evidencias/verificacion/<apellido>/` o comentario/aprobación en el PR) y marca aquí cada casilla. Si algo falla, coméntalo en este issue.
