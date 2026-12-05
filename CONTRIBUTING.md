# Cómo contribuir — Grupo D

Reglas del documento maestro (§7.1 y §10.2) aplicadas al día a día. Valen para todos los integrantes.

## 1. Flujo de ramas

1. Actualiza tu copia: `git checkout main && git pull origin main`.
2. Crea una rama por tarea con el formato **`nombre/tarea`**, por ejemplo `marcos/plantilla-plan-pruebas`.
3. Haz commits pequeños con el formato **`tipo: descripción`**. Los tipos son `feat`, `fix`, `refactor`, `test`, `docs`, `chore` y `ci`.
4. Sube la rama (`git push -u origin nombre/tarea`) y abre un **Pull Request** hacia `main`. La plantilla del PR pide qué cambia, por qué y cómo se probó.
5. **Nunca** hagas push directo a `main` ni `push --force` sobre ramas de otros.

## 2. Revisión y merge

- Cada PR lo **revisa y aprueba otro integrante** (regla 2 del README).
- El **CI debe estar en verde**: pruebas del prototipo, compilación sin advertencias, pruebas unitarias e integración contra MySQL.
- Quien revisa comprueba la lista de control del PR: comentarios de propósito, ningún `catch` vacío, ningún secreto ni dato personal, y documentos en `.docx` y `.pdf`.
- Si los PR están **encadenados** (la base de uno es la rama de otro), se unen en orden. Al borrar la rama unida, GitHub cambia la base del siguiente a `main`.

## 3. Antes de abrir el PR

```bash
node --test proyecto/tests/prototipo.test.cjs
dotnet build proyecto/SistemaGestionISP.sln
dotnet test proyecto/SistemaGestionISP.sln --filter "Categoria!=Integracion"
```

Si tocaste repositorios o el script SQL, ejecuta también las pruebas de integración con `ISP_DB_CONNECTION_PRUEBAS` (ver [`proyecto/tests/README.md`](proyecto/tests/README.md)).

## 4. Código

- Nombres del dominio en español. Usa PascalCase para clases y métodos en C# y camelCase para variables. Una clase por archivo.
- Comentario de propósito en cada archivo y en cada método público (XML doc en C#, JSDoc en JS). El compilador avisa si falta.
- Ningún `catch` vacío: toda excepción se informa al usuario, se registra o se traduce a una excepción del dominio (`Excepciones/`).
- Consultas SQL siempre parametrizadas (`AyudanteSql.Crear`).
- Secretos fuera del código: la cadena de conexión va en `ISP_DB_CONNECTION`.

## 5. Documentos y bitácoras

- Los documentos de Word van en `.docx` **y** en `.pdf`. Los que genera el grupo con `docs/herramientas` se regeneran con `generar_todo.ps1`; no se editan a mano.
- Cada reunión deja una bitácora `BIT_NN_GRUPO-D_DDMMAAAA` con la plantilla del docente, sin el texto guía azul y con la tabla de módulos y su porcentaje calculado.
- Un cambio de alcance, de diseño o de base de datos sigue el **control de cambios**: issue `CC-NN` → análisis → aprobación en reunión → rama → PR → actualización del documento maestro.

## 6. Tu aporte cuenta si sale de tu cuenta

El historial de commits es la evidencia individual. Sube tu parte **desde tu propia cuenta de GitHub**, con el correo de tu cuenta configurado en `git config user.email`.
