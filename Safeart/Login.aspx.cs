using BE;
using BLL;
using Services;
using Services.Exceptions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class Login : BasePage
    {
        /*private static int loginAttempts = 0;
        private const int maxLoginAttempts = 3;*/
        UsuarioBLL usuarioBLL = new UsuarioBLL();
        UsuarioBE usuarioBE;
        DigitoVerificadorBLL dv;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Evitar que el navegador guarde en caché la página de login
            /*Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
            Response.Cache.SetNoStore();*/

            //Helper.ResetearPasswords();
            //Helper.ActualizarCorreos();
            //Helper.MigrarUsernamesAEncriptado();
            //Helper.MigrarTodosLosDatosFiscales();

            if (SessionManager.IsLogged)
                Response.Redirect("Index.aspx", false);

            if (!IsPostBack)
            {
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;

                bool esEmergencia =
                    username == ConfigurationManager.AppSettings["EmergencyUser"]
                    && CryptoManager.Hash(password) == ConfigurationManager.AppSettings["EmergencyPassword"];

                bool esWebmaster =
                    username == ConfigurationManager.AppSettings["WebmasterUser"]
                    && CryptoManager.Hash(password) == ConfigurationManager.AppSettings["WebmasterPassword"];

                dv = new DigitoVerificadorBLL();
                bool hayProblemas = dv.HayInconsistencias();

                if (dv.BaseDatosEliminada)
                {
                    // Sin BD: solo el usuario de emergencia
                    if (esEmergencia)
                        EntrarAReparacion(username);
                    else
                        lblMensaje.Text = Traducir("Vuelva más tarde, el sistema no está disponible por el momento.");
                }
                else if (esEmergencia)
                {
                    lblMensaje.Text = Traducir("El usuario de contingencia solo está habilitado ante fallas del sistema.");
                }
                else if (hayProblemas)
                {
                    // BD existente pero inconsistente: solo el webmaster
                    if (esWebmaster)
                        EntrarAReparacion(username);
                    else
                        lblMensaje.Text = Traducir("Vuelva más tarde, el sistema no está disponible por el momento.");
                }
                else
                {
                    // Flujo Normal de Operación (BD Sana + Usuario Normal):
                    UsuarioBE user = usuarioBLL.Login(username, txtPassword.Text);
                    Session["User"] = user;
                    Response.Redirect("Index.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                }
            }
            catch (DVException ex)
            {
                // 5. Si VerifyDV LANZÓ Excepción (La BD está CORRUPTA):
                if (ex.ErrorType == DVErrorType.EmergencyUser && SessionManager.IsLogged)
                {
                    lblMensaje.Text = Traducir("Datos inconsistentes.");
                    Session["Inconsistencias"] = dv.Inconsistencias;
                    Session["BdEliminada"] = dv.BaseDatosEliminada; 
                    Session["EmergencyUsername"] = txtUsername.Text.Trim();
                    // Redirigir a la pantalla de reparación
                    Response.Redirect("Reparacion.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                // Si la BD está corrupta y NO es el usuario de contingencia
                lblMensaje.Text = Traducir("Vuelva más tarde, el sistema no está disponible por el momento.");
            }
            catch (LoginException ex)
            {
                lblMensaje.Text = TraducirError(ex.ErrorType.ToString());

                switch (ex.ErrorType)
                {
                    case LoginErrorType.SessionAlreadyStarted:
                        EventoBLL.Insert(Operacion.SesionYaIniciada, txtUsername.Text);
                        break;

                    case LoginErrorType.InvalidUsername:
                        break;

                    case LoginErrorType.InvalidPassword:
                        EventoBLL.Insert(Operacion.ContrasenaInvalida, txtUsername.Text);
                        break;

                    case LoginErrorType.MaxLoginAttemptsExceeded:
                        EventoBLL.Insert(Operacion.MaximoIntentosLoginSuperado, txtUsername.Text);
                        break;

                    case LoginErrorType.UserBlocked:
                        EventoBLL.Insert(Operacion.UsuarioBloqueado, txtUsername.Text);
                        break;

                    case LoginErrorType.UserInactive:
                        EventoBLL.Insert(Operacion.UsuarioInactivo, txtUsername.Text);
                        break;
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = TraducirError(ex.Message);
            }
            finally
            {
                lblMensaje.Visible = true;
            }
        }

        private void EntrarAReparacion(string username)
        {
            UsuarioBE usuario = new UsuarioBE
            {
                Username = username,
                Activo = true,
                Bloqueo = false,
                Rol = dv.BaseDatosEliminada
                    ? usuarioBLL.CrearRolContingencia()
                    : usuarioBLL.CrearRolWebmaster()
            };
            SessionManager.Login(usuario);

            Session["Inconsistencias"] = dv.Inconsistencias;
            Session["BdEliminada"] = dv.BaseDatosEliminada;
            Session["EmergencyUsername"] = username;

            Response.Redirect("Reparacion.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void lnkOlvidasteClave_Click(object sender, EventArgs e)
        {
            //Response.Redirect("RecuperarPassword.aspx");
        }
    }
}