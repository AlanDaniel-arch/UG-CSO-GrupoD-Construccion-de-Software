# Notas para el equipo — Grupo D

**Léelo antes de tocar el repositorio.** Última actualización: 05/12/2026, preparado por el administrador del repositorio (`@AlanDaniel-arch`).

## 1. Qué cambió el 03/12 y el 05/12/2026

- **03/12:** se preparó todo lo que faltaba para cerrar la Unidad 1, en 8 Pull Requests encadenados.
- **05/12:** por decisión del grupo, esos PR **se unieron sin revisión previa** (#5 a #12), por la fecha de cierre; la revisión se hace **después**, en el issue de verificación de cada uno. Además se construyó la **aplicación web ASP.NET Core MVC** y se completaron los RF que faltaban (PR #35 a #38). El avance según la Tabla 32 queda en **100 %**.

El detalle completo (antes, después, evidencias y pendientes) está en [`docs/informe/INFORME_FINAL_GrupoD.md`](docs/informe/INFORME_FINAL_GrupoD.md).

| Antes (25/11) | Ahora (05/12) |
|---|---|
| El código C# nunca se había compilado | Compila sin errores ni advertencias, con documentación XML obligatoria |
| Sin aplicación web en C# | **Aplicación ASP.NET Core MVC** con inicio de sesión, roles en el servidor, M1–M4, PDF, QR y panel |
| RF-06 a RF-10, RF-18, RF-23 y RF-24 sin hacer en C# | **24 de 24 RF** implementados y probados |
| Sin excepciones propias ni inicio de sesión en C# | `AuthService` con las 3 excepciones del foro, bloqueo tras 3 intentos y PBKDF2 |
| Sin tolerancia a fallos en C# | Reintentos con espera exponencial, tiempo límite, rollback, captura por niveles y log |
| La rama de Jefferson no estaba unida | Integrada con su autoría (cherry-pick y coautoría) |
| M3, equipos y soporte no existían en C# | Implementados en datos y servicios, con pruebas |
| Sin pruebas en C# | 226 pruebas (150 unitarias, 50 web y 26 de integración contra MySQL), cobertura de 81,5 %; recorrido de la web con cada rol y 31 capturas |
| 5 `catch` vacíos y XSS en el prototipo | 0 `catch` vacíos, `escaparHtml()`, bloqueo de cuentas; 26 pruebas |
| Sin plan de pruebas en documento, sin diseño actualizado ni artículo | Plan S5 y final S6 (v2.1), diseño v3.1, artículo (borrador), Tolerancia_a_Fallos.md, material para los foros |
| BIT_01, BIT_04, BIT_05 y BIT_07 no existían | Generadas con la plantilla oficial; faltan los datos de las personas |
| Sin CI, sin plantillas de PR, con datos personales en el código | Ver el PR de «repositorio profesional» |

## 2. Qué tiene que hacer cada uno

Cada integrante tiene un **issue de verificación** con su checklist y fecha límite **13/12/2026**: [`docs/informe/VERIFICACION_DEL_EQUIPO.md`](docs/informe/VERIFICACION_DEL_EQUIPO.md). La evidencia se sube **desde tu propia cuenta**: un commit en `evidencias/verificacion/<apellido>/`, o un comentario o aprobación en el PR. Así tu aporte queda en el historial.

Partes que **solo pueden hacer las personas** (nadie puede hacerlas por ti):

- **Foros S5 y S6:** publicar en el aula y comentar a 2 grupos o compañeros. El material está listo en las carpetas de cada foro.
- **Bitácoras:** fecha real, horas, lugar, asistencia y firmas (Requelme).
- **Plantilla oficial del plan de pruebas:** descargarla del aula y subirla a `plantillas/` (Martínez).
- **Artículo de investigación:** es un **borrador**. Hay que revisarlo, corregirlo y hacerlo propio antes de entregarlo (Tenegusñay).
- **Control de cambios:** aprobar CC-01 a CC-17 en reunión (acta en BIT_07). Los issues CC-01 a CC-12 ya están cerrados con su PR, pero la aprobación sigue pendiente.
- **Probar la web con tu rol:** cada issue de verificación dice qué revisar (sección E del README).
- **Tareas individuales y foros individuales:** cada uno las entrega en el aula y lo confirma en su issue.

## 3. Dónde está cada cosa

- `README.md`: cómo abrir y ejecutar (prototipo, base de datos, C#, pruebas) y la estructura.
- `proyecto/SistemaGestionISP.sln`: solución con la web, la consola y las pruebas.
- `proyecto/src/SistemaGestionISP.Web/`: la aplicación web (`dotnet run --project proyecto/src/SistemaGestionISP.Web --launch-profile http`).
- `proyecto/src/README.md`: mapa del código y qué RF cubre cada clase.
- `proyecto/database/`: script único y repetible, con CC-01 aplicado.
- `proyecto/tests/`: pruebas del prototipo, proyecto xUnit y plan de los 27 casos funcionales.
- `evidencias/`: salidas reales de compilación, pruebas, tolerancia a fallos, módulos y la web (`evidencias/web/`, con capturas).
- `docs/informe/`: estado inicial (foto del «antes»), informe final y verificación del equipo.
- `docs/herramientas/`: generadores de los documentos Word. Si cambias un número, **regenera** el documento en lugar de editar el Word a mano.
- `unidad-1/semana-0N_*/README.md`: qué pide cada actividad, quién la hace y su estado.

## 4. Advertencias

1. **Revisa lo que ya se unió.** Los PR #5 a #12 y #35 a #38 se unieron sin revisión previa por decisión del grupo: tu revisión va en tu issue de verificación. Si encuentras un problema, abre un issue o un PR con la corrección.
2. **La contraseña de MySQL nunca va en el código.** Usa la variable `ISP_DB_CONNECTION`; para las pruebas de integración, `ISP_DB_CONNECTION_PRUEBAS`.
3. **El script SQL es repetible y borra la base** `isp_gestion_db` cada vez que se ejecuta. Las pruebas usan otra base (`isp_gestion_test`).
4. **La aplicación ASP.NET Core MVC ya existe** (CC-11): es la presentación principal. La consola de verificación se conserva para probar las capas de negocio y datos.
5. **Los datos personales que se subieron antes** (teléfono y correo de una integrante) se reemplazan por datos genéricos en el PR de repositorio profesional, pero **siguen en el historial de Git**. Reescribir el historial no está permitido; si se quieren borrar del todo, hay que decidirlo en grupo.

## 5. Cómo trabajar a partir de ahora

1. `git pull origin main` antes de empezar.
2. Rama: `tunombre/tarea` (ej. `marcos/plantilla-plan-pruebas`).
3. Comenta tu código (propósito de cada archivo y de cada método público, documento maestro §7.1) y no dejes `catch` vacíos.
4. Antes de abrir el PR: `node --test proyecto/tests/prototipo.test.cjs` y `dotnet test proyecto/SistemaGestionISP.sln`. Si cambias la web, pruébala con `dotnet run` y con tu rol.
5. Actualiza el README de la semana (checklist y estado) en el mismo PR.
6. Al cerrar una entrega: tag y una bitácora nueva con la tabla de avance y su cálculo.
