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
    public partial class FormPerfil : BasePage
    {
        private PermisoBLL permisoBLL = new PermisoBLL();
        private FamiliaBLL familiaBLL = new FamiliaBLL();
        private static List<PermisoSimple> patentesGlobal;
        private static List<PermisoCompuesto> familiasGlobal;
        private static List<PermisoCompuesto> rolesGlobal;
        protected override Patente? PatenteRequerida => Patente.GestionPerfiles;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                CargarCatalogos();
                chkActivo.Text = " " + Traducir("Activo");
                string tipo = Request.QueryString["tipo"]; // "rol" o "familia"
                string codigoStr = Request.QueryString["codigo"];

                if (!string.IsNullOrEmpty(codigoStr) && int.TryParse(codigoStr, out int codigo))
                {
                    // MODO EDICIÓN
                    string tipoTexto = tipo == "rol" ? Traducir("Rol") : Traducir("Familia");
                    litTitulo.Text = $"{Traducir("Modificar")} {tipoTexto}";
                    CargarDatosPerfil(tipo, codigo);
                }
                else
                {
                    // MODO ALTA NUEVA
                    string tipoTexto = tipo == "rol" ? Traducir("Rol") : Traducir("Familia");
                    litTitulo.Text = $"{Traducir("Registrar Nuevo")} {tipoTexto}";
                }
            }
        }

        private void CargarCatalogos()
        {
            patentesGlobal = permisoBLL.GetAllPatentes();
            familiasGlobal = permisoBLL.GetAllFamilias();
            rolesGlobal = permisoBLL.GetAllRoles();

            ControlHelper.LoadListBox(lstPatentes, patentesGlobal, "Nombre", "Codigo");
            foreach (ListItem item in lstPatentes.Items)
                item.Text = Traducir(item.Text);

            ControlHelper.LoadListBox(lstFamilias, familiasGlobal.Where(f => f.Activo).ToList(), "Nombre", "Codigo");
            foreach (ListItem item in lstFamilias.Items)
                item.Text = Traducir(item.Text);
        }

        private void CargarDatosPerfil(string tipo, int codigo)
        {
            PermisoCompuesto perfil = null;
            if (tipo == "rol")
                perfil = rolesGlobal.FirstOrDefault(r => r.Codigo == codigo);
            else
                perfil = familiasGlobal.FirstOrDefault(f => f.Codigo == codigo);

            if (perfil != null)
            {
                txtNombrePerfil.Text = perfil.Nombre;
                chkActivo.Checked = perfil.Activo;
                CargarPermisosEnTreeView(perfil.Hijos);
            }
            else
            {
                Response.Redirect("ListadoPerfiles.aspx", false);
            }
        }

        private void CargarPermisosEnTreeView(List<Permiso> hijos)
        {
            tvwPermisos.Nodes.Clear();
            foreach (var permiso in hijos.Where(p => p.Activo))
            {
                TreeNode nodo = new TreeNode(Traducir(permiso.Nombre), permiso.Codigo.ToString());
                if (permiso is PermisoCompuesto comp && comp.Hijos.Count > 0)
                {
                    AgregarHijosAlNodo(comp.Hijos, nodo);
                }
                tvwPermisos.Nodes.Add(nodo);
            }
        }

        private void AgregarHijosAlNodo(List<Permiso> hijos, TreeNode nodoPadre)
        {
            foreach (var hijo in hijos.Where(h => h.Activo))
            {
                TreeNode nodoHijo = new TreeNode(Traducir(hijo.Nombre), hijo.Codigo.ToString());
                if (hijo is PermisoCompuesto comp && comp.Hijos.Count > 0)
                {
                    AgregarHijosAlNodo(comp.Hijos, nodoHijo);
                }
                nodoPadre.ChildNodes.Add(nodoHijo);
            }
        }

        protected void btnAsignar_Click(object sender, EventArgs e)
        {
            Permiso permisoSeleccionado = null;

            if (lstPatentes.SelectedIndex != -1)
            {
                int cod = int.Parse(lstPatentes.SelectedValue);
                permisoSeleccionado = patentesGlobal.FirstOrDefault(p => p.Codigo == cod);
            }
            else if (lstFamilias.SelectedIndex != -1)
            {
                int cod = int.Parse(lstFamilias.SelectedValue);
                permisoSeleccionado = familiasGlobal.FirstOrDefault(f => f.Codigo == cod);
            }

            if (permisoSeleccionado != null)
            {
                // 3. VALIDACIÓN PREVENTIVA CRUCIAL: Verificar si el permiso (o sus hijos internos) ya existen en el árbol
                if (NodeExistsInTreeView(permisoSeleccionado))
                {
                    lblError.Text = Traducir("El permiso o familia (o alguno de sus componentes internos) ya se encuentra asignado en el árbol.");
                    lblError.Visible = true;
                    return; // Frena y no deja asignarlo
                }

                // Si pasó las validaciones, limpiamos errores y lo agregamos visualmente
                lblError.Visible = false;

                TreeNode nuevoNodo = new TreeNode(Traducir(permisoSeleccionado.Nombre), permisoSeleccionado.Codigo.ToString());
                if (permisoSeleccionado is PermisoCompuesto comp && comp.Hijos.Count > 0)
                {
                    AgregarHijosAlNodo(comp.Hijos, nuevoNodo);
                }
                tvwPermisos.Nodes.Add(nuevoNodo);

                // Limpiar selección de las listas para evitar confusiones
                lstPatentes.ClearSelection();
                lstFamilias.ClearSelection();
            }
        }

        private bool NodeExistsInTreeView(Permiso permiso)
        {
            // Obtenemos todos los códigos que este permiso trae consigo (él mismo y sus hijos si es compuesto)
            HashSet<int> codigosAInsertar = ObtenerTodosLosCodigos(permiso);

            foreach (int codigo in codigosAInsertar)
            {
                foreach (TreeNode node in tvwPermisos.Nodes)
                {
                    if (SearchNodeRecursive(node, codigo))
                        return true; // Ya existe este ID (o está dentro de una familia ya asignada)
                }
            }
            return false;
        }

        private HashSet<int> ObtenerTodosLosCodigos(Permiso p)
        {
            HashSet<int> codigos = new HashSet<int> { p.Codigo };
            if (p is PermisoCompuesto comp)
            {
                foreach (var hijo in comp.Hijos)
                {
                    foreach (var subCod in ObtenerTodosLosCodigos(hijo))
                    {
                        codigos.Add(subCod);
                    }
                }
            }
            return codigos;
        }

        private bool SearchNodeRecursive(TreeNode nodoActual, int codigoBuscado)
        {
            if (int.TryParse(nodoActual.Value, out int val) && val == codigoBuscado)
                return true;

            foreach (TreeNode hijo in nodoActual.ChildNodes)
            {
                if (SearchNodeRecursive(hijo, codigoBuscado))
                    return true;
            }

            return false;
        }

        protected void btnQuitar_Click(object sender, EventArgs e)
        {
            if (tvwPermisos.SelectedNode != null)
            {
                tvwPermisos.Nodes.Remove(tvwPermisos.SelectedNode);
            }
            else
            {
                lblError.Text = Traducir("Seleccione un nodo del árbol para quitar.");
                lblError.Visible = true;
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string tipo = Request.QueryString["tipo"];
                string codigoStr = Request.QueryString["codigo"];
                string nombreNuevo = txtNombrePerfil.Text.Trim();

                if (string.IsNullOrEmpty(nombreNuevo))
                {
                    throw new Exception("El nombre del perfil es obligatorio.");
                }
                // VALIDACIÓN PREVENTIVA EN FRONTEND (UX): Verificar que el TreeView tenga al menos un nodo
                if (tvwPermisos.Nodes.Count == 0)
                {
                    throw new Exception("Un rol o familia debe contener al menos un permiso o patente asignada.");
                }

                PermisoCompuesto perfil;
                bool esNuevo = string.IsNullOrEmpty(codigoStr);

                if (esNuevo)
                {
                    perfil = new PermisoCompuesto(nombreNuevo, tipo == "rol" ? Tipo.Rol : Tipo.Familia);
                    perfil.Activo = chkActivo.Checked;
                }
                else
                {
                    int codigo = int.Parse(codigoStr);
                    perfil = tipo == "rol" ? rolesGlobal.FirstOrDefault(r => r.Codigo == codigo) : familiasGlobal.FirstOrDefault(f => f.Codigo == codigo);
                    perfil.Nombre = nombreNuevo;
                    perfil.Activo = chkActivo.Checked;
                    perfil.Hijos.Clear();
                }

                // Extraer permisos desde los nodos del TreeView
                foreach (TreeNode node in tvwPermisos.Nodes)
                {
                    int codNodo = int.Parse(node.Value);
                    Permiso p = patentesGlobal.Cast<Permiso>()
                        .Concat(familiasGlobal.Cast<Permiso>())
                        .Concat(rolesGlobal.Cast<Permiso>())
                        .FirstOrDefault(x => x.Codigo == codNodo);

                    if (p != null)
                    {
                        permisoBLL.AsignarPermiso(perfil, p);
                    }
                }

                if (esNuevo)
                {
                    familiaBLL.Create(perfil);
                }
                else
                {
                    familiaBLL.Update(perfil);
                }

                Response.Redirect("ListadoPerfiles.aspx", false);
            }
            catch (Exception ex)
            {
                lblError.Text = TraducirError(ex.Message);
                lblError.Visible = true;
            }
        }

        protected void lstPatentes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstPatentes.SelectedIndex != -1)
            {
                // Si selecciona una patente, deseleccionamos las familias
                lstFamilias.ClearSelection();
            }
        }

        protected void lstFamilias_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstFamilias.SelectedIndex != -1)
            {
                // Si selecciona una familia, deseleccionamos las patentes
                lstPatentes.ClearSelection();
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("ListadoPerfiles.aspx", false);
        }
    }
}