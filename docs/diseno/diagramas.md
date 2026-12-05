# Diagramas del diseño detallado v3.1 (Mermaid)

GitHub dibuja estos diagramas directamente. Las imágenes del documento Word ([`arquitectura_capas.png`](arquitectura_capas.png) y [`jerarquia_excepciones.png`](jerarquia_excepciones.png)) se generan con `python docs/herramientas/generar_diagramas.py`.

## Arquitectura en capas (SistemaGestionISP)

```mermaid
flowchart TD
    W["Presentación web · SistemaGestionISP.Web (ASP.NET Core MVC)<br/>Cuenta · Inicio (panel) · Clientes · Planes · Equipos · Facturas · Servicios · Soporte · Contacto<br/>Vistas Razor · cookie + PermisoAttribute · FiltroExcepciones · anti-CSRF"]
    P["Consola de verificación<br/>Program · MenuConsola · EntradaConsola"]
    S["Servicios<br/>AuthService · ClienteService · CatalogoService<br/>FacturaService · EquipoService · SoporteService<br/>ContactoService · PanelService<br/>Permisos · ValidadorCliente · VerificadorClavePbkdf2"]
    R["Repositorios (interfaces + MySQL)<br/>IClienteRepositorio · IPlanRepositorio · IServicioRepositorio<br/>IUsuarioRepositorio · IConsultaFacturas · IRegistroFacturas<br/>IEquipoRepositorio · ISoporteRepositorio · IContactoRepositorio · IPanelRepositorio"]
    D["Acceso a datos<br/>IConexionBD → ConexionBD · PoliticaReintentos<br/>AyudanteSql · FormatoCodigo"]
    B[("MySQL 8.0<br/>isp_gestion_db")]
    T["Pruebas xUnit<br/>Dobles en memoria · WebApplicationFactory"]
    X["Transversales<br/>Models · Excepciones · Infraestructura (log)"]
    W -- "inyección de dependencias" --> S
    P --> S
    S --> R --> D --> B
    T -. sustituye .-> R
    S --- X
```

## Ingreso a la web y traducción de las excepciones (V2 §9.3)

```mermaid
sequenceDiagram
    actor U as Usuario
    participant C as CuentaController
    participant A as AuthService
    participant R as IUsuarioRepositorio
    participant L as Registro (logs/)
    U->>C: POST /Cuenta/Login (usuario, clave, token anti-CSRF)
    C->>A: Autenticar(usuario, clave)
    A->>R: BuscarPorNombre(usuario)
    alt no existe
        A-->>C: UsuarioNoExistenteException
        C->>L: advertencia con la excepción exacta
        C-->>U: «Usuario o contraseña incorrectos.»
    else clave incorrecta (1.º o 2.º intento)
        A->>R: Actualizar(intentos + 1)
        A-->>C: ContrasenaIncorrectaException(restantes)
        C->>L: advertencia (intentos restantes)
        C-->>U: «Usuario o contraseña incorrectos.» (mismo mensaje)
    else 3.er intento o cuenta bloqueada
        A-->>C: CuentaBloqueadaException
        C-->>U: «La cuenta está bloqueada… Solicite el desbloqueo al Administrador.»
    else correcto
        A->>R: Actualizar(intentos = 0)
        A-->>C: Usuario
        C-->>U: cookie de sesión (HttpOnly, SameSite=Strict) y redirección al panel
    end
    Note over C,L: Si MySQL no responde tras 3 reintentos, ConexionBDException llega a FiltroExcepciones → página 503 sin detalles internos.
```

## Clases principales del inicio de sesión (V2 §9.3)

```mermaid
classDiagram
    class AuthService {
        +int MaxIntentos = 3
        +Autenticar(usuario, clave) Usuario
        +Desbloquear(solicitante, usuario)
    }
    class IUsuarioRepositorio {
        <<interface>>
        +BuscarPorNombre(usuario) Usuario
        +Actualizar(usuario)
    }
    class IVerificadorClave {
        <<interface>>
        +GenerarHash(clave) string
        +Verificar(clave, hash) bool
    }
    class Usuario {
        +string NombreUsuario
        +string ClaveHash
        +RolUsuario Rol
        +int IntentosFallidos
        +bool Bloqueada
    }
    AuthService --> IUsuarioRepositorio
    AuthService --> IVerificadorClave
    IUsuarioRepositorio <|.. UsuarioRepositorioMySql
    IVerificadorClave <|.. VerificadorClavePbkdf2
    AuthService ..> Usuario
```

## Jerarquía de excepciones

```mermaid
classDiagram
    Exception <|-- IspException
    IspException <|-- AutenticacionException
    AutenticacionException <|-- UsuarioNoExistenteException
    AutenticacionException <|-- ContrasenaIncorrectaException
    AutenticacionException <|-- CuentaBloqueadaException
    IspException <|-- ValidacionException
    IspException <|-- ClienteDuplicadoException
    IspException <|-- RegistroDuplicadoException
    IspException <|-- RegistroNoEncontradoException
    IspException <|-- ReglaNegocioException
    IspException <|-- AccesoDenegadoException
    IspException <|-- ConexionBDException
    class AutenticacionException { <<abstract>> }
    class ContrasenaIncorrectaException { +int IntentosRestantes }
```
