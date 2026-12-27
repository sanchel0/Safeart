using Microsoft.Win32;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UI;

namespace Safeart
{
    public partial class Index : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //CargarDatosUsuario();
            if (!IsPostBack)
            {
                // Verificamos si el usuario ya está logueado usando tu SessionManager
                if (SessionManager.IsLogged)
                {
                    // Ocultamos los botones de Registro y Login
                    btnRegistro.Visible = false;
                    btnLogin.Visible = false;
                }
            }
        }

        private void CargarDatosUsuario()
        {
            // Valida si existe una sesión activa
            /*if (SessionManager.User != null)
            {
                litUsername.Text = SessionManager.User.Username;
                litRol.Text = SessionManager.User.NombreRol;
            }
            else
            {
                // Oculta el contenedor si no hay sesión activa
                pnlUser.Visible = false;
            }*/
        }
    }
}