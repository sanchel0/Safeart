using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class MisPedidos : BasePage
    {
        private PedidoBLL pedidoBLL = new PedidoBLL();

        // Patente compartida por clientes y artistas. Ajustar al nombre real.
        protected override Patente? PatenteRequerida => Patente.GestionPedidos;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            ddlVista.Items.Add(new ListItem(Traducir("En curso"), VistaPedido.EnCurso));
            ddlVista.Items.Add(new ListItem(Traducir("Historial"), VistaPedido.Historial));
            ddlVista.Items.Add(new ListItem(Traducir("Todos"), VistaPedido.Todos));

            RestaurarFechas();
            ActualizarControlesFecha();

            // Mensaje de éxito que viene de otra pantalla (ej: solicitud enviada)
            if (Session["MsgExito"] != null)
            {
                MostrarExito(Session["MsgExito"].ToString());
                Session.Remove("MsgExito");
            }

            gvPedidos.Columns[0].HeaderText = Traducir("Servicio");
            gvPedidos.Columns[1].HeaderText = Traducir("Contraparte");
            gvPedidos.Columns[2].HeaderText = Traducir("Fecha");
            gvPedidos.Columns[3].HeaderText = Traducir("Estado");
            gvPedidos.Columns[4].HeaderText = Traducir("Etapa");
            gvPedidos.Columns[5].HeaderText = Traducir("Solicitud");
            gvPedidos.Columns[6].HeaderText = Traducir("Situación");

            CargarPedidos();
        }

        private int UsuarioId
        {
            get { return SessionManager.User.ID; }
        }

        // Por defecto, los últimos 30 días (solo se aplican a Historial y Todos)
        private void RestaurarFechas()
        {
            txtDesde.Text = DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd");
            txtHasta.Text = DateTime.Today.ToString("yyyy-MM-dd");
        }

        // En 'En curso' no hay límite de fechas: se deshabilitan
        private void ActualizarControlesFecha()
        {
            bool enCurso = ddlVista.SelectedValue == VistaPedido.EnCurso;
            txtDesde.Enabled = !enCurso;
            txtHasta.Enabled = !enCurso;
            lblAyudaFechas.Visible = enCurso;
        }

        private static DateTime? ParsearFecha(string texto)
        {
            DateTime f;
            return DateTime.TryParseExact((texto ?? "").Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out f) ? f : (DateTime?)null;
        }

        private static DateTime? ParsearFechaDesde(string texto)
        {
            DateTime f;
            return DateTime.TryParseExact((texto ?? "").Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out f) ? f.Date : (DateTime?)null;
        }

        private static DateTime? ParsearFechaHasta(string texto)
        {
            DateTime f;
            if (DateTime.TryParseExact((texto ?? "").Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out f))
            {
                // Establecer la hora al final del día (23:59:59.999) para incluir los registros creados hoy
                return f.Date.AddDays(1).AddTicks(-1);
            }
            return null;
        }

        private void CargarPedidos()
        {
            try
            {
                int total;
                List<PedidoBE> pedidos = pedidoBLL.GetMisPedidos(
                    ddlVista.SelectedValue,
                    ParsearFechaDesde(txtDesde.Text),
                    ParsearFechaHasta(txtHasta.Text),
                    gvPedidos.PageIndex,
                    gvPedidos.PageSize,
                    out total);

                gvPedidos.VirtualItemCount = total;
                gvPedidos.DataSource = pedidos;
                gvPedidos.DataBind();
            }
            catch (Exception ex)
            {
                string mensajeError = ex.Message.Length > 0 && ex.Message.StartsWith("La fecha")
                    ? TraducirError(ex.Message)
                    : TraducirError("Se produjo un error al consultar los pedidos.");
                MostrarError(mensajeError);
            }
        }

        protected void ddlVista_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarControlesFecha();
            gvPedidos.PageIndex = 0;
            CargarPedidos();
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            // También sirve como "Actualizar": vuelve a leer la base de datos
            gvPedidos.PageIndex = 0;
            CargarPedidos();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            ddlVista.SelectedValue = VistaPedido.EnCurso;
            RestaurarFechas();
            ActualizarControlesFecha();
            gvPedidos.PageIndex = 0;
            CargarPedidos();
        }

        protected void gvPedidos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPedidos.PageIndex = e.NewPageIndex;
            CargarPedidos();
        }

        // ===== Helpers para el aspx (la lógica de "qué puede hacer" vive en PedidoBLL) =====

        protected string Contraparte(object item)
        {
            var p = (PedidoBE)item;
            return p.ClienteId == UsuarioId ? p.ArtistaUsername : p.ClienteUsername;
        }

        protected string TextoEstado(object item)
        {
            return Traducir(EstadoPedido.Texto(((PedidoBE)item).Estado));
        }

        protected string TextoEtapa(object item)
        {
            return Traducir(EtapaPedido.Texto(((PedidoBE)item).Etapa));
        }

        protected string Resumen(object item)
        {
            string d = ((PedidoBE)item).Descripcion ?? "";
            return d.Length <= 80 ? d : d.Substring(0, 80) + "...";
        }

        // "Requiere tu acción" si espera algo de mí; si no, el mensaje de espera
        protected string Situacion(object item)
        {
            var pedido = (PedidoBE)item;

            // 1. SI EL PEDIDO YA TERMINÓ (Finalizado, Cancelado, Rechazado, etc.)
            if (EstadoPedido.EsTerminado(pedido.Estado))
            {
                return "<span style='color: #9CA3AF;'>" + Traducir("Proceso concluido") + "</span>";
            }

            // 2. SI EL PEDIDO ESTÁ ACTIVO, consultamos las reglas de negocio
            AccionesPedido a = pedidoBLL.AccionesDisponibles((PedidoBE)item);

            if (a.RequiereMiAccion)
                return "<strong style='color:#DC2626;'>" + Traducir("Requiere tu acción") + "</strong>";

            // 3. Si está activo pero le toca esperar a la otra parte, muestra su mensaje de espera normal traducido
            return Server.HtmlEncode(Traducir(a.MensajeEspera ?? ""));
        }

        private void MostrarError(string mensaje)
        {
            lblExito.Visible = false;
            lblError.Text = Server.HtmlEncode(TraducirError(mensaje));
            lblError.Visible = true;
        }

        private void MostrarExito(string mensaje)
        {
            lblError.Visible = false;
            lblExito.Text = Server.HtmlEncode(Traducir(mensaje));
            lblExito.Visible = true;
        }
    }
}