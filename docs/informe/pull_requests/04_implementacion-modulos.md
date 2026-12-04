## Qué cambia
Completa en **datos y servicios** el alcance del primer parcial que faltaba en C# (V2 §4):

- **M3 Facturación y pagos:**
  - `Factura`, `Pago`, `EstadoFactura`, `MetodoPago`;
  - interfaces **segregadas** `IConsultaFacturas` (lectura) e `IRegistroFacturas` (escritura), como pide el V2 (Tabla 19);
  - `FacturaRepositorioMySql`: el pago va en una transacción con `SELECT … FOR UPDATE`;
  - `FacturaService`: RN-04 (vencidas) y RN-05 (sin doble pago).
- **M2 Equipos:** `EquipoService` aplica RN-03 (sin contrato no puede estar Asignado) y detecta series duplicadas.
- **M4 Soporte:** `EstadoTicket.Siguiente()` y `SoporteService` aplican RN-06: Abierto → En proceso → Resuelto, sin retroceso.
- **Capa de servicios completa:** `ClienteService`, `CatalogoService`, `FacturaService`, `EquipoService`, `SoporteService` y `AuthService`. La consola ya **no usa repositorios** y tiene las opciones 9–17, con permisos por rol.
- **Refactorizaciones (Fowler):**
  - *Extract Function* (`AyudanteSql.AsignarCodigo`) + *Introduce Parameter Object* (`FormatoCodigo`) eliminan la duplicación en 5 repositorios;
  - tabla de despacho en lugar del `switch`;
  - *Extract Class* (`EntradaConsola`).
- `Code_Smells_y_Refactorizacion.md` actualizado: estado de V2-1…V2-8, E, J, D y los olores nuevos N1–N5 con su antes/después.
- **No incluido:** la app **ASP.NET Core MVC**. Queda como pendiente documentado para la Unidad 2, porque se priorizó cerrar datos, servicios y pruebas del primer parcial.

## Por qué
V2 §4 (alcance M1–M4), §6.2 (capas: los controladores no tienen reglas) y §7.2 (SRP, ISP y DIP). Cierra el olor V2-3 (`EstadoFactura`, `EstadoTicket`).

## Cómo se probó
- `dotnet build`: 0 errores y 0 advertencias.
- `dotnet test`: **126/126** (112 unitarias + 14 de integración contra MySQL); se repitió completo después de la refactorización.
- Cobertura: **69,3 %** de líneas; todos los servicios y repositorios ≥ 91 %.
- `evidencias/modulos/01_consola_m2_m3_m4.txt`: consola con la base recién creada:
  - Gerente sin permiso para emitir;
  - Cajero emite y paga, RN-05 y pago con fecha futura;
  - Técnico: RN-03, serie duplicada, soporte hasta Resuelto y RN-06.

Base: `alan/u1-s5-plan-de-pruebas`.
