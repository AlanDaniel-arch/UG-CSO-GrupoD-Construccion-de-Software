# 00 · Estado inicial del repositorio («ANTES»)

> **Foto fija.** Este archivo describe el repositorio tal como estaba el **03/12/2026**, antes del trabajo de cierre de la Unidad 1. **No se edita después.** Los cambios posteriores se documentan en [`INFORME_FINAL_GrupoD.md`](INFORME_FINAL_GrupoD.md).
>
> Rama `main` en el commit **`7e6a9f4`** (25/11/2026 22:58, «Alinear todo el repositorio con el documento maestro V2»). Salidas crudas en [`evidencias/inicial/`](../../evidencias/inicial/).

## 1. Árbol de archivos

`main` tenía 57 archivos versionados (lista completa en [`arbol_archivos_main.txt`](../../evidencias/inicial/arbol_archivos_main.txt)):

```
.gitignore · README.md · NOTAS_PARA_EL_EQUIPO.md
bitacoras/        BIT_02_GRUPO-D_25112026 (.docx/.pdf) · BIT_03_GRUPO-D_25112026 (.docx/.pdf) · README.md
plantillas/       FRPB-CSO-PLANTILLA-BITACORA.doc
proyecto/
  database/       base_datos_isp.sql · README.md · cambios/CC-01_bloqueo_cuentas.sql (pendiente)
  src/            README.md
    prototipo-web/  index.html · js/app.js · js/auth.js · js/forms.js
    SistemaGestionISP/  Program.cs · SistemaGestionISP.csproj
                        Data/ (IConexionBD, ConexionBD, AyudanteSql)
                        Models/ (Cliente, ClienteResumen, Contrato, PlanInternet, ServicioResumen,
                                 EstadoContrato, EstadoPlan, EstadoServicio)
                        Repositories/ (I/Cliente, I/Plan, I/Servicio …RepositorioMySql)
  tests/          prototipo.test.cjs · plan de pruebas.md · README.md
unidad-1/
  semana-02_T2_alcance-del-proyecto/   README.md · SISTEMA_DE_GESTION_ISP.docx (sin .pdf)
  semana-03_T1_avance-1/               README.md · Articulo_Avance1_GrupoD (.docx/.pdf)
  semana-04_T1_avance-2/               README.md · Articulo_Avance2_GrupoD (.docx/.pdf)
                                       Diseno_Detallado_GrupoD_v2 (.docx/.pdf) · Code_Smells_y_Refactorizacion.md
  semana-05_T1_avance-3-plan-de-pruebas/  README.md (solo)
  semana-05_foro_casos-de-prueba/         README.md (solo)
  semana-06_T1_entrega-parcial/           README.md (solo)
  semana-06_foro_tolerancia-a-fallos/     README.md (solo)
unidad-2/  semana-09_…/README.md · semana-10_…/README.md
unidad-3/  README.md
```

## 2. Commits, ramas, tags y Pull Requests

- **14 commits** en total ([`historial_commits.txt`](../../evidencias/inicial/historial_commits.txt)). Aparecen como autores Alan Gutiérrez, Aaron Castillo, Jostin Alvarado (subidas por la web), Esther Monge y Jefferson Olvera (este último solo en su rama).
- **Integrantes sin commits:** Martínez, Mina, Ordoñez, Requelme y Tenegusñay.
- **Ramas remotas** ([`ramas_tags.txt`](../../evidencias/inicial/ramas_tags.txt)):
  - unidas: `aaron/u1-s3-avance-1`, `alan/u1-s4-avance-2`, `refactorizando-js`, `pruebas-prototipo` y `pruebas-forms`;
  - **sin unir:** `jefferson/u1-s6-tolerancia-fallos`, con 5 commits sobre la base `e8a5dd9`, anterior a la reorganización de `ed49b63`/`7e6a9f4`.
- **Tags:** ninguno.
- **Pull Requests:** #1 (Aaron, avance 1), #2 (refactor JS), #3 (pruebas unitarias) y #4 (pruebas de formularios). Los cuatro están unidos. Los commits `ed49b63` y `7e6a9f4` entraron **directo a `main`** sin PR (NOTAS §4.3).
- **Issues:** 0. **`.github/` / CI:** no existe. **Protección de `main`:** no activa.

## 3. Pruebas y compilación

| Verificación | Resultado | Evidencia |
|---|---|---|
| `node --test proyecto/tests/prototipo.test.cjs` (Node 26.13.1) | **16/16 aprobadas**, 0 fallidas | [`node_test.txt`](../../evidencias/inicial/node_test.txt) |
| `dotnet build` (SDK 8.0.428, instalado el 03/12/2026) | **Compila: 0 errores, 0 advertencias** (primera compilación registrada) | [`dotnet_build.txt`](../../evidencias/inicial/dotnet_build.txt) |
| `dotnet run` con la salida redirigida | **Falla al iniciar:** `System.IO.IOException` en `Console.Clear()` (`Program.MostrarMenu`, línea 55). La app no puede ejecutarse en un script ni en CI | [`dotnet_run_menu.txt`](../../evidencias/inicial/dotnet_run_menu.txt) |
| `base_datos_isp.sql` ejecutado dos veces (MySQL 8.0.44) | 1.ª vez: OK, 10 tablas. **2.ª vez: `ERROR 1062 … Duplicate entry 'admin'` (línea 148)**: el script no es repetible | [`sql_script_dos_ejecuciones.txt`](../../evidencias/inicial/sql_script_dos_ejecuciones.txt) |
| Pruebas C# | **No existen** | — |
| `catch` vacíos en el prototipo | **5**: `app.js:82`, `app.js:92`, `auth.js:70`, `auth.js:82`, `auth.js:124` | [`catch_vacios.txt`](../../evidencias/inicial/catch_vacios.txt) |

### Hallazgos técnicos del código

**C#:**
- Bien: capas `Data`/`Models`/`Repositories` con interfaces (`IConexionBD`, `I*Repositorio`) y la conexión tomada de `ISP_DB_CONNECTION`.
- `ConexionBD.cs:16` cae a una cadena fija con `Pwd=root` si falta la variable.
- No hay excepciones propias, autenticación, M3 (facturas y pagos), equipos ni soporte, ni capa `Services`, ni ASP.NET Core MVC.
- Solo se captura `MySqlException`: cualquier otra excepción detiene el programa.
- Los códigos `CTR-AAAA-NNN`/`SRV-NNN` se generan con `LPAD(id,3,'0')`, que **trunca** desde el id 1000 y provoca códigos duplicados.

**Base de datos:**
- `isp_gestion_db` tiene 10 tablas.
- `usuarios.clave_hash = SHA2('<usuario>123',256)`: sin sal, y las contraseñas en claro quedan visibles en el script.
- El cambio CC-01 (`intentos_fallidos`, `bloqueada`) **no está aplicado**.

**Prototipo:**
- 9 asignaciones `innerHTML` en `app.js` y la de `forms.js:22` insertan datos sin escapar (**riesgo XSS**).
- Credenciales de demostración en texto plano en `auth.js:12-23`.
- El login muestra un solo mensaje genérico: no cuenta intentos ni bloquea.

**Datos personales:**
- El correo institucional y el teléfono de una integrante están en `app.js:531-533` (`CONTACTO`) y en `base_datos_isp.sql:153,156`.

**Rama de Jefferson:**
- Aporta:
  - `Exceptions/ISPExceptions.cs` (`ISPException`, `ValidacionException`, `ClienteDuplicadoException`, `RegistroNoEncontradoException`, `BaseDatosNoDisponibleException`);
  - `Data/PoliticaReintentos.cs` (3 intentos, espera exponencial 0,5 s → 1 s, transitorios MySQL 0/1040/1042/1043, `TimeoutException`, `SocketException`);
  - `Services/ValidadorCliente.cs` (cédula con módulo 10).
- Está hecha sobre el esquema antiguo (`isp_gestion`, `GestionISPService`, `Cliente.Cedula/Nombres/Apellidos`). Tiene conflictos con `main` en `ConexionBD.cs`, `Program.cs` y `bitacoras/README.md`, y `GestionISPService.cs` fue borrado en `main`.
- No incluye las 3 excepciones de inicio de sesión que pide el foro S6.

## 4. Inventario de documentos

| Documento | Carátula | Referencias | Problemas detectados |
|---|---|---|---|
| **Diseño Detallado V2** (`semana-04/…_v2.docx` + .pdf de 52 págs.) | Completa: UG, FCMF, carrera, asignatura, paralelo, docente, Grupo D, 10 integrantes, versión 2.0 del 25/11/2026 | 13 en APA 7 (Fowler, Martin, Sommerville, Pressman, normas ISO, etc.) | Rutas desactualizadas: `proyecto/src/index.html.html` (§10.3), `proyecto/src/base_datos_isp..sql` (§6.4, §10.3) y `plan de pruebas.md` (§8). Tabla 15: «xUnit o MSTest (por confirmar)». §10.3 propone `appsettings.json`. Tabla 25: bloqueo y reintentos «por implementar». La Tabla 32 está al 25/11 |
| **Alcance V1** (`semana-02/SISTEMA_DE_GESTION_ISP.docx`) | Parcial: falta «Grupo D» y la etiqueta «Paralelo»; dice «Ing.» en lugar de «Ph.D.» y «Facultad Ciencias…» sin «de» | **Ninguna** | **No tiene .pdf.** Encabezado vacío. Fue sustituido por el V2 (§11.2 del V2) |
| **Artículo Avance 1** (.docx + .pdf de 2 págs.) | Bloque de título (UG, FCMF, carrera, 10 autores, paralelo, docente, ciclo); **sin fecha** | 5. Títulos en *Title Case*, sin cursiva ni sangría francesa ni orden alfabético. Solo Sommerville se cita en el texto | Dice «cuatro roles (Administrador, Gerente, Cajero y Técnico)»: falta el Secretario, porque son 5 |
| **Artículo Avance 2** (.docx + .pdf de 3 págs.) | Igual que el Avance 1, **sin fecha** | Las mismas 5, con los mismos problemas de APA. Pressman, Sommerville y Grupo D no se citan | Dice «app.js de 567 líneas»; hoy tiene 607 |
| **BIT_02** (.docx + .pdf) | No sigue la plantilla: sin logo, sin encabezado ni pie, «Hora inicio/fin» en un solo campo | — | % antiguos (M1 30, M2 25, M3 15, M4 40) reemplazados por BIT_03. Rutas antiguas (`database/isp_gestion.sql`, `Services/`). La columna de firma contiene usuarios de GitHub |
| **BIT_03** (.docx + .pdf) | No sigue la plantilla | — | **Hora «[completar con el horario real]»** y **asistentes «[Otros asistentes: completar]»**. 4 de 5 acciones sin fecha. Tabla de % según la Tabla 32 (70 % / ≈65 %) |
| **BIT_06** (solo en la rama de Jefferson) | **Sí sigue la plantilla** (logo, encabezado, pie «Página X de Y», hora 18:00–19:15) | — | Afirma un «avance global 59 %» pero **no incluye la tabla**. Rutas antiguas (`database/isp_gestion.sql`) |
| **BIT_01** | — | — | **No existe** |
| **Plantilla de bitácora** (`plantillas/…BITACORA.doc`) | — | — | Plantilla oficial: minuta con número; tema, institución, autor, fecha, hora de inicio y fin, lugar, referencias; participantes (nombre, función, firma); aspectos tratados; lista de acciones; anexos. Texto guía con el estilo *InfoBlue* (azul en cursiva). Nombre del archivo: `BIT_NN_GRUPO-X_DDMMAAAA`. **No trae tabla de módulos y %** (la exige el requisito del curso) |
| **Plantilla del plan de pruebas** | — | — | **No está en `plantillas/`** |

Todos los enlaces relativos de los `.md` (74) funcionaban.

## 5. Checklist por actividad (estado al 03/12/2026)

Leyenda: ✅ cumple · 🟡 parcial · ❌ falta · ❔ no verificable desde el repositorio.

### U1 S2 T2 · Alcance (`unidad-1/semana-02_T2_alcance-del-proyecto`)
| Requisito | Estado | Nota |
|---|---|---|
| Documento corregido de diseño detallado | ✅ | V2 en la semana 4 (sustituye al V1) |
| Documento de alcance con los módulos | 🟡 | V1 solo en .docx, sin .pdf; el alcance vigente es V2 §4 |
| Tecnologías (lenguaje, framework, IDE) | ✅ | V2 §6.1, Tabla 15 |
| Requerimientos | ✅ | V2 §5 (24 RF, 12 RNF, 9 RN) |
| Bitácora | ❌ | BIT_01 no existe |
| Código comentado / IDE | 🟡 | IDE en el README; el código C# no tenía cabecera de archivo |

### U1 S3 T1 · Avance 1
| Requisito | Estado | Nota |
|---|---|---|
| Código comentado | 🟡 | El prototipo tiene cabeceras JSDoc; tiene 5 `catch` vacíos |
| Cómo abrir en el IDE | ✅ | README principal |
| Avance del artículo | 🟡 | Existe (.docx/.pdf), con errores de APA y de número de roles |
| Bitácora con % | 🟡 | BIT_02 con % antiguos, corregidos en BIT_03 |

### U1 S4 T1 · Avance 2
| Requisito | Estado | Nota |
|---|---|---|
| Código comentado | 🟡 | C# con XML doc en tipos y métodos, sin cabecera de archivo; nunca se había compilado |
| Documento de diseño detallado | ✅ | V2 (.docx/.pdf) |
| Cómo abrir en el IDE | ✅ | |
| Avance del artículo | 🟡 | Existe; mismos problemas de APA |
| Bitácora con % | 🟡 | BIT_03 sin hora ni asistentes |

### U1 S5 T1 · Avance 3 (plan de pruebas)
| Requisito | Estado | Nota |
|---|---|---|
| PLAN DE PRUEBAS | 🟡 | Solo `proyecto/tests/plan de pruebas.md` (27 casos); no hay documento con la plantilla del docente |
| Código comentado / IDE | 🟡 | Ídem S4 |
| Bitácora con % | ❌ | BIT_04 no existe |
| Pruebas C# | ❌ | No existen |
| Capturas de ejecución | ❌ | No existen |

### U1 S5 Foro · Casos de prueba
| Requisito | Estado | Nota |
|---|---|---|
| Plan con la plantilla provista | ❌ | Plantilla no disponible |
| ≥ 5 casos publicados | ❔ | `Casos_de_Prueba_Foro.md` no existe; la publicación es en el aula |
| Comentar a 2 grupos | ❔ | Solo en el aula |

### U1 S6 T1 · Entrega parcial
| Requisito | Estado | Nota |
|---|---|---|
| Plan de pruebas | ❌ | |
| Diseño detallado ACTUALIZADO | ❌ | Solo V2 |
| Técnica de tolerancia a fallos | 🟡 | Prototipo: recuperación de `loadState`. C#: solo en la rama de Jefferson, sin unir |
| Código comentado / IDE | 🟡 | |
| Bitácora con % parcial | ❌ | BIT_05 no existe; BIT_06 está sin unir y sin tabla |
| Artículo de investigación | ❌ | |
| `Tolerancia_a_Fallos.md` | ❌ | |

### U1 S6 Foro · Tolerancia a fallos
| Requisito | Estado | Nota |
|---|---|---|
| Código que crea, lanza y captura excepciones | ❌ | Solo el fragmento ilustrativo del V2 §9.3, no implementado |
| Excepciones propias de login (usuario, contraseña, bloqueo) | ❌ | |
| Publicación «GRUPO D: …» y 2 comentarios | ❔ | En el aula; `Codigo_Foro_Excepciones.md` no existe; responsables sin asignar en el README |

### Transversal
| Requisito | Estado |
|---|---|
| Enlace único de GitHub en todas las tareas | ❔ (aula) |
| Tags por entrega | ❌ |
| Protección de `main` | ❌ |
| CI | ❌ |
| Datos personales fuera del repositorio | ❌ |
| Unidad 2: plan de mantenimiento (cierre 24/02/2027) | ❌ (aún no lo pide el docente) |
