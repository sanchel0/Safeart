using BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class RestablecerPassword : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                bool res = new DigitoVerificadorBLL().HayInconsistencias();
                if (res)
                {
                    Response.Redirect("~/Mantenimiento.aspx", false);
                    Context.ApplicationInstance.CompleteRequest(); // Importante para cortar la ejecución actual
                    return;
                }
            }
            // Ocultar mensajes al recargar la página
            lblError.Visible = false;
            lblExito.Visible = false;
        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            // Validar que las validaciones de los controles en pantalla pasaron
            if (!Page.IsValid) return;

            try
            {
                string email = txtEmail.Text.Trim();

                UsuarioBLL bll = new UsuarioBLL();

                string urlBase = Request.Url.GetLeftPart(UriPartial.Authority)
                 + ResolveUrl("~/");
                //string urlBase = "https://localhost:44377/";
                // La BLL procesa el envío y nos devuelve el token generado
                string tokenGenerado = bll.GenerarYEnviarEnlaceRecuperacion(email, urlBase);

                // LA UI MANEJA LA CACHÉ: Guarda el token asociado al email por 15 minutos
                HttpRuntime.Cache.Insert(
                    tokenGenerado,
                    email,
                    null,
                    DateTime.Now.AddMinutes(15),
                    System.Web.Caching.Cache.NoSlidingExpiration
                );

                // Mostrar éxito
                lblExito.Text = Traducir("Se ha enviado un enlace de recuperación a su correo electrónico.");
                lblExito.Visible = true;
                txtEmail.Enabled = false;
                btnEnviar.Enabled = false;
            }
            catch (Exception ex)
            {
                // Manejo defensivo utilizando TraducirError para procesar la excepción
                lblError.Text = TraducirError(ex.Message);
                lblError.Visible = true;
            }
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx", false);
        }
    }
}