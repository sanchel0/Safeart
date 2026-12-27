using BE;
using BLL;
using Services;
using System;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class ListadoDisputas : BasePage
    {
        private DisputaBLL disputaBLL = new DisputaBLL();

        protected override Patente? PatenteRequerida => Patente.GestionDisputas;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            
            ddlVista.Items.Add(new ListItem(Traducir("Abiertas"), DisputaBLL.Abiertas));
            ddlVista.Items.Add(new ListItem(Traducir("Resueltas"), DisputaBLL.Resueltas));
            ddlVista.Items.Add(new ListItem(Traducir("Todas"), DisputaBLL.Todas));

            gvDisputas.Columns[0].HeaderText = Traducir("Pedido Nº");
            gvDisputas.Columns[1].HeaderText = Traducir("Servicio");
            gvDisputas.Columns[2].HeaderText = Traducir("Cliente");
            gvDisputas.Columns[3].HeaderText = Traducir("Artista");
            gvDisputas.Columns[4].HeaderText = Traducir("Abierta por");
            gvDisputas.Columns[5].HeaderText = Traducir("Apertura");
            gvDisputas.Columns[6].HeaderText = Traducir("Monto");
            gvDisputas.Columns[7].HeaderText = Traducir("Estado");

            if (Session["MsgExito"] != null)
            {
                // Traducimos el mensaje de éxito por si viene codificado en español
                string msgExito = Session["MsgExito"].ToString();
                lblExito.Text = Server.HtmlEncode(Traducir(msgExito));
                lblExito.Visible = true;
                Session.Remove("MsgExito");
            }

            Cargar();
        }

        private void Cargar()
        {
            try
            {
                gvDisputas.DataSource = disputaBLL.GetAll(ddlVista.SelectedValue);
                gvDisputas.DataBind();
            }
            catch (Exception ex)
            {
                string mensajeTraducido = TraducirError(ex.Message);
                lblError.Text = Server.HtmlEncode(mensajeTraducido);
                lblError.Visible = true;
            }
        }

        protected void ddlVista_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvDisputas.PageIndex = 0;
            Cargar();
        }

        protected void gvDisputas_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvDisputas.PageIndex = e.NewPageIndex;
            Cargar();
        }
    }
}