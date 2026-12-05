"""
generar_diagramas.py — Dibuja los diagramas de arquitectura del diseño actualizado (PNG con matplotlib).

Propósito: la figura de la arquitectura real por capas y la jerarquía de excepciones del documento de
diseño detallado v3.1. No hay PlantUML ni Mermaid CLI en el equipo, por eso se dibujan con matplotlib;
la versión Mermaid equivalente está en docs/diseno/diagramas.md (GitHub la muestra directamente).
Uso: python docs/herramientas/generar_diagramas.py   -> docs/diseno/*.png
Proyecto: ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
"""
import re

import matplotlib

matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import FancyArrowPatch, FancyBboxPatch

from comun import RAIZ

DESTINO = RAIZ / "docs" / "diseno"
AZUL, CELESTE, GRIS, VERDE, NARANJA = "#1E3A5F", "#DCEAF7", "#F2F2F2", "#E3F1E0", "#FDEBD3"


def caja(ax, x, y, w, h, titulo, lineas, fondo):
    ax.add_patch(FancyBboxPatch((x, y), w, h, boxstyle="round,pad=0.02,rounding_size=0.12",
                                linewidth=1.2, edgecolor=AZUL, facecolor=fondo))
    ax.text(x + w / 2, y + h - 0.28, titulo, ha="center", va="top", fontsize=9.5, fontweight="bold", color=AZUL)
    ax.text(x + w / 2, y + h - 0.68, "\n".join(lineas), ha="center", va="top", fontsize=7.4, linespacing=1.35)


def flecha(ax, x1, y1, x2, y2, texto=""):
    ax.add_patch(FancyArrowPatch((x1, y1), (x2, y2), arrowstyle="-|>", mutation_scale=12, color=AZUL, linewidth=1.1))
    if texto:
        ax.text((x1 + x2) / 2 + 0.1, (y1 + y2) / 2, texto, fontsize=7, color=AZUL, va="center")


def arquitectura():
    fig, ax = plt.subplots(figsize=(11, 8.2))
    ax.set_xlim(0, 16); ax.set_ylim(0, 12); ax.axis("off")
    caja(ax, 0.3, 9.6, 6.9, 2.1, "Presentación web · SistemaGestionISP.Web (MVC)",
         ["Controladores: Cuenta · Inicio (panel) · Clientes · Planes · Equipos",
          "Facturas (PDF) · Servicios · Soporte · Contacto (QR) · Error",
          "Vistas Razor + Bootstrap · cookie + PermisoAttribute (Permisos) ·",
          "FiltroExcepciones (403/404/400/503/500) · anti-CSRF · ComposicionServicios (DI)"], CELESTE)
    caja(ax, 7.4, 9.6, 3.1, 2.1, "Consola de verificación",
         ["Program (raíz de", "composición) · MenuConsola", "· EntradaConsola"], CELESTE)
    caja(ax, 0.3, 6.3, 10.2, 2.8, "Servicios de negocio (Servicios/)",
         ["AuthService (bloqueo tras 3 intentos)  ·  ClienteService (RF-04 a RF-08)  ·  CatalogoService (RF-09, RF-10)",
          "FacturaService (RN-04, RN-05)  ·  EquipoService (RN-03)  ·  SoporteService (RN-06)",
          "ContactoService (RF-23)  ·  PanelService (RF-24)",
          "Permisos (Tabla 10)  ·  ValidadorCliente (cédula/RUC)  ·  IVerificadorClave → VerificadorClavePbkdf2"], VERDE)
    caja(ax, 0.3, 3.2, 10.2, 2.6, "Repositorios (Repositories/) — interfaces e implementaciones MySQL",
         ["IClienteRepositorio · IPlanRepositorio · IServicioRepositorio · IUsuarioRepositorio · IContactoRepositorio · IPanelRepositorio",
          "IConsultaFacturas + IRegistroFacturas (segregadas) · IEquipoRepositorio · ISoporteRepositorio",
          "*RepositorioMySql: SQL parametrizado, transacciones con rollback, 1062/1452 → excepciones del dominio"], GRIS)
    caja(ax, 0.3, 0.3, 6.4, 2.4, "Acceso a datos (Data/)",
         ["IConexionBD → ConexionBD (ISP_DB_CONNECTION, timeout 3 s)",
          "PoliticaReintentos (3 intentos, 0,5 s → 1 s)",
          "AyudanteSql (Crear, Deshacer, AsignarCodigo) · FormatoCodigo"], GRIS)
    caja(ax, 7.3, 0.3, 3.2, 2.4, "MySQL 8.0", ["isp_gestion_db", "10 tablas + CC-01", "(prueba: isp_gestion_test)"], NARANJA)
    caja(ax, 11.2, 7.0, 4.5, 4.7, "Transversales",
         ["Models/ (entidades y enums:", "EstadoFactura, EstadoTicket,", "EstadoEquipo, MetodoPago, RolUsuario…)", "",
          "Excepciones/ (IspException y", "11 excepciones del dominio)", "", "Infraestructura/", "RegistroErroresArchivo → logs/"], CELESTE)
    caja(ax, 11.2, 0.3, 4.5, 6.2, "Pruebas (tests/)",
         ["xUnit: 200 unitarias y web", "(WebApplicationFactory) con", "dobles en memoria (Dobles/)", "",
          "26 de integración contra", "MySQL (incluye flujos web", "de punta a punta)", "", "node:test: 26 del prototipo", "Playwright: recorrido por rol"], VERDE)
    flecha(ax, 3.7, 9.6, 3.7, 9.1, "usa (DI)")
    flecha(ax, 8.9, 9.6, 8.9, 9.1, "usa")
    flecha(ax, 5.4, 6.3, 5.4, 5.8, "depende de interfaces (DIP)")
    flecha(ax, 3.5, 3.2, 3.5, 2.7, "AbrirConexion()")
    flecha(ax, 6.7, 1.5, 7.3, 1.5)
    flecha(ax, 11.2, 3.4, 10.5, 4.5, "sustituye (LSP)")
    ax.set_title("Figura 10. Arquitectura en capas implementada (05/12/2026): web MVC y consola sobre las mismas capas", fontsize=10.5, color=AZUL, pad=4)
    fig.tight_layout()
    fig.savefig(DESTINO / "arquitectura_capas.png", dpi=170)
    plt.close(fig)


def excepciones():
    fig, ax = plt.subplots(figsize=(11, 5.2))
    ax.set_xlim(0, 16); ax.set_ylim(0, 7.5); ax.axis("off")
    caja(ax, 6.3, 6.0, 3.4, 1.2, "Exception (.NET)", [], GRIS)
    caja(ax, 6.3, 4.4, 3.4, 1.2, "IspException", ["raíz del dominio"], CELESTE)
    flecha(ax, 8.0, 5.6, 8.0, 6.0)
    hijos = [("AutenticacionException", "abstracta (V2 §9.3)"), ("ValidacionException", "Campo"),
             ("ClienteDuplicadoException", "RN-01"), ("RegistroDuplicadoException", "RN-03"),
             ("RegistroNoEncontradoException", "Entidad, Id"), ("ReglaNegocioException", "RN-04/05/06"),
             ("AccesoDenegadoException", "RNF-04"), ("ConexionBDException", "Intentos")]
    ancho = 15.4 / len(hijos)
    for i, (nombre, nota) in enumerate(hijos):
        x = 0.3 + i * ancho
        palabras = re.sub(r"(?<!^)(?=[A-Z][a-z])", " ", nombre).split()  # una palabra por línea
        caja(ax, x, 2.2, ancho - 0.15, 1.9, "", palabras + [f"({nota})"], VERDE if i else NARANJA)
        flecha(ax, x + (ancho - 0.15) / 2, 4.1, 8.0, 4.4)
    nietos = ["UsuarioNoExistente\nException", "ContrasenaIncorrecta\nException\n(IntentosRestantes)", "CuentaBloqueada\nException"]
    for i, nombre in enumerate(nietos):
        x = 0.3 + i * 2.3
        caja(ax, x, 0.2, 2.15, 1.5, "", [nombre], NARANJA)
        flecha(ax, x + 1.07, 1.7, 0.3 + (ancho - 0.15) / 2, 2.2)
    ax.text(7.5, 0.9, "Las tres excepciones del foro S6 (naranja) heredan de AutenticacionException:\n"
                      "un solo catch captura cualquier error de ingreso y otro específico distingue la cuenta bloqueada.",
            fontsize=8, color=AZUL, va="center")
    ax.set_title("Figura 11. Jerarquía de excepciones propias (Excepciones/)", fontsize=10.5, color=AZUL, pad=4)
    fig.tight_layout()
    fig.savefig(DESTINO / "jerarquia_excepciones.png", dpi=170)
    plt.close(fig)


if __name__ == "__main__":
    DESTINO.mkdir(parents=True, exist_ok=True)
    arquitectura()
    excepciones()
    print("Diagramas generados en", DESTINO.relative_to(RAIZ))
