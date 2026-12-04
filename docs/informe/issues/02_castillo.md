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
