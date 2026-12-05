# U1 · Semana 6 · Foro
## Tolerancia a fallos: excepciones propias en el ingreso al sistema

| | |
|---|---|
| Cierre en el aula virtual | jueves 17 de diciembre de 2026, 05:09 (cierre interno: 15/12/2026) |
| Estado | 🔍 Código y texto listos en el repositorio. **La publicación y los comentarios los hace una persona en el aula** |

### Qué pide el foro (lista de control)

- [x] Fragmento de código que **cree, lance y capture** excepciones (en el ingreso al sistema) → [`Codigo_Foro_Excepciones.md`](Codigo_Foro_Excepciones.md)
- [x] Excepciones propias para **usuario no existente**, **contraseña incorrecta** y **cuenta bloqueada por tres intentos fallidos**:
  - [`UsuarioNoExistenteException`](../../proyecto/src/SistemaGestionISP/Excepciones/UsuarioNoExistenteException.cs)
  - [`ContrasenaIncorrectaException`](../../proyecto/src/SistemaGestionISP/Excepciones/ContrasenaIncorrectaException.cs)
  - [`CuentaBloqueadaException`](../../proyecto/src/SistemaGestionISP/Excepciones/CuentaBloqueadaException.cs)
  - todas se lanzan en [`AuthService`](../../proyecto/src/SistemaGestionISP/Servicios/AuthService.cs)
- [x] Funciona de verdad: [evidencia de ejecución](../../evidencias/tolerancia-fallos/01_consola_login_y_excepciones.txt) y [log](../../evidencias/tolerancia-fallos/02_log_consola_login.txt); pruebas `AuthServiceTests` aprobadas
- [ ] Publicar en el foro con el formato **«GRUPO D: ISP Manager — Sistema de Gestión de Clientes, Planes y Facturación para ISP»** (copiar las secciones 1 a 5 del archivo)
- [ ] **Comentar a 2 compañeros** de otros grupos

### Responsables

| Parte | Integrante(s) | Estado |
|---|---|---|
| Código de las excepciones (integración con la rama de Jefferson) | Olvera Suarez Jefferson Lenin · Gutiérrez Muñoz Alan Daniel | ✅ En el repositorio |
| Publicación en el foro y 2 comentarios | Mina Guacho Andrea Rosario (propuesta del plan de verificación; [COMPLETAR: confirmar]) | ⏳ Pendiente (aula) |
