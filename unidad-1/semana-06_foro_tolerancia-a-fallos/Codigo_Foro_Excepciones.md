# GRUPO D: ISP Manager — Sistema de Gestión de Clientes, Planes y Facturación para ISP

**Tema del foro (U1 · S6):** fragmento de código que **crea, lanza y captura** excepciones propias en el ingreso al sistema: usuario no existente, contraseña incorrecta y cuenta bloqueada por tres intentos fallidos.

**Lenguaje:** C# (.NET 8). **Código completo en el repositorio:** `proyecto/src/SistemaGestionISP` (carpetas `Excepciones/`, `Servicios/AuthService.cs` y `Consola/MenuConsola.cs`) · https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software

---

## 1. Crear: las excepciones propias

Hay una clase base abstracta, así un solo `catch` captura cualquier error de ingreso, y una clase concreta por caso. Todas heredan de `IspException`, la raíz de las excepciones del sistema.

```csharp
// Excepciones/AutenticacionException.cs — base de los errores de inicio de sesión
public abstract class AutenticacionException : IspException
{
    protected AutenticacionException() : base("No se pudo iniciar sesión.") { }
    protected AutenticacionException(string mensaje) : base(mensaje) { }
    protected AutenticacionException(string mensaje, Exception? interna) : base(mensaje, interna) { }
}

// Excepciones/UsuarioNoExistenteException.cs
public sealed class UsuarioNoExistenteException : AutenticacionException
{
    public string Usuario { get; } = string.Empty;
    public UsuarioNoExistenteException(string usuario)
        : base($"El usuario '{usuario}' no está registrado.") => Usuario = usuario;
}

// Excepciones/ContrasenaIncorrectaException.cs
public sealed class ContrasenaIncorrectaException : AutenticacionException
{
    public int IntentosRestantes { get; }
    public ContrasenaIncorrectaException(int restantes)
        : base($"Contraseña incorrecta. Intentos restantes: {restantes}.") => IntentosRestantes = restantes;
}

// Excepciones/CuentaBloqueadaException.cs
public sealed class CuentaBloqueadaException : AutenticacionException
{
    public string Usuario { get; } = string.Empty;
    public CuentaBloqueadaException(string usuario)
        : base($"La cuenta '{usuario}' está bloqueada por tres intentos fallidos.") => Usuario = usuario;
}
```

*(En el repositorio cada clase tiene además los constructores estándar vacío y con excepción interna, y su comentario XML.)*

## 2. Lanzar: el servicio de autenticación

```csharp
// Servicios/AuthService.cs
public class AuthService
{
    public const int MaxIntentos = 3;
    private readonly IUsuarioRepositorio usuarios;   // tabla usuarios (MySQL)
    private readonly IVerificadorClave hasher;       // PBKDF2 con sal

    public Usuario Autenticar(string usuario, string clave)
    {
        string nombre = (usuario ?? string.Empty).Trim();
        var u = usuarios.BuscarPorNombre(nombre)
                ?? throw new UsuarioNoExistenteException(nombre);          // caso 1

        if (u.Bloqueada) throw new CuentaBloqueadaException(nombre);        // caso 3 (ya bloqueada)

        if (!hasher.Verificar(clave ?? string.Empty, u.ClaveHash))
        {
            u.IntentosFallidos++;
            u.Bloqueada = u.IntentosFallidos >= MaxIntentos;
            usuarios.Actualizar(u);                                          // se guarda en la BD
            if (u.Bloqueada) throw new CuentaBloqueadaException(nombre);    // caso 3 (tercer intento)
            throw new ContrasenaIncorrectaException(MaxIntentos - u.IntentosFallidos); // caso 2
        }

        if (u.IntentosFallidos != 0)
        {
            u.IntentosFallidos = 0;   // ingreso correcto: se reinicia el contador
            usuarios.Actualizar(u);
        }
        return u;
    }
}
```

## 3. Capturar: la pantalla de ingreso

```csharp
// Consola/MenuConsola.cs
private void IniciarSesion()
{
    string usuario = LeerTexto("Usuario: ");
    string clave = LeerClave("Contraseña: ");
    try
    {
        sesion = auth.Autenticar(usuario, clave);
        Console.WriteLine($"[OK] Bienvenido, {sesion.NombreCompleto} ({sesion.Rol}).");
    }
    catch (CuentaBloqueadaException ex)           // la más específica primero
    {
        registro.Advertencia($"Ingreso rechazado: cuenta bloqueada '{usuario}'", ex);
        Console.WriteLine($"[CUENTA BLOQUEADA] {ex.Message} Solicite el desbloqueo al Administrador.");
    }
    catch (AutenticacionException ex)             // usuario inexistente o contraseña incorrecta
    {
        registro.Advertencia($"Intento de ingreso fallido para '{usuario}'", ex);
        Console.WriteLine("[ERROR] Usuario o contraseña incorrectos.");
    }
    // Un fallo de la base de datos (ConexionBDException) o uno no previsto (Exception) no se
    // captura aquí: sube al nivel superior, que muestra un mensaje amigable y lo registra.
}
```

## 4. Resultado de la ejecución

Ejecución real del 03/12/2026, con MySQL 8.0 y los datos de demostración.

| Entrada | Excepción lanzada (registrada en el log) | Mensaje al usuario |
|---|---|---|
| `noexiste` / `cualquiera` | `UsuarioNoExistenteException` | Usuario o contraseña incorrectos. |
| `cajero` / `mala1` | `ContrasenaIncorrectaException` (restantes: 2) | Usuario o contraseña incorrectos. |
| `cajero` / `mala2` | `ContrasenaIncorrectaException` (restantes: 1) | Usuario o contraseña incorrectos. |
| `cajero` / `mala3` | `CuentaBloqueadaException` | La cuenta 'cajero' está bloqueada por tres intentos fallidos. Solicite el desbloqueo al Administrador. |
| `cajero` / `cajero123` (clave correcta) | `CuentaBloqueadaException` (sigue bloqueada) | Igual que la anterior |

Evidencia: `evidencias/tolerancia-fallos/01_consola_login_y_excepciones.txt` y `02_log_consola_login.txt`.

## 5. Explicación breve

- **Crear.** Cada error de ingreso es una clase propia que hereda de `AutenticacionException`. El código que captura puede tratarlos juntos (un solo `catch`) o por separado (`catch` específico). Cada excepción lleva datos útiles, como `IntentosRestantes`.
- **Lanzar.** `AuthService` decide qué excepción corresponde y lleva la cuenta de los intentos en la tabla `usuarios`, en las columnas `intentos_fallidos` y `bloqueada`. Al tercer intento fallido bloquea la cuenta, y la cuenta sigue bloqueada aunque luego se escriba la contraseña correcta. Solo el Administrador puede desbloquearla.
- **Capturar.** Los bloques `catch` van del más específico al más general. Por seguridad, el usuario inexistente y la contraseña incorrecta muestran **el mismo mensaje**, para no revelar a un atacante qué cuentas existen. La excepción exacta sí queda en el log, para el diagnóstico. La cuenta bloqueada se informa de forma explícita, porque el usuario necesita saber que debe pedir el desbloqueo. No hay ningún `catch` vacío: todo error se informa o se registra.
- **Relación con la teoría.** Es tolerancia a fallos por detección y manejo de excepciones (Sommerville, 2011). Se combina con la prevención: la contraseña se guarda con hash PBKDF2 y sal, nunca en texto plano.

**Referencia:** Sommerville, I. (2011). *Ingeniería del software* (9.ª ed.). Pearson Educación.

---

> **Nota interna del grupo (no pegar en el foro).** Este archivo es material de apoyo. La publicación en el foro de la semana 6, con el título «GRUPO D: …», y los **comentarios a 2 compañeros** los hace una persona del grupo desde su propia cuenta del aula. Responsable: [COMPLETAR: integrante que publica — propuesto en el plan de verificación: Mina Guacho Andrea Rosario].
