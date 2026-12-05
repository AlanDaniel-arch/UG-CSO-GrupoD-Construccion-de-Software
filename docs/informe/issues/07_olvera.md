Verificación humana del cierre de la Unidad 1 · **fecha límite: 13/12/2026** (cierre interno: 15/12/2026).
Contexto completo: `docs/informe/VERIFICACION_DEL_EQUIPO.md`.

@jeydevs

- [ ] Clon limpio en otra máquina: `dotnet build` y `dotnet test` (unitarias, y de integración si tiene MySQL).
- [ ] Confirmar que la integración conserva su lógica:
  - `PoliticaReintentos`: 3 intentos, 0,5 s → 1 s, errores transitorios;
  - `ValidadorCliente`: módulo 10;
  - la cadena de `catch` por niveles.
- [ ] Confirmar que su **autoría** aparece en el historial: `git log --author=JeyDevs` (3 commits) y `Co-authored-by` en 3 commits más.
- [ ] Revisar `BIT_06` y la nota de [`bitacoras/README.md`](https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software/blob/main/bitacoras/README.md) sobre el «59 %».
- [ ] Revisar y **aprobar** el PR de tolerancia a fallos (`alan/u1-s6-tolerancia-fallos-integrada`).
- [ ] Confirmar las tareas individuales y los foros.
- **Evidencia:** aprobación del PR y capturas en `evidencias/verificacion/olvera/`.

Sube la evidencia **desde tu propia cuenta** (commit en `evidencias/verificacion/<apellido>/` o comentario/aprobación en el PR) y marca aquí cada casilla. Si algo falla, coméntalo en este issue.

### Actualización 05/12/2026 (después de unir los PR y reescribir el historial)

- [ ] **Volví a clonar el repositorio** ([NOTAS, sección 0](https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software/blob/main/NOTAS_PARA_EL_EQUIPO.md#0-vuelve-a-clonar-el-repositorio-obligatorio)) y no subiré nada desde una copia anterior al 05/12/2026.
- Los PR del cierre (#5 a #12) y de la web (#35 a #39) **ya se unieron sin revisión previa** por decisión del grupo. Las casillas de «revisar y aprobar el PR» se cumplen dejando tu revisión como **comentario en este issue** (o en el PR cerrado).
- [ ] **Compilar la web en tu máquina (máquina 2):** `dotnet build proyecto/SistemaGestionISP.sln` → 0 errores; `dotnet test proyecto/SistemaGestionISP.sln --filter "Categoria!=Integracion"` → **200** aprobadas. Captura de ambos.
- [ ] Ejecutar la web (`dotnet run --project proyecto/src/SistemaGestionISP.Web --launch-profile http`), ingresar con dos roles y comprobar que tu política de reintentos funciona también en la web (MySQL detenido → 503 y 3 intentos en el log). Anota tu sistema operativo y `dotnet --version`.
- [ ] Tu rama `jefferson/u1-s6-tolerancia-fallos` se reescribió (los datos personales también estaban en su historial; tu autoría se conserva). No la recuperes desde tu copia vieja.
