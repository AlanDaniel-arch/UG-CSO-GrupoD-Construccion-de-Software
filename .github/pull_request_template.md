## Qué cambia
<!-- Resumen breve: qué archivos o módulos toca y qué hace ahora el sistema que antes no hacía. -->

## Por qué
<!-- Requisito del docente, RF/RNF/RN del documento maestro, cambio CC-NN o defecto que corrige. -->

## Cómo se probó
<!-- Comandos ejecutados y resultado. Si hay evidencia (salida, captura), indica la ruta en evidencias/. -->
- [ ] `node --test proyecto/tests/prototipo.test.cjs`
- [ ] `dotnet test proyecto/SistemaGestionISP.sln`
- [ ] Prueba manual: …

## Lista de control (documento maestro §7.1 y §10.2)
- [ ] Cada archivo nuevo tiene su comentario de propósito y cada método público su comentario (XML doc en C#, JSDoc en JS).
- [ ] No hay ningún `catch` vacío: toda excepción se informa o se registra.
- [ ] No hay contraseñas ni datos personales reales en el código (la conexión va por `ISP_DB_CONNECTION`).
- [ ] Los documentos de Word van en `.docx` y en `.pdf`.
- [ ] El README de la semana está actualizado (checklist y estado).
- [ ] Si cambia el alcance, el diseño o la base de datos: hay un cambio CC-NN y se actualizó el documento maestro.

## Actividad relacionada
<!-- Ej.: U1 · S6 · Entrega parcial — unidad-1/semana-06_T1_entrega-parcial -->

## Revisor
<!-- Otro integrante revisa y aprueba antes de unir (regla 2 del README). -->
