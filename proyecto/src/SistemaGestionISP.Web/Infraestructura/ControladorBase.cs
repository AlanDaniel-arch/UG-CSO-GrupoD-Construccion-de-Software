// Archivo:   Infraestructura/ControladorBase.cs
// Propósito: Comportamiento común de los controladores de módulos: ejecutar una operación de un formulario y
//            convertir las excepciones del dominio en mensajes junto al campo que hay que corregir.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using Microsoft.AspNetCore.Mvc;
using SistemaGestionISP.Excepciones;

namespace SistemaGestionISP.Web.Infraestructura
{
    /// <summary>
    /// Base de los controladores de M1–M4. Primer nivel de la captura por niveles: los errores que el usuario puede
    /// corregir (validación, reglas de negocio, duplicados, referencia inexistente) vuelven al formulario con su
    /// mensaje; los demás (sin permiso, base de datos caída, errores inesperados) siguen hacia
    /// <see cref="FiltroExcepciones"/>.
    /// </summary>
    public abstract class ControladorBase : Controller
    {
        /// <summary>
        /// Ejecuta la operación y devuelve <c>true</c> si terminó bien. Si el dominio la rechaza, agrega el mensaje
        /// al <c>ModelState</c> (junto al campo, si se conoce) y devuelve <c>false</c>.
        /// </summary>
        /// <param name="operacion">Llamada al servicio.</param>
        /// <param name="campos">Traducción del nombre de campo del dominio («Correo») a la propiedad del formulario.</param>
        /// <returns><c>true</c> si la operación se completó.</returns>
        protected bool Ejecutar(Action operacion, IReadOnlyDictionary<string, string>? campos = null)
        {
            ArgumentNullException.ThrowIfNull(operacion);
            try
            {
                operacion();
                return true;
            }
            catch (ValidacionException ex)
            {
                ModelState.AddModelError(Propiedad(ex.Campo, campos), ex.Message);
            }
            catch (RegistroDuplicadoException ex)
            {
                ModelState.AddModelError(Propiedad(ex.Campo, campos), ex.Message);
            }
            catch (ClienteDuplicadoException ex)
            {
                ModelState.AddModelError(Propiedad("Cédula o RUC", campos), ex.Message);
            }
            catch (ReglaNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (RegistroNoEncontradoException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            return false;
        }

        /// <summary>Guarda el mensaje de confirmación que se muestra después de redirigir (RNF-01).</summary>
        /// <param name="mensaje">Texto de la confirmación.</param>
        protected void Confirmar(string mensaje) => TempData["Exito"] = mensaje;

        private static string Propiedad(string campoDominio, IReadOnlyDictionary<string, string>? campos) =>
            campos is not null && campos.TryGetValue(campoDominio, out var propiedad) ? propiedad : string.Empty;
    }
}
