    /**
     * auth.js — Inicio de sesión y permisos por rol (modo demostración).
     *
     * Roles: Administrador, Gerente, Secretario, Cajero y Técnico. Este archivo se
     * carga al final porque arranca la aplicación (ver las últimas líneas) y
     * necesita `renderAll()`, `switchView()`, `showToast()`, `escaparHtml()` y
     * `registrarFallo()` de app.js.
     *
     * Tolerancia a fallos (V2 §9.3): el ingreso usa excepciones propias equivalentes a
     * las de C# y bloquea la cuenta tras tres intentos fallidos consecutivos.
     */

    // =====================================================
    //  USUARIOS Y ROLES (demo en el navegador)
    // =====================================================
    const USUARIOS = [
      { usuario: 'admin',      clave: 'admin123',      nombre: 'Administrador del Sistema', rol: 'Administrador', icono: 'shield-check',
        vistas: ['dashboard','clientes','planes','facturacion','soporte'], edita: ['clientes','planes','facturacion','soporte'] },
      { usuario: 'gerente',    clave: 'gerente123',    nombre: 'Gerente General',           rol: 'Gerente',       icono: 'briefcase',
        vistas: ['dashboard','clientes','planes','facturacion','soporte'], edita: [] },
      { usuario: 'secretario', clave: 'secretario123', nombre: 'Secretaría',                rol: 'Secretario',    icono: 'clipboard-list',
        vistas: ['dashboard','clientes','soporte'], edita: ['clientes','soporte'] },
      { usuario: 'cajero',     clave: 'cajero123',     nombre: 'Caja y Cobranza',           rol: 'Cajero',        icono: 'wallet',
        vistas: ['dashboard','facturacion'], edita: ['facturacion'] },
      { usuario: 'tecnico',    clave: 'tecnico123',    nombre: 'Soporte Técnico',           rol: 'Técnico',       icono: 'wrench',
        vistas: ['dashboard','planes','soporte'], edita: ['planes','soporte'] }
    ];
    // Cada usuario define: `vistas` (módulos que puede ver) y `edita` (módulos donde
    // puede crear/modificar). El Gerente solo consulta; el Administrador edita todo.
    // AVISO: las claves están en texto plano porque es una DEMOSTRACIÓN sin servidor.
    // En el sistema real se guardan como hash (ver `clave_hash` en base_datos_isp.sql).

    // Clave de sessionStorage donde se recuerda el usuario con sesión iniciada.
    const SESSION_KEY = 'ug_isp_grupoD_session_v1';
    // Usuario autenticado (null = ninguna sesión activa).
    let currentUser = null;

    // =====================================================
    //  EXCEPCIONES PROPIAS DEL INICIO DE SESIÓN (V2 §9.3)
    // =====================================================
    // Equivalentes a las clases de C# (Excepciones/*.cs): misma jerarquía y mismos mensajes.

    /** Base de los errores de ingreso: permite capturarlos todos con un solo `instanceof`. */
    class AutenticacionError extends Error {
      constructor(mensaje) { super(mensaje); this.name = this.constructor.name; }
    }

    /** El usuario escrito no está registrado. */
    class UsuarioNoExistenteError extends AutenticacionError {
      constructor(usuario) { super(`El usuario '${usuario}' no está registrado.`); this.usuario = usuario; }
    }

    /** La contraseña no coincide; informa cuántos intentos quedan antes del bloqueo. */
    class ContrasenaIncorrectaError extends AutenticacionError {
      constructor(restantes) { super(`Contraseña incorrecta. Intentos restantes: ${restantes}.`); this.intentosRestantes = restantes; }
    }

    /** La cuenta está bloqueada por tres intentos fallidos consecutivos (RNF-05). */
    class CuentaBloqueadaError extends AutenticacionError {
      constructor(usuario) { super(`La cuenta '${usuario}' está bloqueada por tres intentos fallidos.`); this.usuario = usuario; }
    }

    // Intentos fallidos consecutivos que bloquean una cuenta (igual que AuthService.MaxIntentos en C#).
    const MAX_INTENTOS = 3;
    // Clave de localStorage con los intentos fallidos por usuario: sobrevive a recargar la página,
    // como las columnas intentos_fallidos y bloqueada de la tabla usuarios (CC-01).
    const INTENTOS_KEY = 'ug_isp_grupoD_intentos_v1';

    /** Lee el registro de intentos fallidos { usuario: { intentos, bloqueada } }. */
    function leerIntentos() {
      try {
        return JSON.parse(localStorage.getItem(INTENTOS_KEY) || '{}') || {};
      } catch (e) {
        registrarFallo('No se pudo leer el registro de intentos de ingreso', e);
        return {};
      }
    }

    /** Guarda el registro de intentos fallidos. */
    function guardarIntentos(registro) {
      try {
        localStorage.setItem(INTENTOS_KEY, JSON.stringify(registro));
      } catch (e) {
        registrarFallo('No se pudo guardar el registro de intentos de ingreso', e,
          'El navegador no permite guardar datos: el bloqueo de cuentas solo dura hasta recargar la página.');
      }
    }

    /**
     * Autentica al usuario (misma lógica que AuthService.Autenticar en C#). Cada contraseña
     * incorrecta suma un intento; al tercero la cuenta se bloquea y sigue bloqueada aunque
     * después se escriba la contraseña correcta. Un ingreso correcto reinicia el contador.
     * @param {string} usuario nombre de usuario
     * @param {string} clave contraseña escrita
     * @returns {object} el usuario autenticado
     * @throws {UsuarioNoExistenteError|ContrasenaIncorrectaError|CuentaBloqueadaError}
     */
    function autenticar(usuario, clave) {
      const nombre = String(usuario || '').trim().toLowerCase();
      const u = USUARIOS.find(x => x.usuario === nombre);
      if (!u) throw new UsuarioNoExistenteError(nombre);

      const registro = leerIntentos();
      const estado = registro[nombre] || { intentos: 0, bloqueada: false };
      if (estado.bloqueada) throw new CuentaBloqueadaError(nombre);

      if (u.clave !== clave) {
        estado.intentos += 1;
        estado.bloqueada = estado.intentos >= MAX_INTENTOS;
        registro[nombre] = estado;
        guardarIntentos(registro);
        if (estado.bloqueada) throw new CuentaBloqueadaError(nombre);
        throw new ContrasenaIncorrectaError(MAX_INTENTOS - estado.intentos);
      }

      if (estado.intentos) {
        delete registro[nombre]; // ingreso correcto: se reinicia el contador
        guardarIntentos(registro);
      }
      return u;
    }

    /** Desbloquea todas las cuentas (lo hace el Administrador al restaurar los datos de demostración). */
    function desbloquearCuentas() {
      guardarIntentos({});
    }

    // Controles de cada módulo que requieren permiso de edición (selectores CSS).
    const EDIT_TARGETS = {
      clientes:    '#btn-open-client-modal, #quick-add-client, [data-edit-client]',
      planes:      '#btn-open-plan-modal, #btn-open-equip-modal, [data-edit-plan], [data-toggle-plan], [data-edit-equip]',
      facturacion: '#btn-open-invoice-modal, #quick-add-invoice, [data-pay-invoice]',
      soporte:     '#btn-open-ticket-modal, [data-advance-ticket], [data-change-service]'
    };

    /** ¿El usuario actual puede editar el módulo indicado? */
    function can(modulo) { return !!currentUser && currentUser.edita.includes(modulo); }

    /**
     * Aplica el rol activo a la interfaz: oculta del menú los módulos no permitidos,
     * oculta o deshabilita los controles de edición y muestra «Restaurar» solo al Administrador.
     */
    function applyPermissions() {
      if (!currentUser) return;
      document.querySelectorAll('.nav-btn').forEach(b => {
        b.classList.toggle('hidden', !currentUser.vistas.includes(b.dataset.view));
      });
      Object.entries(EDIT_TARGETS).forEach(([mod, sel]) => {
        const allowed = can(mod);
        document.querySelectorAll(sel).forEach(el => {
          if (el.tagName === 'SELECT') { el.disabled = !allowed; el.classList.toggle('opacity-60', !allowed); }
          else el.classList.toggle('hidden', !allowed);
        });
      });
      document.getElementById('btn-reset-demo').classList.toggle('hidden', currentUser.rol !== 'Administrador');
      document.querySelectorAll('.jump-btn').forEach(b => {
        b.classList.toggle('hidden', !currentUser.vistas.includes(b.dataset.jump));
      });
    }

    /** Inicia la sesión: guarda el usuario, oculta el login, muestra su nombre/rol y abre el panel. */
    function startSession(u) {
      currentUser = u;
      try {
        sessionStorage.setItem(SESSION_KEY, u.usuario);
      } catch (e) {
        registrarFallo('No se pudo recordar la sesión', e, 'La sesión no se recordará al recargar la página.');
      }
      document.getElementById('login-screen').classList.add('hidden');
      document.getElementById('login-screen').classList.remove('flex');
      document.getElementById('user-name').textContent = u.nombre;
      document.getElementById('user-role').textContent = u.rol;
      switchView('dashboard');
      showToast(`Bienvenido/a, ${u.nombre} (${u.rol}).`);
    }

    /** Cierra la sesión y vuelve a mostrar la pantalla de ingreso con el formulario limpio. */
    function showLogin() {
      currentUser = null;
      try {
        sessionStorage.removeItem(SESSION_KEY);
      } catch (e) {
        registrarFallo('No se pudo borrar la sesión guardada', e,
          'No se pudo borrar la sesión del navegador; cierre la pestaña para terminarla por completo.');
      }
      const s = document.getElementById('login-screen');
      s.classList.remove('hidden'); s.classList.add('flex');
      document.getElementById('login-form').reset();
      document.getElementById('login-error').classList.add('hidden');
      if (window.lucide) lucide.createIcons();
    }

    /**
     * Prepara la pantalla de ingreso: tarjetas de demostración por rol (rellenan
     * usuario y clave), validación del formulario y recuperación de la sesión previa.
     */
    function setupLogin() {
      document.getElementById('role-cards').innerHTML = USUARIOS.map(u => `
        <button type="button" data-demo-user="${escaparHtml(u.usuario)}" class="role-card flex items-center gap-2.5 text-left border border-slate-200 rounded-xl px-3 py-2">
          <span class="w-8 h-8 rounded-lg bg-sky-100 text-sky-700 flex items-center justify-center shrink-0"><i data-lucide="${escaparHtml(u.icono)}" class="w-4 h-4"></i></span>
          <span class="min-w-0">
            <span class="block text-sm font-semibold text-slate-800">${escaparHtml(u.rol)}</span>
            <span class="block text-[11px] text-slate-400 truncate">${escaparHtml(u.usuario)} / ${escaparHtml(u.clave)}</span>
          </span>
        </button>`).join('');

      document.getElementById('role-cards').addEventListener('click', (e) => {
        const b = e.target.closest('[data-demo-user]');
        if (!b) return;
        const u = USUARIOS.find(x => x.usuario === b.dataset.demoUser);
        document.getElementById('login-user').value = u.usuario;
        document.getElementById('login-pass').value = u.clave;
      });

      document.getElementById('login-form').addEventListener('submit', (e) => {
        e.preventDefault();
        const user = document.getElementById('login-user').value.trim().toLowerCase();
        const pass = document.getElementById('login-pass').value;
        try {
          startSession(autenticar(user, pass));
        } catch (error) {
          if (!(error instanceof AutenticacionError)) throw error; // un fallo no previsto no se oculta
          mostrarErrorIngreso(user, error);
        }
      });

      document.getElementById('btn-logout').addEventListener('click', showLogin);

      let saved = null;
      try {
        saved = sessionStorage.getItem(SESSION_KEY);
      } catch (e) {
        registrarFallo('No se pudo leer la sesión guardada', e, 'No se pudo recuperar la sesión anterior; inicie sesión de nuevo.');
      }
      const u = USUARIOS.find(x => x.usuario === saved);
      if (u) startSession(u); else showLogin();
    }

    /**
     * Muestra el error de ingreso. Decisión de seguridad del V2 §9.3: el usuario inexistente y
     * la contraseña incorrecta muestran el mismo mensaje (no se revela qué cuentas existen); la
     * cuenta bloqueada sí se informa, porque hay que pedir el desbloqueo al Administrador. La
     * excepción concreta queda registrada en la consola del navegador.
     * @param {string} usuario usuario escrito
     * @param {AutenticacionError} error excepción lanzada por autenticar()
     */
    function mostrarErrorIngreso(usuario, error) {
      console.warn(`[ISP Manager] Ingreso fallido para '${usuario}': ${error.name}: ${error.message}`);
      const aviso = document.getElementById('login-error');
      aviso.textContent = error instanceof CuentaBloqueadaError
        ? `${error.message} Solicite el desbloqueo al Administrador.`
        : 'Usuario o contraseña incorrectos.';
      aviso.classList.remove('hidden');
    }

    /** ¿El usuario actual puede ver la vista indicada? (sin sesión se permite todo). */
    function canView(viewName) {
      return !currentUser || currentUser.vistas.includes(viewName);
    }

    // Inicia el prototipo cuando los tres scripts ya están disponibles.
    setupContacto();
    setupLogin();
    renderAll();
