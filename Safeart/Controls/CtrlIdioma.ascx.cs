using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Safeart
{
    public class IdiomaEventArgs : EventArgs
    {
        public Language Idioma { get; }
        public IdiomaEventArgs(Language idioma) { Idioma = idioma; }
    }

    public partial class CtrlIdioma : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // SOLUCIÓN: Solo sincronizamos el combo al cargar la página por primera vez.
            // Si es un PostBack (el usuario cambió el combo), dejamos que conserve el valor seleccionado.
            if (!IsPostBack)
            {
                Language actual = SessionManager.Language;
                var item = ddlIdioma.Items.FindByValue(actual.ToString());
                if (item != null)
                {
                    ddlIdioma.SelectedValue = item.Value;
                }
            }
        }

        protected void ddlIdioma_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Obtenemos el nuevo idioma elegido en el DropDownList
            Language nuevoIdioma = (Language)Enum.Parse(typeof(Language), ddlIdioma.SelectedValue);

            // 1. Guardar en la sesión unificada (esto funciona en memoria sin tocar la BD)
            SessionManager.Language = nuevoIdioma;

            // 2. Verificar que esté logueado Y que NO sea el usuario de contingencia
            string emergencyUser = ConfigurationManager.AppSettings["EmergencyUser"];
            bool esContingencia = SessionManager.User != null &&
                                  string.Equals(SessionManager.User.Username, emergencyUser, StringComparison.OrdinalIgnoreCase);

            if (SessionManager.IsLogged && !esContingencia)
            {
                UsuarioBLL usuarioBLL = new UsuarioBLL();
                usuarioBLL.Update(SessionManager.User);
                EventoBLL.Insert(Operacion.CambiarIdioma);
            }

            // 3. Ejecutar el Patrón Observer de forma directa y global
            LanguageManager.Instance.ChangeLanguage(nuevoIdioma);

            // 4. Recarga limpia de la página para aplicar las traducciones
            string destino = Request.RawUrl;

            // Si estamos en la página de error 404 (IIS agrega "?404;url"), no se redirige a esa URL inexistente
            if (Page is NotFound)
                destino = "~/NotFound.aspx";

            Response.Redirect(destino, true);
        }
    }
}