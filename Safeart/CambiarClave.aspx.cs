using BE;
using BLL;
using Services;
using System;
using System.Web.UI;

namespace Safeart
{
    public partial class CambiarClave : BasePage
    {
        private UsuarioBLL usuarioBLL = new UsuarioBLL();

        //protected override Patente? PatenteRequerida => Patente.Perfil;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!SessionManager.IsLogged)
                {
                    Response.Redirect("Login.aspx", false);
                }
            }
        }

        protected void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                int usuarioId = SessionManager.User.ID;
                string claveActual = txtClaveActual.Text;
                string nuevaClave = txtNuevaClave.Text;

                // Llamada a la BLL para validar la clave actual y persistir la nueva
                usuarioBLL.CambiarClave(usuarioId, claveActual, nuevaClave);

                // Mensaje de éxito almacenado en sesión para redirigir de forma limpia (PRG)
                Session["MsgExitoPerfil"] = Traducir("¡Contraseña actualizada con éxito!");
                Response.Redirect("Perfil.aspx", false);
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("Perfil.aspx", false);
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = Server.HtmlEncode(TraducirError(mensaje));
            lblError.Visible = true;
            lblExito.Visible = false;
        }
    }
}