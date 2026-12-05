// Archivo:   docs/herramientas/capturas_web.cjs
// Propósito: Recorre la aplicación web ASP.NET Core MVC con cada rol y guarda capturas de pantalla como evidencia
//            (evidencias/web/capturas/) y un registro de los pasos. Usa Playwright con el Chrome instalado.
// Uso:       1) Base recién creada con proyecto/database/base_datos_isp.sql y la web en marcha
//               (dotnet run --project proyecto/src/SistemaGestionISP.Web --launch-profile http).
//            2) npm install --no-save playwright-core   (en una carpeta temporal; no descarga navegadores)
//            3) NODE_PATH=<carpeta>/node_modules node docs/herramientas/capturas_web.cjs evidencias/web/capturas
//            Modo «MySQL detenido»: node docs/herramientas/capturas_web.cjs evidencias/web/capturas --solo-503
//            Modo RNF-12 (tiempos de los listados): node docs/herramientas/capturas_web.cjs evidencias/web/capturas --tiempos
//            Variables opcionales: BASE_URL (por defecto http://localhost:5213) y CHROME_PATH.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
'use strict';

const fs = require('node:fs');
const path = require('node:path');
const { chromium } = require('playwright-core');

const BASE = process.env.BASE_URL || 'http://localhost:5213';
const SALIDA = process.argv[2] || 'evidencias/web/capturas';
const SOLO_503 = process.argv.includes('--solo-503');
const TIEMPOS = process.argv.includes('--tiempos');
const CHROME = process.env.CHROME_PATH || 'C:/Program Files/Google/Chrome/Application/chrome.exe';
// Cuentas de demostración del script SQL (documento maestro V2, tabla de credenciales de prueba).
const CLAVE = (usuario) => `${usuario}123`;
const registro = [];

/** Anota un paso del recorrido con la hora, para el archivo de evidencia. */
function anotar(paso, detalle) {
  const linea = `${new Date().toISOString()} | ${paso} | ${detalle}`;
  registro.push(linea);
  console.log(linea);
}

/** Comprueba una condición del recorrido; si falla, detiene todo con un mensaje claro. */
function verificar(condicion, descripcion) {
  if (!condicion) throw new Error(`Verificación fallida: ${descripcion}`);
  anotar('verificado', descripcion);
}

/** Guarda una captura de pantalla de la página completa. */
async function capturar(pagina, nombre) {
  await pagina.screenshot({ path: path.join(SALIDA, `${nombre}.png`), fullPage: true });
  anotar('captura', `${nombre}.png ← ${pagina.url().replace(BASE, '')}`);
}

/** Abre una sesión de navegador nueva (cookies propias) e inicia sesión si se indica el usuario. */
async function sesion(navegador, usuario, clave) {
  const contexto = await navegador.newContext({ viewport: { width: 1280, height: 800 }, locale: 'es-EC', acceptDownloads: true });
  const pagina = await contexto.newPage();
  if (usuario) await ingresar(pagina, usuario, clave ?? CLAVE(usuario));
  return pagina;
}

/** Llena y envía el formulario de ingreso. */
async function ingresar(pagina, usuario, clave) {
  await pagina.goto(`${BASE}/Cuenta/Login`);
  await pagina.fill('#Usuario', usuario);
  await pagina.fill('#Clave', clave);
  await Promise.all([pagina.waitForLoadState('load'), pagina.click('#form-login button[type=submit]')]);
  anotar('ingreso', `${usuario} → ${pagina.url().replace(BASE, '')}`);
}

/** Envía el formulario indicado y espera la página siguiente. */
async function enviar(pagina, selectorFormulario) {
  await Promise.all([pagina.waitForLoadState('load'), pagina.click(`${selectorFormulario} button[type=submit]`)]);
}

async function recorridoCompleto(navegador) {
  // --- Acceso: las tres excepciones del foro, bloqueo y desbloqueo
  const anonimo = await sesion(navegador);
  await anonimo.goto(`${BASE}/Cuenta/Login`);
  await capturar(anonimo, '01_login');
  await ingresar(anonimo, 'gerente', 'clave-incorrecta');
  verificar((await anonimo.content()).includes('Usuario o contraseña incorrectos.'), 'contraseña incorrecta → mensaje genérico');
  await capturar(anonimo, '02_login_credenciales_incorrectas');
  for (let i = 0; i < 3; i++) await ingresar(anonimo, 'secretario', `mala-${i}`);
  verificar((await anonimo.content()).includes('La cuenta está bloqueada'), '3 intentos fallidos → cuenta bloqueada');
  await capturar(anonimo, '03_login_cuenta_bloqueada');

  // --- Administrador: todos los módulos
  const admin = await sesion(navegador, 'admin');
  verificar((await admin.content()).includes('Panel general'), 'el administrador ve el panel');
  await capturar(admin, '04_admin_panel');
  await admin.goto(`${BASE}/Cuenta/Desbloquear`);
  await admin.fill('#Usuario', 'secretario');
  await enviar(admin, '#form-desbloquear');
  verificar((await admin.content()).includes('quedó desbloqueada'), 'el administrador desbloquea al secretario');
  await capturar(admin, '05_admin_desbloqueo');

  await admin.goto(`${BASE}/Clientes/Crear`);
  await admin.fill('#Identificacion', '0912345675');
  await admin.fill('#NombresApellidos', 'Cliente Demostración Web');
  await admin.fill('#Direccion', 'Av. Demostración 100');
  await admin.fill('#Telefono', '0990000000');
  await admin.fill('#Correo', 'demo.web@ejemplo.ec');
  await admin.selectOption('#IdPlan', { index: 1 });
  await enviar(admin, '#form-cliente');
  verificar((await admin.content()).includes('Cliente registrado con el contrato'), 'RF-04: cliente registrado con su contrato');
  await capturar(admin, '06_admin_cliente_registrado');
  await admin.goto(`${BASE}/Clientes?q=Demostraci`);
  verificar((await admin.locator('#tabla-clientes tbody tr').count()) === 1, 'RF-06: la búsqueda devuelve solo el cliente nuevo');
  await capturar(admin, '07_admin_busqueda_cliente');
  await Promise.all([admin.waitForLoadState('load'), admin.click('#tabla-clientes a:has-text("Contratos")')]);
  await capturar(admin, '08_admin_contratos_del_cliente');
  await Promise.all([admin.waitForLoadState('load'), admin.click('#tabla-contratos a:has-text("Editar contrato")')]);
  await admin.selectOption('#Estado', 'Suspendido');
  await enviar(admin, '#form-contrato');
  verificar((await admin.content()).includes('servicio Suspendido'), 'RF-07: contrato suspendido y servicio sincronizado');
  await capturar(admin, '09_admin_contrato_suspendido');

  await admin.goto(`${BASE}/Planes/Crear`);
  await admin.fill('#NombrePlan', 'Fibra Demostración 400');
  await admin.fill('#Velocidad', '400 Mbps');
  await admin.fill('#PrecioMensual', '45.00');
  await admin.fill('#Descripcion', 'Plan creado en la demostración de la web.');
  await enviar(admin, '#form-plan');
  verificar((await admin.content()).includes('registrado'), 'RF-09: plan registrado');
  await capturar(admin, '10_admin_planes');

  await admin.goto(`${BASE}/Equipos/Crear`);
  await admin.fill('#TipoEquipo', 'ONT');
  await admin.fill('#MarcaModelo', 'Huawei EG8145V5');
  await admin.fill('#NumeroSerie', 'SN-DEMO-0001');
  await admin.selectOption('#IdContrato', { index: 1 });
  await admin.selectOption('#Estado', 'Asignado');
  await enviar(admin, '#form-equipo');
  verificar((await admin.content()).includes('registrado'), 'RF-11: equipo registrado');
  await capturar(admin, '11_admin_equipos');

  await admin.goto(`${BASE}/Facturas`);
  await capturar(admin, '12_admin_facturas');
  const [descarga] = await Promise.all([admin.waitForEvent('download'), admin.click('#btn-exportar-pdf')]);
  const rutaPdf = path.join(path.dirname(SALIDA), 'facturacion_exportada.pdf');
  await descarga.saveAs(rutaPdf);
  verificar(fs.readFileSync(rutaPdf).subarray(0, 4).toString() === '%PDF', `RF-18: PDF exportado (${fs.statSync(rutaPdf).size} bytes)`);

  await admin.goto(`${BASE}/Servicios`);
  await capturar(admin, '13_admin_estado_del_servicio');
  await admin.goto(`${BASE}/Soporte/Crear`);
  await admin.selectOption('#IdCliente', { index: 1 });
  await admin.fill('#Descripcion', 'El cliente reporta intermitencia en la noche.');
  await enviar(admin, '#form-solicitud');
  verificar((await admin.content()).includes('registrada (Abierto)'), 'RF-21: solicitud registrada');
  await capturar(admin, '14_admin_soporte');
  await admin.goto(`${BASE}/Contacto`);
  verificar((await admin.locator('#qr-whatsapp').getAttribute('src')).startsWith('data:image/png;base64,'), 'RF-23: QR de WhatsApp generado');
  await capturar(admin, '15_contacto_qr_whatsapp');

  // --- Gerente: solo consulta
  const gerente = await sesion(navegador, 'gerente');
  await capturar(gerente, '16_gerente_panel');
  await gerente.goto(`${BASE}/Clientes`);
  verificar((await gerente.locator('#btn-nuevo-cliente').count()) === 0, 'el gerente no ve «Registrar cliente»');
  await capturar(gerente, '17_gerente_clientes_solo_consulta');
  await gerente.goto(`${BASE}/Clientes/Crear`);
  verificar((await gerente.content()).includes('Acceso denegado'), 'RNF-04: el gerente recibe 403 al forzar la URL');
  await capturar(gerente, '18_gerente_acceso_denegado');

  // --- Secretario (ya desbloqueado): clientes y soporte
  const secretario = await sesion(navegador, 'secretario');
  verificar(secretario.url().endsWith('/'), 'el secretario ingresa después del desbloqueo');
  await capturar(secretario, '19_secretario_inicio');
  await secretario.goto(`${BASE}/Soporte`);
  await Promise.all([secretario.waitForLoadState('load'), secretario.click('#tabla-soporte button:has-text("Avanzar")')]);
  verificar((await secretario.content()).includes('Solicitud actualizada'), 'RF-22: la solicitud avanza de estado');
  await capturar(secretario, '20_secretario_soporte_avanzado');

  // --- Cajero: facturación y pagos
  const cajero = await sesion(navegador, 'cajero');
  await capturar(cajero, '21_cajero_inicio');
  await cajero.goto(`${BASE}/Facturas/Emitir`);
  await cajero.selectOption('#IdContrato', { index: 1 });
  await cajero.fill('#Valor', '25.00');
  await enviar(cajero, '#form-factura');
  verificar((await cajero.content()).includes('emitida'), 'RF-13: factura emitida');
  await capturar(cajero, '22_cajero_factura_emitida');
  await Promise.all([cajero.waitForLoadState('load'), cajero.click('#tabla-facturas a:has-text("Registrar pago")')]);
  await capturar(cajero, '23_cajero_formulario_pago');
  await cajero.selectOption('#Metodo', 'Transferencia');
  await enviar(cajero, '#form-pago');
  verificar((await cajero.content()).includes('quedó Pagada'), 'RF-15/RF-16: pago registrado y factura Pagada');
  await capturar(cajero, '24_cajero_historial_pagos');
  await cajero.goto(`${BASE}/Clientes`);
  verificar((await cajero.content()).includes('Acceso denegado'), 'el cajero no entra a Clientes');
  await capturar(cajero, '25_cajero_acceso_denegado');

  // --- Técnico: planes, equipos y servicio
  const tecnico = await sesion(navegador, 'tecnico');
  await capturar(tecnico, '26_tecnico_inicio');
  await tecnico.goto(`${BASE}/Planes`);
  await Promise.all([tecnico.waitForLoadState('load'), tecnico.click('#tabla-planes tbody tr:last-child button:has-text("Desactivar")')]);
  verificar((await tecnico.content()).includes('marcado como Inactivo'), 'RF-10: plan desactivado');
  await capturar(tecnico, '27_tecnico_plan_desactivado');
  await tecnico.goto(`${BASE}/Equipos`);
  await Promise.all([tecnico.waitForLoadState('load'), tecnico.click('#tabla-equipos a:has-text("Cambiar estado")')]);
  await tecnico.selectOption('#IdContrato', '');
  await tecnico.selectOption('#Estado', 'Asignado');
  await enviar(tecnico, '#form-estado-equipo');
  verificar((await tecnico.content()).includes('RN-03'), 'RN-03: equipo sin contrato no puede quedar Asignado');
  await capturar(tecnico, '28_tecnico_rn03');

  // --- Errores y cierre de sesión
  await tecnico.goto(`${BASE}/NoExiste/Pagina`);
  verificar((await tecnico.content()).includes('Página no encontrada'), 'página 404 amigable');
  await capturar(tecnico, '29_pagina_404');
  await Promise.all([tecnico.waitForLoadState('load'), tecnico.click('#btn-salir')]);
  verificar(tecnico.url().includes('/Cuenta/Login'), 'RF-03: cierre de sesión');
  await capturar(tecnico, '30_cierre_de_sesion');
}

async function recorrido503(navegador) {
  const pagina = await sesion(navegador);
  await ingresar(pagina, 'admin', CLAVE('admin'));
  verificar((await pagina.content()).includes('No se pudo conectar con la base de datos'), 'MySQL detenido → página 503 amigable');
  verificar(!(await pagina.content()).includes('MySqlException'), 'la página no muestra detalles internos');
  await capturar(pagina, '31_mysql_detenido_503');
}

/**
 * RNF-12: «las consultas de listados responden con rapidez» (criterio: menos de 2 s con los datos de prueba).
 * Mide 10 veces cada listado (petición HTTP completa, con la página renderizada en el servidor) y anota el
 * mínimo, la mediana y el máximo en milisegundos.
 */
async function medirTiempos(navegador) {
  const pagina = await sesion(navegador, 'admin');
  const rutas = ['/', '/Clientes', '/Clientes?q=a', '/Planes', '/Equipos', '/Facturas', '/Facturas/Pagos', '/Servicios', '/Soporte', '/Contacto'];
  const filas = [];
  for (const ruta of rutas) {
    const muestras = [];
    for (let i = 0; i < 10; i++) {
      const inicio = process.hrtime.bigint();
      const respuesta = await pagina.request.get(`${BASE}${ruta}`);
      await respuesta.body();
      muestras.push(Number(process.hrtime.bigint() - inicio) / 1e6);
      verificar(respuesta.status() === 200, `GET ${ruta} → 200 (muestra ${i + 1})`);
    }
    muestras.sort((a, b) => a - b);
    filas.push(`${ruta.padEnd(18)} mín ${muestras[0].toFixed(1).padStart(7)} ms · mediana ${muestras[5].toFixed(1).padStart(7)} ms · máx ${muestras[9].toFixed(1).padStart(7)} ms`);
    verificar(muestras[9] < 2000, `RNF-12: ${ruta} responde en menos de 2 s (máximo ${muestras[9].toFixed(1)} ms)`);
  }
  filas.forEach((f) => anotar('tiempo', f));
}

(async () => {
  fs.mkdirSync(SALIDA, { recursive: true });
  const navegador = await chromium.launch({ executablePath: CHROME, headless: true });
  let codigo = 0;
  try {
    anotar('inicio', `${SOLO_503 ? 'recorrido con MySQL detenido' : TIEMPOS ? 'medición de RNF-12' : 'recorrido completo'} contra ${BASE}`);
    await (SOLO_503 ? recorrido503(navegador) : TIEMPOS ? medirTiempos(navegador) : recorridoCompleto(navegador));
    anotar('fin', 'recorrido terminado sin errores');
  } catch (error) {
    anotar('ERROR', error.message);
    codigo = 1;
  } finally {
    await navegador.close();
    const archivo = path.join(path.dirname(SALIDA),
      SOLO_503 ? '06_recorrido_mysql_detenido.txt' : TIEMPOS ? '10_rnf12_tiempos_de_respuesta.txt' : '05_recorrido_playwright.txt');
    fs.writeFileSync(archivo, `# Recorrido automatizado de la web (Playwright ${require('playwright-core/package.json').version}, Chrome sin interfaz)\n` + registro.join('\n') + '\n');
  }
  process.exit(codigo);
})();
