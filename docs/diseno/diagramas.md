# Diagramas del diseño detallado v3.0 (Mermaid)

GitHub dibuja estos diagramas directamente. Las imágenes del documento Word ([`arquitectura_capas.png`](arquitectura_capas.png) y [`jerarquia_excepciones.png`](jerarquia_excepciones.png)) se generan con `python docs/herramientas/generar_diagramas.py`.

## Arquitectura en capas (SistemaGestionISP)

```mermaid
flowchart TD
    P["Presentación<br/>Program · MenuConsola · EntradaConsola<br/>(luego ASP.NET Core MVC)"]
    S["Servicios<br/>AuthService · ClienteService · CatalogoService<br/>FacturaService · EquipoService · SoporteService<br/>Permisos · ValidadorCliente · VerificadorClavePbkdf2"]
    R["Repositorios (interfaces + MySQL)<br/>IClienteRepositorio · IPlanRepositorio · IServicioRepositorio<br/>IUsuarioRepositorio · IConsultaFacturas · IRegistroFacturas<br/>IEquipoRepositorio · ISoporteRepositorio"]
    D["Acceso a datos<br/>IConexionBD → ConexionBD · PoliticaReintentos<br/>AyudanteSql · FormatoCodigo"]
    B[("MySQL 8.0<br/>isp_gestion_db")]
    T["Pruebas xUnit<br/>Dobles en memoria"]
    X["Transversales<br/>Models · Excepciones · Infraestructura (log)"]
    P --> S --> R --> D --> B
    T -. sustituye .-> R
    S --- X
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
