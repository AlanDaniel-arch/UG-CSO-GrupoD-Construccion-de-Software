Verificación humana del cierre de la Unidad 1 · **fecha límite: 13/12/2026** (cierre interno: 15/12/2026).
Contexto completo: `docs/informe/VERIFICACION_DEL_EQUIPO.md`.

@andreathv2

- [ ] En la **consola** (opción 6): usuario inexistente, contraseña incorrecta (quedan 2 y luego 1 intentos, en el log `logs/`) y bloqueo al 3.er intento.
- [ ] En el **prototipo** (`index.html`): los mismos 3 casos, y que «Restaurar» (Administrador) desbloquea.
- [ ] **Detener MySQL** y repetir la opción 6: deben aparecer 3 reintentos, el mensaje `[SIN CONEXIÓN]` y la consola sigue abierta.
- [ ] Contrastar lo observado con [`Tolerancia_a_Fallos.md`](https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software/blob/main/unidad-1/semana-06_T1_entrega-parcial/Tolerancia_a_Fallos.md).
- [ ] Publicar [`Codigo_Foro_Excepciones.md`](https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software/blob/main/unidad-1/semana-06_foro_tolerancia-a-fallos/Codigo_Foro_Excepciones.md) en el **foro S6** con el título «GRUPO D: ISP Manager — Sistema de Gestión de Clientes, Planes y Facturación para ISP» y **comentar a 2 compañeros**.
- [ ] Confirmar las tareas individuales y los foros.
- **Evidencia:** `evidencias/verificacion/mina/` (capturas de consola, prototipo y foro) y comentario en el PR de tolerancia a fallos.

Sube la evidencia **desde tu propia cuenta** (commit en `evidencias/verificacion/<apellido>/` o comentario/aprobación en el PR) y marca aquí cada casilla. Si algo falla, coméntalo en este issue.
