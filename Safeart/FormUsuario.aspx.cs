using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class FormUsuario : BasePage
    {
        private UsuarioBLL usuarioBLL = new UsuarioBLL();

        protected override Patente? PatenteRequerida => Patente.GestionUsuarios;

        // Id del usuario en edición (0 = alta)
        private int UsuarioIdActual
        {
            get { return ViewState["UsuarioId"] == null ? 0 : (int)ViewState["UsuarioId"]; }
            set { ViewState["UsuarioId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            bool res = new DigitoVerificadorBLL().HayInconsistencias();
            if (res)
            {
                Response.Redirect("~/Mantenimiento.aspx", false);
                Context.ApplicationInstance.CompleteRequest(); // Importante para cortar la ejecución actual
                return;
            }
            CargarRoles();

            string idQuery = Request.QueryString["id"];

            if (!string.IsNullOrEmpty(idQuery) && int.TryParse(idQuery, out int id))
            {
                litTituloForm.Text = Traducir("Modificar Usuario");
                btnGuardar.Text = Traducir("Guardar Cambios");
                pnlPassword.Visible = false;
                CargarDatosUsuario(id);
            }
            else
            {
                litTituloForm.Text = Traducir("Registrar Nuevo Usuario");
                UsuarioIdActual = 0;
                pnlPassword.Visible = true;
            }
        }

        // Todos los roles de la tabla Permisos (Tipo = 'Rol')
        private void CargarRoles()
        {
            ddlRol.Items.Clear();
            ddlRol.Items.Add(new ListItem(Traducir("-- Seleccione un rol --"), ""));

            foreach (var rol in new FamiliaBLL().GetAllRoles().Where(r => r.Activo).OrderBy(r => Traducir(r.Nombre)))
                ddlRol.Items.Add(new ListItem(Traducir(rol.Nombre), rol.Codigo.ToString())); // se ve traducido, el valor sigue siendo el código
        }

        private void CargarDatosUsuario(int id)
        {
            try
            {
                var usuario = usuarioBLL.GetById(id);

                if (usuario == null)
                {
                    Response.Redirect("ListadoUsuarios.aspx", false);
                    return;
                }

                UsuarioIdActual = usuario.ID;
                txtNombre.Text = usuario.Nombre;
                txtApellido.Text = usuario.Apellido;
                txtCorreo.Text = usuario.Correo;
                txtUsername.Text = usuario.Username;
                //txtUsername.Enabled = false; // Eventos referencia el username
                chkBloqueo.Checked = usuario.Bloqueo;
                chkActivo.Checked = usuario.Activo;

                var item = ddlRol.Items.FindByValue(usuario.Rol?.Codigo.ToString());
                if (item != null) ddlRol.SelectedValue = item.Value;

                MostrarEstructuraRol(ddlRol.SelectedValue);
            }
            catch (Exception ex)
            {
                MostrarError(TraducirError(ex.Message));
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                var rol = new FamiliaBLL().GetById(int.Parse(ddlRol.SelectedValue));
                if (rol == null)
                {
                    MostrarError(Traducir("El rol seleccionado no existe."));
                    return;
                }

                string correo = txtCorreo.Text.Trim();

                if (UsuarioIdActual == 0)
                {
                    // ===== ALTA =====
                    string username = txtUsername.Text.Trim();

                    if (string.IsNullOrWhiteSpace(txtPassword.Text))
                    {
                        MostrarError(Traducir("La contraseña inicial es obligatoria."));
                        return;
                    }
                    if (usuarioBLL.GetByUsername(username) != null)
                    {
                        MostrarError(Traducir("El nombre de usuario ya está en uso."));
                        return;
                    }
                    if (usuarioBLL.ExisteCorreo(correo))
                    {
                        MostrarError(Traducir("El correo ya está registrado."));
                        return;
                    }

                    var nuevo = new UsuarioBE
                    {
                        Nombre = txtNombre.Text.Trim(),
                        Apellido = txtApellido.Text.Trim(),
                        Correo = correo,
                        Username = username,
                        Password = txtPassword.Text, // Insert lo hashea
                        Rol = rol,
                        Bloqueo = chkBloqueo.Checked,
                        Activo = chkActivo.Checked
                    };

                    usuarioBLL.Insert(nuevo);
                    Session["MsgExito"] = Traducir("El usuario fue creado correctamente.");
                }
                else
                {
                    // ===== MODIFICACIÓN =====
                    // Se parte del usuario existente para no perder Password, Intentos ni Idioma
                    var usuario = usuarioBLL.GetById(UsuarioIdActual);
                    if (usuario == null)
                    {
                        MostrarError(Traducir("El usuario ya no existe."));
                        return;
                    }

                    // Si cambió el correo, que no pertenezca a otro usuario
                    if (!string.Equals(usuario.Correo, correo, StringComparison.OrdinalIgnoreCase)
                        && usuarioBLL.ExisteCorreo(correo))
                    {
                        MostrarError(Traducir("El correo ya está registrado."));
                        return;
                    }

                    string nuevoUsername = txtUsername.Text.Trim();

                    // Si cambió el username, que no pertenezca a otro usuario
                    if (!string.Equals(usuario.Username, nuevoUsername, StringComparison.Ordinal))
                    {
                        var existente = usuarioBLL.GetByUsername(nuevoUsername);
                        if (existente != null && existente.ID != usuario.ID)
                        {
                            MostrarError(Traducir("El nombre de usuario ya está en uso."));
                            return;
                        }
                    }

                    usuario.Nombre = txtNombre.Text.Trim();
                    usuario.Apellido = txtApellido.Text.Trim();
                    usuario.Username = nuevoUsername;
                    usuario.Correo = correo;
                    usuario.Rol = rol;
                    usuario.Bloqueo = chkBloqueo.Checked;
                    usuario.Activo = chkActivo.Checked;
                    if (!usuario.Bloqueo) usuario.Intentos = 0; // al desbloquear se reinician los intentos

                    usuarioBLL.Update(usuario);
                    Session["MsgExito"] = Traducir("El usuario fue modificado correctamente.");
                }

                Response.Redirect("ListadoUsuarios.aspx", false);
            }
            catch (Exception ex)
            {
                MostrarError(TraducirError(ex.Message));
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("ListadoUsuarios.aspx", false);
        }

        protected void ddlRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            MostrarEstructuraRol(ddlRol.SelectedValue);
        }

        // Arma el TreeView con la jerarquía del rol seleccionado (solo lectura)
        private void MostrarEstructuraRol(string codigoRol)
        {
            tvPermisos.Nodes.Clear();

            if (!int.TryParse(codigoRol, out int cod))
            {
                pnlEstructura.Visible = false;
                return;
            }

            try
            {
                PermisoCompuesto rol = new FamiliaBLL().GetById(cod);
                if (rol == null)
                {
                    pnlEstructura.Visible = false;
                    return;
                }

                tvPermisos.Nodes.Add(CrearNodo(rol, new HashSet<int>()));
                tvPermisos.ExpandAll();
                pnlEstructura.Visible = true;
            }
            catch (Exception ex)
            {
                pnlEstructura.Visible = false;
                MostrarError(TraducirError(ex.Message));
            }
        }

        // Recursivo. 'ruta' contiene los compuestos del camino actual para cortar ciclos.
        // Recursivo. 'ruta' contiene los compuestos del camino actual para cortar ciclos.
        private TreeNode CrearNodo(Permiso permiso, HashSet<int> ruta)
        {
            string nombre = Traducir(permiso.Nombre);           // ej: "GestionUsuarios" -> "User Management"
            string tipo = Traducir(permiso.Tipo.ToString());    // ej: "Patente" -> "Permission"

            var nodo = new TreeNode
            {
                Text = Server.HtmlEncode(nombre) +
                       " <span style='color:#6B7280; font-size:11px;'>(" + Server.HtmlEncode(tipo) + ")</span>",
                SelectAction = TreeNodeSelectAction.None,   // no clickeable
                Expanded = true
            };

            if (permiso is PermisoCompuesto)
            {
                ruta.Add(permiso.Codigo);

                // Primero roles/familias, después patentes directas (ordenadas por nombre traducido)
                foreach (Permiso hijo in permiso.Hijos.Where(h => h.Activo)
                                                      .OrderBy(h => h.Tipo == Tipo.Patente)
                                                      .ThenBy(h => Traducir(h.Nombre)))
                {
                    if (ruta.Contains(hijo.Codigo)) continue;   // evita recursión infinita
                    nodo.ChildNodes.Add(CrearNodo(hijo, ruta));
                }

                ruta.Remove(permiso.Codigo);
            }

            return nodo;
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = Server.HtmlEncode(mensaje);
            lblError.Visible = true;
        }
    }
}