# Verificacion desde un clon limpio siguiendo el README paso a paso (03/12/2026 20:16)
# Rama alan/ci-y-plantillas, commit 9291b8d

== Paso 4 (B): base de datos
codigo de salida=0
tablas en isp_gestion_db: 10
== Paso 5-6 (C): ISP_DB_CONNECTION + dotnet build
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:08.44
== Paso 7: dotnet run, iniciar sesion (admin) y consultar M1, M3, M4
[OK] Bienvenido, Administrador del Sistema (Administrador).
0924815201 | Carlos Mendoza Vera | CTR-2026-001 | Fibra Plus 250 | Activo
0918743310 | María Fernanda Paredes | CTR-2026-002 | Fibra Pro PyME 500 | Activo
0951209844 | Luis Eduardo Zambrano | CTR-2026-003 | Fibra Hogar 100 | Suspendido
ID: 3 | FAC-2026-103 | Luis Eduardo Zambrano | CTR-2026-003 | emisión 2026-10-20 | vence 2026-11-05 | $25,00 | Vencida
ID: 1 | FAC-2026-101 | Carlos Mendoza Vera | CTR-2026-001 | emisión 2026-11-01 | vence 2026-11-15 | $35,00 | Pagada
ID: 2 | FAC-2026-102 | María Fernanda Paredes | CTR-2026-002 | emisión 2026-11-05 | vence 2026-11-28 | $58,00 | Vencida
ID: 1 | SOP-001 | María Fernanda Paredes | 2026-11-23 | En proceso | Intermitencia en la señal Wi-Fi durante horas pico.
ID: 2 | SOP-002 | Luis Eduardo Zambrano | 2026-11-24 | Abierto | Solicitud de reconexión tras consulta de saldo pendiente.
codigo de salida=0
== Paso 8 (D): node --test
ℹ tests 26
ℹ pass 26
ℹ fail 0
== Paso 8: dotnet test unitarias (sin MySQL)

Passed!  - Failed:     0, Passed:   112, Skipped:     0, Total:   112, Duration: 6 s - SistemaGestionISP.Tests.dll (net8.0)
== Paso 9: dotnet test completo con ISP_DB_CONNECTION_PRUEBAS

Passed!  - Failed:     0, Passed:   126, Skipped:     0, Total:   126, Duration: 6 s - SistemaGestionISP.Tests.dll (net8.0)
== Verificacion automatica (docs/herramientas/verificar_repositorio.py)
1. Enlaces relativos revisados: 207 · rotos: 9
   ✗ NOTAS_PARA_EL_EQUIPO.md → docs/informe/INFORME_FINAL_GrupoD.md (no existe)
   ✗ NOTAS_PARA_EL_EQUIPO.md → docs/informe/VERIFICACION_DEL_EQUIPO.md (no existe)
   ✗ README.md → docs/informe/VERIFICACION_DEL_EQUIPO.md (no existe)
   ✗ unidad-1\semana-02_T2_alcance-del-proyecto\README.md → ../../docs/informe/INFORME_FINAL_GrupoD.md (no existe)
   ✗ unidad-1\semana-03_T1_avance-1\README.md → ../../docs/informe/INFORME_FINAL_GrupoD.md (no existe)
   ✗ unidad-1\semana-04_T1_avance-2\README.md → ../../docs/informe/INFORME_FINAL_GrupoD.md (no existe)
   ✗ unidad-1\semana-05_T1_avance-3-plan-de-pruebas\README.md → ../../docs/informe/INFORME_FINAL_GrupoD.md (no existe)
   ✗ unidad-1\semana-06_T1_entrega-parcial\README.md → ../../docs/informe/INFORME_FINAL_GrupoD.md (no existe)
   ✗ docs\informe\00_estado_inicial.md → INFORME_FINAL_GrupoD.md (no existe)
2. Documentos .docx sin .pdf: 0
3. Bloques catch vacíos (C# y JS): 0
4. Coincidencias de 'pwd=|password': 26 · marcadores de ejemplo: 23 · a revisar: 3
   ✗ docs/herramientas/verificar_repositorio.py:9:  4. posibles secretos (pwd=, password) — cada coincidencia se clasifica como marcador de posición
   ✗ docs/herramientas/verificar_repositorio.py:90:    salida = subprocess.run(["git", "grep", "-n", "-I", "-i", "-E", "pwd=|password"], cwd=RAIZ,
   ✗ docs/herramientas/verificar_repositorio.py:117:    print(f"4. Coincidencias de 'pwd=|password': {len(reales) + len(permitidos)} · marcadores de ejempl
5. Datos personales conocidos en archivos versionados: 0
RESULTADO: CON HALLAZGOS

# Nota: los 9 enlaces rotos apuntan a docs/informe/INFORME_FINAL_GrupoD.md y VERIFICACION_DEL_EQUIPO.md,
# que se agregan en el PR siguiente (alan/informe-final). La verificacion se repite alli (04_verificacion_final.txt).
# Los 3 avisos de secretos eran el propio script verificador (patron de busqueda); ya se excluye.
