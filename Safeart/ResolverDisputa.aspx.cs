using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Safeart
{
    public partial class ResolverDisputa : BasePage
    {
        private DisputaBLL disputaBLL = new DisputaBLL();
        protected override Patente? PatenteRequerida => Patente.GestionDisputas;

        private PedidoBE _pedido;
        private DisputaBE _disputa;

        // ResolverDisputa.aspx?id=<PedidoId>
        private int PedidoId
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["id"], out id) ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (PedidoId == 0)
            {
                Response.Redirect("ListadoDisputas.aspx", false);
                return;
            }

            if (!Cargar()) return;
        }

        protected string ScriptConfirmarResolucion
        {
            get
            {
                string msg = Traducir("¿Confirma la resolución? Se repartirá el dinero y el pedido quedará cerrado. No se puede deshacer.")
                    .Replace("\\", "\\\\").Replace("'", "\\'");
                return "return confirm('" + msg + "');";
            }
        }

        private bool Cargar()
        {
            try
            {
                _pedido = disputaBLL.GetPedido(PedidoId);
                _disputa = disputaBLL.GetByPedido(PedidoId);

                if (_pedido == null || _disputa == null)
                {
                    pnlContenido.Visible = false;
                    MostrarError("El pedido no existe o no tiene una disputa.");
                    return false;
                }

                litPedido.Text = _pedido.PedidoId.ToString();
                litServicio.Text = Server.HtmlEncode(_pedido.TituloServicio);
                litCliente.Text = Server.HtmlEncode(_pedido.ClienteUsername);
                litArtista.Text = Server.HtmlEncode(_pedido.ArtistaUsername);
                litEtapa.Text = Traducir(EtapaPedido.Texto(_pedido.Etapa));
                litMonto.Text = _pedido.MontoTotal.ToString("C2");
                litAbiertaPor.Text = Server.HtmlEncode(_disputa.AbiertaPorUsername);

                bool pendiente = !_disputa.Resuelta && _pedido.Estado == EstadoPedido.EnDisputa;
                pnlResolver.Visible = pendiente;
                pnlResultado.Visible = !pendiente;

                /*if (!pendiente)
                {
                    litResultado.Text = _disputa.Resuelta
                        ? "<p>Resuelta por <strong>" + Server.HtmlEncode(_disputa.AdministradorUsername ?? "Administrador") + "</strong> el "
                          + _disputa.FechaResolucion.Value.ToString("dd/MM/yyyy HH:mm")
                          + ". Reembolso al cliente: <strong>" + _disputa.PorcentajeCliente + "%</strong>.</p><p style='white-space:pre-wrap;'>"
                          + Server.HtmlEncode(_disputa.Resolucion) + "</p>"
                        : "<p>El pedido ya no está en disputa.</p>";
                }*/
                if (!pendiente)
                {
                    string adminText = Server.HtmlEncode(_disputa.AdministradorUsername ?? Traducir("Administrador"));
                    string fechaRes = _disputa.FechaResolucion.Value.ToString("dd/MM/yyyy HH:mm");
                    string pctCliente = _disputa.PorcentajeCliente.ToString();
                    string resDetalle = Server.HtmlEncode(_disputa.Resolucion);

                    litResultado.Text = _disputa.Resuelta
                        ? "<p>" + Traducir("Resuelta por") + " <strong>" + adminText + "</strong> " + Traducir("el") + " "
                          + fechaRes
                          + ". " + Traducir("Reembolso al cliente:") + " <strong>" + pctCliente + "%</strong>.</p><p style='white-space:pre-wrap;'>"
                          + resDetalle + "</p>"
                        : "<p>" + Traducir("El pedido ya no está en disputa.") + "</p>";
                }

                CargarLineaTiempo();
                return true;
            }
            catch (Exception ex)
            {
                pnlContenido.Visible = false;
                MostrarError(ex.Message);
                return false;
            }
        }

        private void CargarLineaTiempo()
        {
            var items = new List<ItemLineaTiempo>
            {
                new ItemLineaTiempo
                {
                    Fecha = _pedido.FechaCreacion, Autor = _pedido.ClienteUsername,
                    Titulo = Traducir("Solicitó el servicio"), Texto = _pedido.Descripcion, Clase = "tl-cliente"
                }
            };

            foreach (IntercambioBE i in disputaBLL.GetHistorial(_pedido.PedidoId))
            {
                bool conEtapa = i.Tipo == TipoIntercambio.Entregable || i.Tipo == TipoIntercambio.SolicitudRevision
                             || i.Tipo == TipoIntercambio.Aprobacion;

                items.Add(new ItemLineaTiempo
                {
                    Fecha = i.Fecha,
                    Autor = i.AutorUsername,
                    Titulo = Traducir(TipoIntercambio.Texto(i.Tipo)) + (conEtapa ? " · " + Traducir(EtapaPedido.Texto(i.Etapa)) : ""),
                    Texto = i.Comentario,
                    Clase = i.UsuarioId == _pedido.ArtistaId ? "tl-artista" : "tl-cliente",
                    Archivos = i.Archivos
                });
            }

            items.Add(new ItemLineaTiempo
            {
                Fecha = _disputa.FechaApertura,
                Autor = _disputa.AbiertaPorUsername,
                Titulo = Traducir("Abrió una disputa"),
                Texto = _disputa.Descripcion,
                Clase = "tl-sistema"
            });

            rptLinea.DataSource = items.OrderBy(x => x.Fecha).ToList();
            rptLinea.DataBind();
        }

        private bool TryPct(out decimal pct)
        {
            return decimal.TryParse(txtPct.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out pct);
        }

        protected void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            decimal pct;
            if (!TryPct(out pct)) { MostrarError("El porcentaje no es válido."); return; }

            try
            {
                PlanDistribucion plan = disputaBLL.VistaPrevia(PedidoId, pct);

                lblPreview.Text = Server.HtmlEncode(
                    Traducir("Cliente:") + " " + (plan.Reembolso + plan.ReembolsoIva).ToString("C2") +
                    " (" + Traducir("incluye IVA:") + " " + plan.ReembolsoIva.ToString("C2") + ")" +
                    "  |  " + Traducir("Artista:") + " " + plan.Liberacion.ToString("C2") +
                    "  |  " + Traducir("Comisión SafeArt:") + " " + plan.Comision.ToString("C2"));
                lblPreview.Visible = true;
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        protected void btnResolver_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            decimal pct;
            if (!TryPct(out pct)) { MostrarError("El porcentaje no es válido."); return; }

            try
            {
                // 1. Obtenemos el pedido actualizado para tener los IDs de cliente y artista
                _pedido = disputaBLL.GetPedido(PedidoId);
                PlanDistribucion plan = disputaBLL.VistaPrevia(PedidoId, pct);
                decimal reembolsoTotal = plan.Reembolso + plan.ReembolsoIva;
                // 2. Instanciamos la pasarela simulada (.asmx)
                var pasarela = new PasarelaService(); // Ajustar según tu namespace de referencia web

                // 3. Procesar reembolsos/pagos salientes según el porcentaje dictaminado
                if (reembolsoTotal > 0)
                {
                    /*CuentaPagoBE cuentaCliente = cuentaPagoBLL.ObtenerPorUsuario(_pedido.ClienteId);
                    if (cuentaCliente == null)
                        throw new Exception("El cliente no tiene registrada una cuenta de pago/reembolso.");*/

                    // Simulamos el pago saliente al cliente (reembolso parcial o total)
                    var respCliente = pasarela.ProcesarPayout(reembolsoTotal);
                    if (respCliente.Estado != "Transferido")
                    {
                        throw new Exception(("La pasarela rechazó el reembolso al cliente."));
                    }
                }

                if (plan.Liberacion > 0)
                {
                    // Simulamos el pago saliente al artista (fondos liberados menos comisión)
                    var respArtista = pasarela.ProcesarPayout(plan.Liberacion);
                    if (respArtista.Estado != "Transferido")
                    {
                        throw new Exception(("La pasarela rechazó la transferencia al artista."));
                    }
                }

                // 4. Si la simulación de pagos responde exitosamente, cerramos la disputa en la BD
                disputaBLL.Resolver(PedidoId, pct, txtResolucion.Text);

                Session["MsgExito"] = Traducir("La disputa fue resuelta y el pedido quedó cerrado por mediación.");
                Response.Redirect("ListadoDisputas.aspx", false);
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = Server.HtmlEncode(TraducirError(mensaje));
            lblError.Visible = true;
        }
    }
}