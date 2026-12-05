## Qué cambia
- **`proyecto/tests/SistemaGestionISP.Tests`** (xUnit 2.5 + coverlet), incluido en `SistemaGestionISP.sln`:
  - **90 unitarias** con dobles en memoria de `IUsuarioRepositorio` e `IClienteRepositorio`:
    - autenticación: los 3 casos del foro, el bloqueo, el reinicio del contador, el desbloqueo y la cuenta inactiva;
    - PBKDF2: incluye una prueba que verifica los 5 hashes del script SQL;
    - validación de cédula/RUC y de los campos del cliente;
    - `ClienteServicio`;
    - **reintentos** con espera inyectable, sin dormir, y una conexión real a un puerto cerrado;
    - permisos de la Tabla 10, RN-07, el log y la jerarquía de excepciones.
  - **8 de integración** (`[Trait("Categoria","Integracion")]`) contra MySQL, sobre la base **`isp_gestion_test`** creada con el script oficial (nunca tocan `isp_gestion_db`): transacción y **rollback**, RN-01, RN-07 y bloqueo persistente. Sin `ISP_DB_CONNECTION_PRUEBAS` se informan como **omitidas**.
- **Plan de pruebas en Word/PDF:**
  - `unidad-1/semana-05_…/Plan_de_Pruebas_GrupoD` (v1.0, S5);
  - `unidad-1/semana-06_…/Plan_de_Pruebas_GrupoD_Final` (v2.0, con cobertura e incidencias).

  Usan la estructura IEEE 829 / ISO/IEC/IEEE 29119-3, **marcada como provisional** porque la plantilla del docente no está en `plantillas/`: bloqueo asignado a @MarckT17. Incluyen los 27 casos funcionales, 30 casos C#, 3 de tolerancia y la matriz RF → casos. Los requerimientos sin caso formal se dejan visibles. Los resultados se **leen de las evidencias**, no se escriben a mano.
- **`Casos_de_Prueba_Foro.md`:** 6 casos (AUTH ×3, CLI ×2, FAC) listos para el foro S5.
- **Generadores en `docs/herramientas/`:** carátula común, APA 7, conversión a PDF con Word y resumen del TRX.
- `plan de pruebas.md` → **`plan_de_pruebas.md`**, con los enlaces corregidos.

## Por qué
U1·S5 Avance 3 (plan de pruebas), foro S5 (mínimo 5 casos) y U1·S6 (adjuntar el plan de pruebas); V2 §8 y RNF-09 (las pruebas se ejecutan con un solo comando).

## Cómo se probó (`evidencias/pruebas/`)
- `01`: `dotnet test` completo → **98/98** (90 + 8 de integración contra MySQL 8.0.44).
- `02`: solo unitarias, sin MySQL (como en CI) → **90/90**.
- `03`: `node --test proyecto/tests/` → **26/26**.
- `04`: cobertura con coverlet + ReportGenerator → **65,9 % de líneas** en total. Servicios y repositorios ≥ 93 %; la consola interactiva está al 0 % y se verifica con las evidencias de consola.
- `05`: resultado de cada prueba en CSV, extraído del TRX sin datos del equipo.

## Revisión sugerida
- @luisalberto95xx: comprobar que las cifras del plan coinciden con las evidencias.
- @MarckT17: plantilla oficial.

Base: `alan/u1-s6-tolerancia-fallos-integrada`.
