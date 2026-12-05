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

### Actualización 05/12/2026 (después de unir los PR y reescribir el historial)

- [ ] **Volví a clonar el repositorio** ([NOTAS, sección 0](https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software/blob/main/NOTAS_PARA_EL_EQUIPO.md#0-vuelve-a-clonar-el-repositorio-obligatorio)) y no subiré nada desde una copia anterior al 05/12/2026.
- Los PR del cierre (#5 a #12) y de la web (#35 a #39) **ya se unieron sin revisión previa** por decisión del grupo. Las casillas de «revisar y aprobar el PR» se cumplen dejando tu revisión como **comentario en este issue** (o en el PR cerrado).
- [ ] **Recorrer la web con cada rol, en Chrome y en Edge (RNF-11):** Gerente (solo consulta; al abrir `/Clientes/Crear` debe ver «Acceso denegado»), Secretario (registrar y buscar un cliente; editar su contrato), Cajero (emitir una factura, registrar el pago y **exportar el PDF**), Técnico (crear un plan, registrar un equipo, avanzar una solicitud) y Administrador (panel y desbloqueo). Captura por rol y navegador; anota cualquier diferencia entre Chrome y Edge.
- [ ] Abrir «Contacto» y escanear el **QR** con el teléfono: debe abrir WhatsApp con el mensaje predefinido (número genérico de demostración).
