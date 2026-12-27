using BE;
using BLL;
using Services;
using System;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class Perfil : BasePage
    {
        private UsuarioBLL usuarioBLL = new UsuarioBLL();
        private DatosFiscalesBLL datosFiscalesBLL = new DatosFiscalesBLL();

        //protected override Patente? PatenteRequerida => Patente.Perfil;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!SessionManager.IsLogged)
            {
                Response.Redirect("~/Login.aspx", true);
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
                    // Si falla la conexión porque la BD no existe o no está accesible,
                    // redirigimos a Mantenimiento en vez de romper con excepción no manejada.
                    Response.Redirect("~/Mantenimiento.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                ddlCondicionIVA.Items.Add(new ListItem(Traducir("-- Seleccione condición --"), ""));
                foreach (var c in DatosFiscalesBLL.Condiciones)
                    ddlCondicionIVA.Items.Add(new ListItem(Traducir(c), c));

                CargarDatosPerfil();

                btnEliminarCuenta.OnClientClick = "return confirm('" +
    Traducir("¿Estás seguro de que deseas desactivar tu cuenta? Perderás el acceso al sistema de forma permanente y no podrás volver a iniciar sesión.").Replace("'", "\\'") + "');";

                rfvNombre.ErrorMessage = Traducir("El nombre es obligatorio.");
                revNombre.ErrorMessage = Traducir("El nombre solo debe contener letras (sin números ni símbolos).");
                rfvApellido.ErrorMessage = Traducir("El apellido es obligatorio.");
                revApellido.ErrorMessage = Traducir("El apellido solo debe contener letras (sin números ni símbolos).");
                rfvUsername.ErrorMessage = Traducir("El nombre de usuario es obligatorio.");
                rfvCorreo.ErrorMessage = Traducir("El correo es obligatorio.");
                revCorreo.ErrorMessage = Traducir("Formato de correo inválido.");
                cvCuit.ErrorMessage = Traducir("El CUIT/CUIL no es válido.");
                rfvCondicionIVA.ErrorMessage = Traducir("Debe seleccionar la condición frente al IVA.");
                rfvRazonSocial.ErrorMessage = Traducir("La razón social es obligatoria.");
                rfvCbuAlias.ErrorMessage = Traducir("El CBU/Alias es obligatorio para artistas.");
                cvCbuAlias.ErrorMessage = Traducir("Ingresá un CBU (22 dígitos) o un alias válido (6 a 20 caracteres).");

                if (Session["MsgExitoPerfil"] != null)
                {
                    MostrarExito(Session["MsgExitoPerfil"].ToString());
                    Session.Remove("MsgExitoPerfil");
                }
            }
        }

        private void CargarMediosPago()
        {
            /*ddlTipoCuenta.Items.Clear();
            ddlTipoCuenta.Items.Add(new ListItem("-- Seleccione medio --", ""));
            ddlTipoCuenta.Items.Add(new ListItem("Alias de Mercado Pago", "Alias"));
            ddlTipoCuenta.Items.Add(new ListItem("CVU Bancario / Virtual (22 dígitos)", "CVU"));
            ddlTipoCuenta.Items.Add(new ListItem("Correo electrónico (PayPal)", "Email"));*/
        }

        private void CargarDatosPerfil()
        {
            try
            {
                if (SessionManager.IsLogged && SessionManager.User != null)
                {
                    int userId = SessionManager.User.ID;
                    UsuarioBE usuario = usuarioBLL.GetById(userId);

                    if (usuario != null)
                    {
                        bool esArtista = usuario.NombreRol == "Artista";
                        bool esClienteOArtista = esArtista || usuario.NombreRol == "Cliente";

                        pnlFiscalLectura.Visible = esClienteOArtista;
                        pnlFiscalEdicion.Visible = esClienteOArtista;
                        pnlCbuLectura.Visible = esArtista;
                        pnlCbuEdicion.Visible = esArtista;

                        if (esClienteOArtista)
                        {
                            DatosFiscalesBE fiscal = datosFiscalesBLL.Obtener(userId);
                            if (fiscal != null)
                            {
                                lblCuitVal.Text = Server.HtmlEncode(fiscal.CuitCuil);
                                lblIvaVal.Text = Server.HtmlEncode(Traducir(fiscal.CondicionIVA));
                                lblRazonVal.Text = Server.HtmlEncode(fiscal.RazonSocial);

                                txtCuit.Text = fiscal.CuitCuil;
                                txtCuit.Enabled = false;          // CUIT fijo
                                lblCuitFijo.Visible = true;
                                cvCuit.Enabled = false;
                                ddlCondicionIVA.SelectedValue = fiscal.CondicionIVA;
                                txtRazonSocial.Text = fiscal.RazonSocial;

                                if (esArtista)
                                {
                                    lblCbuVal.Text = string.IsNullOrEmpty(fiscal.CbuAlias)
                                        ? Traducir("No registrado")
                                        : Server.HtmlEncode(fiscal.CbuAlias);
                                    txtCbuAlias.Text = fiscal.CbuAlias;
                                }
                            }
                            else
                            {
                                // Usuario anterior a esta funcionalidad: puede cargarlos una única vez
                                lblCuitVal.Text = lblIvaVal.Text = lblRazonVal.Text = Traducir("No registrados");
                                if (esArtista) lblCbuVal.Text = Traducir("No registrado");
                            }
                        }
                        // Carga para la vista de lectura de datos personales
                        lblNombreVal.Text = Server.HtmlEncode(usuario.Nombre + " " + usuario.Apellido);
                        lblUsernameVal.Text = Server.HtmlEncode(usuario.Username);
                        lblEmailVal.Text = Server.HtmlEncode(usuario.Correo);
                        lblPerfilVal.Text = Server.HtmlEncode(Traducir(usuario.NombreRol));

                        txtNombre.Text = usuario.Nombre;
                        txtApellido.Text = usuario.Apellido;
                        txtUsername.Text = usuario.Username;
                        txtCorreo.Text = usuario.Correo;
                    }
                }
                else
                {
                    Response.Redirect("Login.aspx", false);
                }
            }
            catch (Exception)
            {
                MostrarError(Traducir("Se produjo un error al cargar la información del perfil."));
            }
        }

        protected void cvCuit_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = DatosFiscalesBLL.CuitValido(DatosFiscalesBLL.NormalizarCuit(args.Value));
        }

        protected void cvCbuAlias_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = DatosFiscalesBLL.CbuAliasValido(args.Value);
        }

        protected void btnEliminarCuenta_Click(object sender, EventArgs e)
        {
            try
            {
                if (SessionManager.IsLogged && SessionManager.User != null)
                {
                    int userId = SessionManager.User.ID;
                    UsuarioBE usuarioActual = usuarioBLL.GetById(userId);

                    if (usuarioActual != null)
                    {
                        // Ejecuta la baja lógica, registra el evento y actualiza el dígito verificador (según tu BLL)
                        usuarioBLL.EliminarCuenta(usuarioActual);

                        // Cierra la sesión activa del usuario
                        SessionManager.Logout();
                        Session.Clear();
                        Session.Abandon();

                        // Redirige al login con un mensaje o directamente
                        Response.Redirect("Login.aspx", true);
                    }
                }
                else
                {
                    Response.Redirect("Login.aspx", true);
                }
            }
            catch (Exception ex)
            {
                MostrarError(TraducirError(ex.Message));
                pnlEdicion.Visible = false;
                pnlLectura.Visible = true;
            }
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

        protected void btnMostrarEdicion_Click(object sender, EventArgs e)
        {
            pnlLectura.Visible = false;
            pnlEdicion.Visible = true;
            OcultarMensajes();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            pnlEdicion.Visible = false;
            pnlLectura.Visible = true;
            OcultarMensajes();
            CargarDatosPerfil(); // Restablece los valores originales si cancela
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!SessionManager.IsLogged)
            {
                Response.Redirect("~/Login.aspx", true);
                return;
            }

            if (!Page.IsValid) return;

            try
            {
                int userId = SessionManager.User.ID;
                UsuarioBE usuarioActual = usuarioBLL.GetById(userId);

                if (usuarioActual == null)
                {
                    throw new Exception("No se encontró el usuario en la sesión actual.");
                }

                // 1. Validar si cambió el Username y ya está en uso por otro usuario
                string nuevoUsername = txtUsername.Text.Trim();
                if (usuarioActual.Username != nuevoUsername)
                {
                    UsuarioBE existente = usuarioBLL.GetByUsername(nuevoUsername);
                    if (existente != null)
                    {
                        throw new Exception("El nombre de usuario ya está en uso por otra cuenta.");
                    }
                }

                // 2. Validar si cambió el Correo y ya está registrado en otro usuario
                string nuevoCorreo = txtCorreo.Text.Trim();
                if (usuarioActual.Correo != nuevoCorreo)
                {
                    if (usuarioBLL.ExisteCorreo(nuevoCorreo))
                    {
                        throw new Exception("El correo electrónico ya se encuentra registrado.");
                    }
                }

                // 3. Asignar los nuevos valores personales permitidos
                usuarioActual.Nombre = txtNombre.Text.Trim();
                usuarioActual.Apellido = txtApellido.Text.Trim();
                usuarioActual.Username = nuevoUsername;
                usuarioActual.Correo = nuevoCorreo;

                // 4. Actualizar usuario y cuenta de pago en conjunto
                usuarioBLL.Update(usuarioActual);
                //cuentaPagoBLL.GuardarCuentaPago(userId, ddlTipoCuenta.SelectedValue, txtValorCuenta.Text.Trim());

                if (pnlFiscalEdicion.Visible)
                {
                    bool esArtista = usuarioActual.NombreRol == "Artista";

                    datosFiscalesBLL.Modificar(userId, new DatosFiscalesBE
                    {
                        CuitCuil = txtCuit.Text,
                        CondicionIVA = ddlCondicionIVA.SelectedValue,
                        RazonSocial = txtRazonSocial.Text.Trim(),
                        CbuAlias = esArtista ? txtCbuAlias.Text.Trim() : null
                    }, esArtista);
                }

                // Refrescar la sesión activa con los datos nuevos del usuario
                SessionManager.Login(usuarioActual);

                // Redirección PRG (Post-Redirect-Get) para evitar reenvío de formulario
                Session["MsgExitoPerfil"] = Traducir("¡Perfil actualizado con éxito!");
                Response.Redirect(Request.RawUrl, false);
            }
            catch (Exception ex)
            {
                string mensajeTraducido = TraducirError(ex.Message);
                MostrarError(mensajeTraducido);
                pnlLectura.Visible = false;
                pnlEdicion.Visible = true; // Mantiene el panel abierto si ocurre un error
            }
        }

        protected void btnCambiarClave_Click(object sender, EventArgs e)
        {
            Response.Redirect("CambiarClave.aspx", false);
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = Server.HtmlEncode(mensaje);
            lblError.Visible = true;
            lblExito.Visible = false;
        }

        private void MostrarExito(string mensaje)
        {
            lblExito.Text = Server.HtmlEncode(mensaje);
            lblExito.Visible = true;
            lblError.Visible = false;
        }

        private void OcultarMensajes()
        {
            lblError.Visible = false;
            lblExito.Visible = false;
        }
    }
}