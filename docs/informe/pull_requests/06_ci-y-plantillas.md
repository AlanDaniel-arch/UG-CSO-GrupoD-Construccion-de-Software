## Qué cambia
- **CI** (`.github/workflows/ci.yml`) en cada push y PR:
  - `node --test`;
  - `dotnet build -warnaserror`;
  - pruebas unitarias;
  - pruebas de **integración contra un MySQL 8.0 temporal**: contenedor desechable con root sin contraseña, sin credenciales en el repositorio.
- **Plantillas:**
  - Pull Request: qué cambia, por qué, cómo se probó y la lista de control de comentarios, `catch` y secretos;
  - issues: `bug`, `tarea` y `verificacion`.
- **`CONTRIBUTING.md`:** flujo de ramas, PR, revisión y control de cambios.
- **`.editorconfig`**, **`.gitattributes`** (fin de línea) y **`.gitignore`** completo (.NET, Node, Python, `logs/`, sistema).
- **Datos personales (CC-12):** el teléfono y el correo de una integrante se reemplazan por datos genéricos en `app.js` y en el script SQL. ⚠️ Siguen en el historial de Git; no se reescribe, ver el informe.
- **`docs/herramientas/verificar_repositorio.py`:** enlaces y anclas, `.docx` con `.pdf`, `catch` vacíos, secretos y datos personales.
- **Verificación final desde un clon limpio** siguiendo el README (`evidencias/verificacion-final/`).

## Por qué
Reglas del V2 §10.2 (`main` protegida, PR revisado, CI) y seguridad: ningún dato personal ni secreto en un repositorio público.

## Cómo se probó (`evidencias/verificacion-final/`)
- `01`: clon limpio → base de datos (10 tablas), `dotnet build` sin advertencias, `dotnet run` con inicio de sesión, `node --test` 26/26, unitarias 112/112 y completas 126/126.
- `02`: la contraseña local de MySQL no está en ningún archivo ni en el historial.
- `03`: el prototipo del clon en Chrome muestra los datos genéricos.
- Verificador: 0 `catch` vacíos, 0 secretos reales, 0 `.docx` sin `.pdf` y 0 datos personales. Los 9 enlaces pendientes apuntan al informe del PR siguiente.
- El CI se ejecutará en GitHub al abrir el PR; su resultado es lo primero que hay que mirar.

Base: `alan/u1-s6-documentos`.
