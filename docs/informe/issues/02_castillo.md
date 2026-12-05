Verificación humana del cierre de la Unidad 1 · **fecha límite: 13/12/2026** (cierre interno: 15/12/2026).
Contexto completo: `docs/informe/VERIFICACION_DEL_EQUIPO.md`.

@aa1218-a

- [ ] Clon limpio: `git clone …` y `git checkout alan/informe-final` (o `main` una vez unidos los PR).
- [ ] `dotnet build proyecto/SistemaGestionISP.sln` → 0 errores. Captura.
- [ ] `dotnet test proyecto/SistemaGestionISP.sln --filter "Categoria!=Integracion"` → 112 aprobadas. Captura.
- [ ] Crear la base con `proyecto/database/base_datos_isp.sql`, definir `ISP_DB_CONNECTION` y ejecutar `dotnet run --project proyecto/src/SistemaGestionISP`.
- [ ] En la opción 6, probar los 3 casos del foro: `noexiste/x`, `cajero` con 3 claves malas (la 3.ª bloquea), `cajero/cajero123` sigue bloqueada. Captura de cada uno.
- [ ] Revisar el PR de compilación (`alan/compilacion-csharp`): él escribió el código base.
- [ ] Confirmar las tareas individuales y los foros.
- **Evidencia:** `evidencias/verificacion/castillo/` (capturas) y aprobación del PR de compilación.

Sube la evidencia **desde tu propia cuenta** (commit en `evidencias/verificacion/<apellido>/` o comentario/aprobación en el PR) y marca aquí cada casilla. Si algo falla, coméntalo en este issue.

### Actualización 05/12/2026 (después de unir los PR y reescribir el historial)

- [ ] **Volví a clonar el repositorio** ([NOTAS, sección 0](https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software/blob/main/NOTAS_PARA_EL_EQUIPO.md#0-vuelve-a-clonar-el-repositorio-obligatorio)) y no subiré nada desde una copia anterior al 05/12/2026.
- Los PR del cierre (#5 a #12) y de la web (#35 a #39) **ya se unieron sin revisión previa** por decisión del grupo. Las casillas de «revisar y aprobar el PR» se cumplen dejando tu revisión como **comentario en este issue** (o en el PR cerrado).
- [ ] **Compilar la web en tu máquina (máquina 1):** `dotnet build proyecto/SistemaGestionISP.sln` → 0 errores; `dotnet test proyecto/SistemaGestionISP.sln --filter "Categoria!=Integracion"` → **200** aprobadas. Captura de ambos.
- [ ] Con la base creada y `ISP_DB_CONNECTION` definida: `dotnet run --project proyecto/src/SistemaGestionISP.Web --launch-profile http`, abrir http://localhost:5213 e ingresar con dos roles distintos. Captura del panel de cada uno (README, sección E). Anota tu sistema operativo y la versión de `dotnet --version`.
