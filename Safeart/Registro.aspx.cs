using BE;
using BLL;
using System;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class Registro : BasePage
    {
        // Mismos nombres que los roles de la tabla Permisos
        private static readonly string[] RolesPermitidos = { "Artista", "Cliente" };
        private DatosFiscalesBLL cuentaPagoBLL = new DatosFiscalesBLL();
        private UsuarioBLL usuarioBLL = new UsuarioBLL();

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

                // Cargar Perfiles
                ddlPerfil.Items.Clear();
                ddlPerfil.Items.Add(new ListItem(Traducir("-- Seleccione un perfil --"), ""));
                foreach (var rol in RolesPermitidos)
                {
                    // Traduce el rol si existe en el JSON (ej: "Artista" / "Cliente")
                    string rolTraducido = Traducir(rol);
                    ddlPerfil.Items.Add(new ListItem(rolTraducido, rol));
                }

                ddlCondicionIVA.Items.Clear();
                ddlCondicionIVA.Items.Add(new ListItem(Traducir("-- Seleccione condición --"), ""));
                foreach (var c in DatosFiscalesBLL.Condiciones)
                    ddlCondicionIVA.Items.Add(new ListItem(Traducir(c), c));

                // Cargar Medios de Cuenta de Pago Dinámicos
                CargarMediosPago();
            }
        }

        protected void cvCuit_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = DatosFiscalesBLL.CuitValido(DatosFiscalesBLL.NormalizarCuit(args.Value));
        }

        protected void cvCbuAlias_ServerValidate(object source, ServerValidateEventArgs args)
        {
            // Solo se exige si el perfil elegido es Artista
            if (ddlPerfil.SelectedValue != "Artista") { args.IsValid = true; return; }
            args.IsValid = DatosFiscalesBLL.CbuAliasValido(args.Value);
        }

        private void CargarMediosPago()
        {
            /*ddlTipoCuenta.Items.Clear();
            ddlTipoCuenta.Items.Add(new ListItem("-- Seleccione medio --", ""));
            ddlTipoCuenta.Items.Add(new ListItem("Alias de Mercado Pago", "Alias"));
            ddlTipoCuenta.Items.Add(new ListItem("CVU Bancario / Virtual (22 dígitos)", "CVU"));
            ddlTipoCuenta.Items.Add(new ListItem("Correo electrónico (PayPal)", "Email"));*/
        }

        protected void cvValorCuenta_ServerValidate(object source, ServerValidateEventArgs args)
        {
            /*string tipo = ddlTipoCuenta.SelectedValue;
            string valor = args.Value != null ? args.Value.Trim() : string.Empty;

            if (string.IsNullOrEmpty(tipo) || string.IsNullOrEmpty(valor))
            {
                args.IsValid = false;
                return;
            }

            switch (tipo)
            {
                case "CVU":
                    if (!Regex.IsMatch(valor, @"^\d{22}$"))
                    {
                        cvValorCuenta.ErrorMessage = "El CVU/CBU debe contener exactamente 22 dígitos numéricos.";
                        args.IsValid = false;
                    }
                    break;

                case "Email":
                    if (!Regex.IsMatch(valor, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    {
                        cvValorCuenta.ErrorMessage = "Ingrese un correo electrónico válido para PayPal.";
                        args.IsValid = false;
                    }
                    break;

                case "Alias":
                    if (!Regex.IsMatch(valor, @"^[a-zA-Z0-9.\-_]{6,40}$"))
                    {
                        cvValorCuenta.ErrorMessage = "El Alias no es válido (ejemplo: usuario.mp).";
                        args.IsValid = false;
                    }
                    break;

                default:
                    cvValorCuenta.ErrorMessage = "Seleccione un tipo válido.";
                    args.IsValid = false;
                    break;
            }*/
        }

        protected void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                var usuario = new UsuarioBE
                {
                    Nombre = txtNombre.Text.Trim(),
                    Apellido = txtApellido.Text.Trim(),
                    Correo = txtEmail.Text.Trim(),
                    Username = txtUsername.Text.Trim(),
                    Password = txtContrasenia.Text
                };

                var datosFiscales = new DatosFiscalesBE
                {
                    CuitCuil = txtCuit.Text,
                    CondicionIVA = ddlCondicionIVA.SelectedValue,
                    RazonSocial = txtRazonSocial.Text.Trim(),
                    CbuAlias = ddlPerfil.SelectedValue == "Artista" ? txtCbuAlias.Text.Trim() : null
                };

                usuarioBLL.Registrar(usuario, ddlPerfil.SelectedValue, datosFiscales);

                // Buscar al usuario recién registrado en la BD para obtener su ID autoincremental
                UsuarioBE usuarioCreado = usuarioBLL.GetByUsername(usuario.Username);
                if (usuarioCreado == null || usuarioCreado.ID <= 0)
                {
                    throw new Exception("No se pudo recuperar el ID del usuario recién registrado.");
                }

                // 3. Registrar de manera conjunta su Cuenta de Pago / Reembolso con el ID obtenido
                //cuentaPagoBLL.GuardarCuentaPago(usuarioCreado.ID, ddlTipoCuenta.SelectedValue, txtValorCuenta.Text.Trim());

                Session["MsgExito"] = Traducir("Registro exitoso. Ya podés iniciar sesión.");
                Response.Redirect("Login.aspx", false);
            }
            catch (Exception ex)
            {
                string mensajeTraducido = TraducirError(ex.Message);
                lblError.Text = Server.HtmlEncode(mensajeTraducido);
                lblError.Visible = true;
            }
        }
    }
}