using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using BE;
using BLL;
using Services;

namespace Safeart
{
    public partial class ListadoUsuarios : BasePage
    {
        private UsuarioBLL usuarioBLL = new UsuarioBLL();

        protected override Patente? PatenteRequerida => Patente.GestionUsuarios;

        // Mensaje traducido, escapado para ir dentro de un string JS entre comillas simples
        protected string ScriptConfirmarDesactivar
        {
            get
            {
                string msg = Traducir("¿Está seguro de que desea desactivar este usuario?")
                                .Replace("\\", "\\\\").Replace("'", "\\'");
                return "return saConfirmar(this, '" + msg + "');";
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            ctrlConfirmar.Titulo = Traducir("Confirmar acción");
            ctrlConfirmar.TextoAceptar = Traducir("Aceptar");
            ctrlConfirmar.TextoCancelar = Traducir("Cancelar");
            gvUsuarios.EmptyDataText = Traducir("No hay usuarios registrados o no cumplen con los filtros de búsqueda.");
            if (!IsPostBack)
            {
                //gvUsuarios.RowCreated += gvUsuarios_RowCreated;

                if (Session["MsgExito"] != null)
                {
                    lblExito.Text = Server.HtmlEncode(Session["MsgExito"].ToString());
                    lblExito.Visible = true;
                    Session.Remove("MsgExito");
                }

                CargarRoles(); 
                CargarUsuarios();
            }
        }

        private void CargarUsuarios()
        {
            try
            {
                IEnumerable<UsuarioBE> usuarios = usuarioBLL.GetAll();

                if (ddlFiltroActivo.SelectedValue != "")
                {
                    bool activo = ddlFiltroActivo.SelectedValue == "1";
                    usuarios = usuarios.Where(u => u.Activo == activo);
                }

                if (ddlFiltroBloqueo.SelectedValue != "")
                {
                    bool bloqueado = ddlFiltroBloqueo.SelectedValue == "1";
                    usuarios = usuarios.Where(u => u.Bloqueo == bloqueado);
                }

                if (ddlFiltroRol.SelectedValue != "")
                {
                    usuarios = usuarios.Where(u => u.NombreRol == ddlFiltroRol.SelectedValue);
                }

                gvUsuarios.DataSource = usuarios.ToList();
                gvUsuarios.DataBind();
            }
            catch (Exception ex)
            {
                lblError.Text = Server.HtmlEncode(TraducirError(ex.Message));
                lblError.Visible = true;
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            ddlFiltroActivo.SelectedIndex = 0;
            ddlFiltroBloqueo.SelectedIndex = 0;
            ddlFiltroRol.SelectedIndex = 0;
            CargarUsuarios();
        }

        // Llena el dropdown de roles con los roles que realmente tienen los usuarios
        private void CargarRoles()
        {
            try
            {
                var roles = usuarioBLL.GetAll()
                    .Select(u => u.NombreRol)
                    .Where(r => !string.IsNullOrEmpty(r))
                    .Distinct()
                    .OrderBy(r => r)
                    .ToList();

                ddlFiltroRol.Items.Clear();
                ddlFiltroRol.Items.Add(new ListItem(Traducir("Todos"), ""));
                foreach (var rol in roles)
                    ddlFiltroRol.Items.Add(new ListItem(Traducir(rol), rol)); // se ve traducido, el valor queda original
            }
            catch (Exception ex)
            {
                lblError.Text = Server.HtmlEncode(TraducirError(ex.Message));
                lblError.Visible = true;
            }
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            Response.Redirect("FormUsuario.aspx", false);
        }

        protected void gvUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Modificar" && e.CommandName != "Desactivar" && e.CommandName != "Activar") return;

            if (e.CommandName == "Modificar")
            {
                Response.Redirect("FormUsuario.aspx?id=" + e.CommandArgument, false);
                return;
            }

            try
            {
                int idUsuario = int.Parse(e.CommandArgument.ToString());
                UsuarioBE usuario = usuarioBLL.GetAll().FirstOrDefault(u => u.ID == idUsuario);

                if (usuario == null)
                {
                    lblError.Text = Server.HtmlEncode(Traducir("El usuario seleccionado no existe."));
                    lblError.Visible = true;
                    return;
                }

                if (e.CommandName == "Desactivar")
                {
                    if (!usuario.Activo)
                    {
                        lblError.Text = Server.HtmlEncode(Traducir("El usuario ya está inactivo."));
                        lblError.Visible = true;
                        return;
                    }

                    usuarioBLL.DesactivarUsuario(usuario);
                    Session["MsgExito"] = Traducir("Usuario desactivado correctamente.");
                }
                else // Activar
                {
                    if (usuario.Activo)
                    {
                        lblError.Text = Server.HtmlEncode(Traducir("El usuario ya está activo."));
                        lblError.Visible = true;
                        return;
                    }

                    usuarioBLL.ActivarUsuario(usuario);
                    Session["MsgExito"] = Traducir("Usuario activado correctamente.");
                }

                Response.Redirect("ListadoUsuarios.aspx", false);
            }
            catch (Exception ex)
            {
                lblError.Text = Server.HtmlEncode(TraducirError(ex.Message));
                lblError.Visible = true;
            }
        }

        // Traduce el nombre del rol en cada fila de la grilla
        // Traduce el rol y los botones de cada fila de la grilla
        protected void gvUsuarios_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            UsuarioBE usuario = (UsuarioBE)e.Row.DataItem;

            // Columna 4 = Rol (0 Usuario, 1 Nombre, 2 Apellido, 3 Correo, 4 Rol)
            if (!string.IsNullOrEmpty(usuario.NombreRol))
                e.Row.Cells[4].Text = Server.HtmlEncode(Traducir(usuario.NombreRol));

            // Botón Editar
            Button btnEditar = (Button)e.Row.FindControl("btnEditar");
            if (btnEditar != null)
                btnEditar.Text = Traducir("Editar");

            // Botón Activar / Desactivar (solo cambia el texto visible, el CommandName queda en español)
            Button btnEstado = (Button)e.Row.FindControl("btnEstado");
            if (btnEstado != null)
                btnEstado.Text = Traducir(usuario.Activo ? "Desactivar" : "Activar");
        }

        protected void gvUsuarios_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                foreach (TableCell cell in e.Row.Cells)
                {
                    // Si el encabezado tiene controles hijos (como LinkButtons de ordenamiento si los tuviera)
                    if (cell.HasControls())
                    {
                        foreach (Control ctrl in cell.Controls)
                        {
                            if (ctrl is LinkButton lb)
                            {
                                lb.Text = Traducir(lb.Text);
                            }
                        }
                    }
                    else if (!string.IsNullOrEmpty(cell.Text))
                    {
                        // Traduce el texto plano del encabezado usando el JSON
                        cell.Text = Traducir(cell.Text);
                    }
                }
            }
        }
    }
}