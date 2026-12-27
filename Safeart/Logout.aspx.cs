using BLL;
using Safeart;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UI
{
    public partial class Logout : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!SessionManager.IsLogged)
            {
                Response.Redirect("Login.aspx");
                return;
            }
        }

        protected void btnConfirmarLogout_Click(object sender, EventArgs e)
        {
            UsuarioBLL.Logout();
            Response.Redirect("Login.aspx", false);
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("Index.aspx", false);
        }
    }
}