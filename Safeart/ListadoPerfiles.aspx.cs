using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class ListadoPerfiles : BasePage
    {
        private PermisoBLL permisoBLL = new PermisoBLL();
        private FamiliaBLL familiaBLL = new FamiliaBLL();

        // Datos que necesita cada tarjeta
        private class PerfilVista
        {
            public int Codigo { get; set; }
            public string Nombre { get; set; }
            public string Tipo { get; set; }      // texto traducido, solo para mostrar
            public string TipoClave { get; set; } // "rol" o "familia", para la lógica
            public bool Activo { get; set; }
            public List<Permiso> Hijos { get; set; }
        }

        protected string ScriptConfirmarDesactivar
        {
            get
            {
                string msg = Traducir("¿Está seguro de que desea desactivar este perfil?")
                                .Replace("\\", "\\\\").Replace("'", "\\'");
                return "return saConfirmar(this, '" + msg + "');";
            }
        }

        protected override Patente? PatenteRequerida => Patente.GestionPerfiles;

        protected void Page_Load(object sender, EventArgs e)
        {
            ctrlConfirmar.Titulo = Traducir("Confirmar acción");
            ctrlConfirmar.TextoAceptar = Traducir("Aceptar");
            ctrlConfirmar.TextoCancelar = Traducir("Cancelar");

            if (!IsPostBack)
            {
                foreach (ListItem item in ddlFiltro.Items)
                {
                    item.Text = Traducir(item.Text);
                }
                CargarPerfiles("Todos");
            }
        }

        private void CargarPerfiles(string filtro)
        {
            try
            {
                var lista = new List<PerfilVista>();

                if (filtro == "Todos" || filtro == "Rol")
                    lista.AddRange(permisoBLL.GetAllRoles().Select(r => CrearVista(r, "rol", "Rol")));

                if (filtro == "Todos" || filtro == "Familia")
                    lista.AddRange(permisoBLL.GetAllFamilias().Select(f => CrearVista(f, "familia", "Familia")));

                rptPerfiles.DataSource = lista;
                rptPerfiles.DataBind();

                lblVacio.Text = Traducir("No hay perfiles para mostrar.");
                lblVacio.Visible = lista.Count == 0;
            }
            catch (Exception ex)
            {
                lblError.Text = TraducirError(ex.Message);
                lblError.Visible = true;
            }
        }

        private PerfilVista CrearVista(PermisoCompuesto perfil, string tipoClave, string tipoTexto)
        {
            return new PerfilVista
            {
                Codigo = perfil.Codigo,
                Nombre = perfil.Nombre,
                Tipo = Traducir(tipoTexto),
                TipoClave = tipoClave,
                Activo = perfil.Activo,
                Hijos = perfil.Hijos
            };
        }

        protected void rptPerfiles_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;

            var perfil = (PerfilVista)e.Item.DataItem;
            var arbol = (TreeView)e.Item.FindControl("tvwHijos");
            var lblSinHijos = (Label)e.Item.FindControl("lblSinHijos");

            // Traduce botones (el árbol no se traduce acá)
            TraducirControlesRecursivos(e.Item.Controls);

            AgregarNodos(perfil.Hijos, arbol.Nodes);
            arbol.ExpandAll();

            if (arbol.Nodes.Count == 0)
            {
                lblSinHijos.Text = Traducir("Este perfil no tiene permisos activos asignados.");
                lblSinHijos.Visible = true;
            }
        }

        // Recorre el Composite: cada compuesto agrega sus hijos de forma recursiva
        private void AgregarNodos(List<Permiso> hijos, TreeNodeCollection destino)
        {
            foreach (var permiso in hijos.Where(p => p.Activo))
            {
                var nodo = new TreeNode(HttpUtility.HtmlEncode(Traducir(permiso.Nombre)), permiso.Codigo.ToString());
                nodo.SelectAction = TreeNodeSelectAction.None;

                if (permiso is PermisoCompuesto compuesto)
                {
                    nodo.SelectAction = TreeNodeSelectAction.Expand;
                    AgregarNodos(compuesto.Hijos, nodo.ChildNodes);
                }

                destino.Add(nodo);
            }
        }

        protected void ddlFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblError.Visible = false;
            lblExito.Visible = false;
            hfScroll.Value = ""; // al filtrar, la lista vuelve arriba
            CargarPerfiles(ddlFiltro.SelectedValue);
        }

        protected void btnNuevoRol_Click(object sender, EventArgs e)
        {
            Response.Redirect("FormPerfil.aspx?tipo=rol", false);
        }

        protected void btnNuevaFamilia_Click(object sender, EventArgs e)
        {
            Response.Redirect("FormPerfil.aspx?tipo=familia", false);
        }

        protected void rptPerfiles_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "ModificarPerfil" && e.CommandName != "DesactivarPerfil" && e.CommandName != "ActivarPerfil") return;
            if (e.CommandArgument == null) return;

            string[] argumentos = e.CommandArgument.ToString().Split('|');
            string codigo = argumentos[0];
            string tipo = argumentos[1];
            bool esRol = tipo == "rol";

            if (e.CommandName == "ModificarPerfil")
            {
                Response.Redirect($"FormPerfil.aspx?tipo={tipo}&codigo={codigo}", false);
                return;
            }

            try
            {
                PermisoCompuesto perfil = esRol
                    ? permisoBLL.GetAllRoles().FirstOrDefault(r => r.Codigo.ToString() == codigo)
                    : permisoBLL.GetAllFamilias().FirstOrDefault(f => f.Codigo.ToString() == codigo);

                if (perfil == null)
                {
                    MostrarError("El perfil seleccionado no existe.");
                    return;
                }

                if (e.CommandName == "DesactivarPerfil")
                {
                    if (!perfil.Activo)
                    {
                        MostrarError("El perfil ya está inactivo.");
                        return;
                    }

                    familiaBLL.Desactivar(perfil);
                    lblExito.Text = Traducir("Perfil desactivado correctamente.");
                }
                else // ActivarPerfil
                {
                    if (perfil.Activo)
                    {
                        MostrarError("El perfil ya está activo.");
                        return;
                    }

                    familiaBLL.Activar(perfil);
                    lblExito.Text = Traducir("Perfil activado correctamente.");
                }

                lblError.Visible = false;
                lblExito.Visible = true;
                CargarPerfiles(ddlFiltro.SelectedValue);
            }
            catch (Exception ex)
            {
                lblExito.Visible = false;
                lblError.Text = TraducirError(ex.Message);
                lblError.Visible = true;
            }
        }

        private void MostrarError(string mensaje)
        {
            lblExito.Visible = false;
            lblError.Text = TraducirError(mensaje);
            lblError.Visible = true;
        }

        private void TraducirControlesRecursivos(ControlCollection controls)
        {
            foreach (Control ctrl in controls)
            {
                if (ctrl is TreeView) continue;

                if (ctrl is Button btn)
                {
                    btn.Text = Traducir(btn.Text);
                }

                if (ctrl.HasControls())
                {
                    TraducirControlesRecursivos(ctrl.Controls);
                }
            }
        }
    }
}

//using BE;
//using BLL;
//using Services;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using System.Web.UI;
//using System.Web.UI.WebControls;

//namespace Safeart
//{
//    public partial class ListadoPerfiles : BasePage
//    {
//        private PermisoBLL permisoBLL = new PermisoBLL();
//        private FamiliaBLL familiaBLL = new FamiliaBLL();

//        protected string ScriptConfirmarDesactivar
//        {
//            get
//            {
//                string msg = Traducir("¿Está seguro de que desea desactivar este perfil?")
//                                .Replace("\\", "\\\\").Replace("'", "\\'");
//                return "return saConfirmar(this, '" + msg + "');";
//            }
//        }

//        protected override Patente? PatenteRequerida => Patente.GestionPerfiles;
//        protected void Page_Load(object sender, EventArgs e)
//        {
//            ctrlConfirmar.Titulo = Traducir("Confirmar acción");
//            ctrlConfirmar.TextoAceptar = Traducir("Aceptar");
//            ctrlConfirmar.TextoCancelar = Traducir("Cancelar");

//            if (!IsPostBack)
//            {
//                CargarPerfiles("Todos");
//            }
//        }

//        private void CargarPerfiles(string filtro)
//        {
//            try
//            {
//                var roles = permisoBLL.GetAllRoles();
//                var familias = permisoBLL.GetAllFamilias();

//                // Creamos una lista unificada con un objeto anónimo o DTO ligero para la grilla
//                var listaUnificada = new List<dynamic>();

//                if (filtro == "Todos" || filtro == "Rol")
//                {
//                    foreach (var r in roles)
//                        listaUnificada.Add(new { r.Codigo, r.Nombre, Tipo = Traducir("Rol"), r.Activo });
//                }

//                if (filtro == "Todos" || filtro == "Familia")
//                {
//                    foreach (var f in familias)
//                        listaUnificada.Add(new { f.Codigo, f.Nombre, Tipo = Traducir("Familia"), f.Activo });
//                }

//                gvPerfiles.DataSource = listaUnificada;
//                gvPerfiles.DataBind();
//            }
//            catch (Exception ex)
//            {
//                string mensajeTraducido = TraducirError(ex.Message);
//                lblError.Text = mensajeTraducido;
//                lblError.Visible = true;
//            }
//        }

//        protected void ddlFiltro_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            CargarPerfiles(ddlFiltro.SelectedValue);
//        }

//        protected void btnNuevoRol_Click(object sender, EventArgs e)
//        {
//            Response.Redirect("FormPerfil.aspx?tipo=rol", false);
//        }

//        protected void btnNuevaFamilia_Click(object sender, EventArgs e)
//        {
//            Response.Redirect("FormPerfil.aspx?tipo=familia", false);
//        }

//        protected void gvPerfiles_RowCommand(object sender, GridViewCommandEventArgs e)
//        {
//            if (e.CommandName != "ModificarPerfil" && e.CommandName != "DesactivarPerfil" && e.CommandName != "ActivarPerfil") return;
//            if (e.CommandArgument == null) return;

//            string[] argumentos = e.CommandArgument.ToString().Split('|');
//            string codigo = argumentos[0];
//            // OJO: el Tipo viene traducido desde la grilla; se compara contra la traducción de "Rol"
//            bool esRol = argumentos[1].Equals(Traducir("Rol"), StringComparison.OrdinalIgnoreCase);
//            string tipo = esRol ? "rol" : "familia";

//            if (e.CommandName == "ModificarPerfil")
//            {
//                Response.Redirect($"FormPerfil.aspx?tipo={tipo}&codigo={codigo}", false);
//                return;
//            }

//            try
//            {
//                PermisoCompuesto perfil = esRol
//                    ? permisoBLL.GetAllRoles().FirstOrDefault(r => r.Codigo.ToString() == codigo)
//                    : permisoBLL.GetAllFamilias().FirstOrDefault(f => f.Codigo.ToString() == codigo);

//                if (perfil == null)
//                {
//                    lblExito.Visible = false;
//                    lblError.Text = Traducir("El perfil seleccionado no existe.");
//                    lblError.Visible = true;
//                    return;
//                }

//                if (e.CommandName == "DesactivarPerfil")
//                {
//                    if (!perfil.Activo)
//                    {
//                        lblExito.Visible = false;
//                        lblError.Text = Traducir("El perfil ya está inactivo.");
//                        lblError.Visible = true;
//                        return;
//                    }

//                    familiaBLL.Desactivar(perfil);
//                    lblExito.Text = Traducir("Perfil desactivado correctamente.");
//                }
//                else // ActivarPerfil
//                {
//                    if (perfil.Activo)
//                    {
//                        lblExito.Visible = false;
//                        lblError.Text = Traducir("El perfil ya está activo.");
//                        lblError.Visible = true;
//                        return;
//                    }

//                    familiaBLL.Activar(perfil);
//                    lblExito.Text = Traducir("Perfil activado correctamente.");
//                }

//                CargarPerfiles(ddlFiltro.SelectedValue);
//                lblError.Visible = false;
//                lblExito.Visible = true;
//            }
//            catch (Exception ex)
//            {
//                lblExito.Visible = false;
//                lblError.Text = TraducirError(ex.Message);
//                lblError.Visible = true;
//            }
//        }

//        protected void gvPerfiles_RowCreated(object sender, GridViewRowEventArgs e)
//        {
//            // 1. Traducir encabezados (Header)
//            if (e.Row.RowType == DataControlRowType.Header)
//            {
//                foreach (TableCell cell in e.Row.Cells)
//                {
//                    if (cell.HasControls())
//                    {
//                        foreach (Control ctrl in cell.Controls)
//                        {
//                            if (ctrl is LinkButton lb) lb.Text = Traducir(lb.Text);
//                        }
//                    }
//                    else if (!string.IsNullOrEmpty(cell.Text))
//                    {
//                        cell.Text = Traducir(cell.Text);
//                    }
//                }
//            }
//            // 2. Traducir botones y textos dentro de las filas de datos (DataRow)
//            else if (e.Row.RowType == DataControlRowType.DataRow)
//            {
//                foreach (TableCell cell in e.Row.Cells)
//                {
//                    // Recorremos los controles hijos dentro de la celda (como los botones Editar/Desactivar)
//                    TraducirControlesRecursivos(cell.Controls);
//                }
//            }
//        }

//        // Método auxiliar recursivo para traducir botones y etiquetas dentro de plantillas
//        private void TraducirControlesRecursivos(ControlCollection controls)
//        {
//            foreach (Control ctrl in controls)
//            {
//                if (ctrl is Button btn)
//                {
//                    btn.Text = Traducir(btn.Text);
//                }
//                else if (ctrl is LinkButton lb)
//                {
//                    lb.Text = Traducir(lb.Text);
//                }
//                else if (ctrl is Label lbl)
//                {
//                    lbl.Text = Traducir(lbl.Text);
//                }

//                if (ctrl.HasControls())
//                {
//                    TraducirControlesRecursivos(ctrl.Controls);
//                }
//            }
//        }
//    }
//}