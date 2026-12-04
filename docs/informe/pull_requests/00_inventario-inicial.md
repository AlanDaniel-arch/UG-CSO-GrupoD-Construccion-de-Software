## Qué cambia
Agrega `docs/informe/00_estado_inicial.md`: la **foto fija del «antes»** del repositorio al 03/12/2026. Las salidas crudas quedan en `evidencias/inicial/`. El archivo **no se edita después**.

- Resultados ejecutados de verdad, con su salida guardada:
  - `node --test`: **16/16**;
  - `dotnet build`: **0 errores y 0 advertencias** (primera compilación);
  - `dotnet run` con la salida redirigida: **falla** con `IOException` en `Console.Clear()`;
  - script SQL: **la 2.ª ejecución falla con el error 1062**;
  - 5 `catch` vacíos ubicados.
- Inventario de documentos y checklist por actividad (cumple / parcial / falta / no verificable).

## Por qué
Hace falta una línea base verificable para el informe final.

## Cómo se probó
Windows 11, Node 26.13.1, .NET SDK 8.0.428 y MySQL 8.0.44 local. Los comandos y sus salidas están en `evidencias/inicial/`. No se cambia código.

## Orden
Primer PR de la serie del cierre de la U1. Los siguientes se apilan sobre este.
