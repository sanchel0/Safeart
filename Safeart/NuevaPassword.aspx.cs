using BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class NuevaPassword : BasePage
    {
        private string tokenActual = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            tokenActual = Request.QueryString["token"];

            if (string.IsNullOrEmpty(tokenActual))
            {
                MostrarError("El enlace de recuperación es inválido o no existe.");
                return;
            }

            if (!IsPostBack)
            {
                try
                {
                    var dvBll = new DigitoVerificadorBLL();
                    if (dvBll.HayInconsistencias())
                    {
                        Response.Redirect("~/Mantenimiento.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                        return;
                    }
                }
                catch (Exception)
                {
                    Response.Redirect("~/Mantenimiento.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                string emailAsociado = HttpRuntime.Cache[tokenActual] as string;
                if (string.IsNullOrEmpty(emailAsociado))
                {
                    MostrarError("El enlace de recuperación ha expirado o ya fue utilizado.");
                }
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                tokenActual = Request.QueryString["token"];
                string emailAsociado = HttpRuntime.Cache[tokenActual] as string;

                if (string.IsNullOrEmpty(emailAsociado))
                {
                    MostrarError("El enlace ha expirado. Debe solicitar uno nuevo.");
                    return;
                }

                string nuevaPass = txtPassword.Text.Trim();

                // 3. Llamar a la BLL para actualizar la contraseña en la BD usando el email asociado
                UsuarioBLL bll = new UsuarioBLL();
                bll.ActualizarPassword(emailAsociado, nuevaPass);

                // 4. INVALIDAR EL TOKEN: Borrarlo de la caché para que nunca jamás pueda reutilizarse
                HttpRuntime.Cache.Remove(tokenActual);

                // Mostrar éxito y ocultar formulario
                pnlFormulario.Visible = false;
                lblExito.Text = Traducir("¡Contraseña actualizada con éxito! Ya puede iniciar sesión.");
                lblExito.Visible = true;
            }
            catch (Exception ex)
            {
                string mensajeTraducido = TraducirError(ex.Message);
                lblError.Text = Traducir("Error al actualizar: ") + mensajeTraducido;
                lblError.Visible = true;
            }
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = Traducir(mensaje);
            lblError.Visible = true;
            pnlFormulario.Visible = false; // Oculta los inputs para evitar que intenten enviar datos
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx", false);
        }
    }
}