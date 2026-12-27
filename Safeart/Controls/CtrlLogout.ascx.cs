using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class CtrlLogout : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnConfirmarLogout_Click(object sender, EventArgs e)
        {
            try
            {
                UsuarioBLL.Logout();
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                lblError.Text = Server.HtmlEncode(ex.Message);
                lblError.Visible = true;
                // Reabrir el modal para mostrar el error
                modalLogout.Attributes["class"] = "sa-modal-overlay sa-modal-open";
            }
        }

        protected string Traducir(string key)
        {
            return TranslationService.Translate(key);
        }

        protected string TraducirError(string exceptionMessage)
        {
            string traduccion = Traducir(exceptionMessage);

            if (traduccion == exceptionMessage)
            {
                string errorGenerico = Traducir("unexpectedError");
                return errorGenerico == "unexpectedError"
                    ? "Ocurrió un error inesperado en el sistema."
                    : errorGenerico;
            }

            return traduccion;
        }
    }
}