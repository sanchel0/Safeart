using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class DetallePedido : BasePage
    {
        private PedidoBLL pedidoBLL = new PedidoBLL();

        // Patente compartida por clientes y artistas. Ajustar al nombre real.
        protected override Patente? PatenteRequerida => Patente.GestionPedidos;

        private const int MaxBytes = 10 * 1024 * 1024; // 10 MB por archivo
        private const string CarpetaUploads = "~/Uploads/Intercambios/";
        private static readonly string[] Permitidas = { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".pdf", ".zip" };

        private PedidoBE _pedido;
        private AccionesPedido _acciones;

        // El id viaja en la URL y se mantiene en los postbacks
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
            // Necesario para que lleguen los archivos aunque el panel haya estado oculto en la carga
            Page.Form.Enctype = "multipart/form-data";

            // Textos del modal y de las confirmaciones: en cada request, así sigue el idioma actual
            ctrlConfirmar.Titulo = Traducir("Confirmar acción");
            ctrlConfirmar.TextoAceptar = Traducir("Aceptar");
            ctrlConfirmar.TextoCancelar = Traducir("Cancelar");
            btnAprobar.OnClientClick = ScriptConfirmar("¿Confirma la aprobación de esta etapa?");
            btnFinalizar.OnClientClick = ScriptConfirmar("¿Confirma la finalización del pedido? Se liberarán los fondos al artista.");
            rfvRevision.ErrorMessage = Traducir("Debe detallar las correcciones.");
            rfvDisputa.ErrorMessage = Traducir("Debe indicar el motivo.");

            if (PedidoId == 0)
            {
                Response.Redirect("MisPedidos.aspx", false);
                return;
            }

            // Se carga en cada request: las acciones redirigen (PRG) y los paneles se abren desde los botones
            if (!Cargar()) return;

            if (!IsPostBack)
            {
                btnAprobar.OnClientClick = "return confirm('" + Traducir("¿Confirma la aprobación de esta etapa?").Replace("'", "\\'") + "');";
                btnFinalizar.OnClientClick = "return confirm('" + Traducir("¿Confirma la finalización del pedido? Se liberarán los fondos al artista.").Replace("'", "\\'") + "');";
                rfvRevision.ErrorMessage = Traducir("Debe detallar las correcciones.");
                rfvDisputa.ErrorMessage = Traducir("Debe indicar el motivo.");

                if (Session["MsgExito"] != null)
                {
                    MostrarExito(Session["MsgExito"].ToString());
                    Session.Remove("MsgExito");
                }
            }
        }

        // ===================== Carga =====================

        private bool Cargar()
        {
            try
            {
                _pedido = pedidoBLL.GetDetalle(PedidoId);
            }
            catch (Exception)
            {
                OcultarTodo(Traducir("Se produjo un error al consultar el pedido."));
                return false;
            }

            if (_pedido == null)
            {
                OcultarTodo(Traducir("El pedido no existe o no está disponible."));
                return false;
            }

            try
            {
                _acciones = pedidoBLL.AccionesDisponibles(_pedido);

                CargarDatos();
                CargarBotones();
                CargarBanner();
                CargarLineaTiempo();
                return true;
            }
            catch (Exception)
            {
                OcultarTodo(Traducir("Se produjo un error al consultar el pedido."));
                return false;
            }
        }

        private void OcultarTodo(string mensaje)
        {
            pnlContenido.Visible = false;
            MostrarError(TraducirError(mensaje));
        }

        private void CargarDatos()
        {
            bool soyCliente = _pedido.ClienteId == SessionManager.User.ID;

            litServicio.Text = Server.HtmlEncode(_pedido.TituloServicio);
            litContraparte.Text = Server.HtmlEncode(soyCliente ? _pedido.ArtistaUsername : _pedido.ClienteUsername);
            litEstado.Text = Traducir(EstadoPedido.Texto(_pedido.Estado)); // Traducido
            litEtapa.Text = Traducir(EtapaPedido.Texto(_pedido.Etapa));
            litMonto.Text = _pedido.MontoTotal.ToString("C2");
            litCreado.Text = _pedido.FechaCreacion.ToString("dd/MM/yyyy HH:mm");
            litCierre.Text = _pedido.FechaCierre.HasValue ? _pedido.FechaCierre.Value.ToString("dd/MM/yyyy HH:mm") : "—";
            litCalificacion.Text = _pedido.Calificacion.HasValue ? _pedido.Calificacion.Value + " / 5" : "—";
        }

        private void CargarBotones()
        {
            btnAceptar.Visible = _acciones.PuedeAceptar;
            btnRechazar.Visible = _acciones.PuedeRechazar;
            btnPagar.Visible = _acciones.PuedePagar;
            btnEntregar.Visible = _acciones.PuedeEntregar;
            btnAprobar.Visible = _acciones.PuedeAprobar;
            btnFinalizar.Visible = _acciones.PuedeFinalizar;
            btnRevision.Visible = _acciones.PuedeSolicitarRevision;
            btnCancelar.Visible = _acciones.PuedeCancelar;
            btnDisputa.Visible = _acciones.PuedeAbrirDisputa;
            btnCalificar.Visible = _acciones.PuedeCalificar;

            // Los paneles arrancan cerrados; los botones de arriba los abren
            pnlRechazo.Visible = false;
            pnlEntrega.Visible = false;
            pnlRevision.Visible = false;
            pnlCancelar.Visible = false;
            pnlDisputa.Visible = false;
            pnlCalificacion.Visible = false;
        }

        protected void btnCalificar_Click(object sender, EventArgs e)
        {
            pnlCalificacion.Visible = true;
        }

        protected void btnConfirmarCalificacion_Click(object sender, EventArgs e)
        {
            int puntaje = Convert.ToInt32(ddlPuntaje.SelectedValue);

            Ejecutar(() => pedidoBLL.Calificar(PedidoId, puntaje),Traducir("¡Gracias por calificar al artista!"), pnlCalificacion);
        }

        private void CargarBanner()
        {
            string texto = null;

            switch (_pedido.Estado)
            {
                case EstadoPedido.Rechazado: texto = "Solicitud rechazada. El pedido está cerrado."; break;
                case EstadoPedido.Cancelado: texto = "Pedido cancelado. El pedido está cerrado."; break;
                case EstadoPedido.Finalizado: texto = "Pedido finalizado. El pedido está cerrado."; break;
                case EstadoPedido.CerradoPorMediacion: texto = "Pedido cerrado por mediación del administrador."; break;
                default: texto = _acciones.MensajeEspera; break;
            }

            lblBanner.Visible = !string.IsNullOrEmpty(texto);
            lblBanner.Text = Server.HtmlEncode(texto != null ? Traducir(texto) : "");
        }

        // Creación (Pedido) + intercambios (IntercambioArchivo) + disputa, en orden cronológico
        private void CargarLineaTiempo()
        {
            var items = new List<ItemLineaTiempo>();

            items.Add(new ItemLineaTiempo
            {
                Fecha = _pedido.FechaCreacion,
                Autor = _pedido.ClienteUsername,
                Titulo = Traducir("Solicitó el servicio"),
                Texto = _pedido.Descripcion,
                Clase = "tl-cliente"
            });

            foreach (IntercambioBE i in pedidoBLL.GetHistorial(_pedido.PedidoId))
            {
                bool delArtista = i.UsuarioId == _pedido.ArtistaId;
                bool conEtapa = i.Tipo == TipoIntercambio.Entregable
                             || i.Tipo == TipoIntercambio.SolicitudRevision
                             || i.Tipo == TipoIntercambio.Aprobacion;


                string tituloIntercambio = Traducir(TipoIntercambio.Texto(i.Tipo));
                if (conEtapa)
                {
                    tituloIntercambio += " · " + Traducir(EtapaPedido.Texto(i.Etapa));
                }

                items.Add(new ItemLineaTiempo
                {
                    Fecha = i.Fecha,
                    Autor = i.AutorUsername,
                    Titulo = tituloIntercambio,
                    Texto = i.Comentario,
                    Clase = delArtista ? "tl-artista" : "tl-cliente",
                    Archivos = i.Archivos
                });
            }

            DisputaBE d = pedidoBLL.GetDisputa(_pedido.PedidoId);
            if (d != null)
            {
                items.Add(new ItemLineaTiempo
                {
                    Fecha = d.FechaApertura,
                    Autor = d.AbiertaPorUsername,
                    Titulo = Traducir("Abrió una disputa"),
                    Texto = d.Descripcion,
                    Clase = "tl-sistema"
                });

                if (d.Resuelta)
                {
                    string tituloResolucion = string.Format(Traducir("Resolvió la disputa · Reembolso al cliente: {0}%"), d.PorcentajeCliente);
                    items.Add(new ItemLineaTiempo
                    {
                        Fecha = d.FechaResolucion ?? d.FechaApertura,
                        Autor = d.AdministradorUsername ?? Traducir("Administrador"),
                        Titulo = tituloResolucion,
                        Texto = d.Resolucion,
                        Clase = "tl-sistema"
                    });
                }
            }

            rptLinea.DataSource = items.OrderBy(x => x.Fecha).ToList();
            rptLinea.DataBind();
        }

        // ===================== Botones que abren paneles =====================

        protected void btnRechazar_Click(object sender, EventArgs e) { pnlRechazo.Visible = true; }
        protected void btnEntregar_Click(object sender, EventArgs e) { pnlEntrega.Visible = true; }
        protected void btnRevision_Click(object sender, EventArgs e) { pnlRevision.Visible = true; }
        protected void btnCancelar_Click(object sender, EventArgs e) { pnlCancelar.Visible = true; }
        protected void btnDisputa_Click(object sender, EventArgs e) { pnlDisputa.Visible = true; }

        protected void btnPagar_Click(object sender, EventArgs e)
        {
            Response.Redirect("PagarPedido.aspx?id=" + PedidoId, false);
        }

        // ===================== Acciones =====================

        protected void btnAceptar_Click(object sender, EventArgs e)
        {
            Ejecutar(() => pedidoBLL.Aceptar(PedidoId),
                Traducir("La solicitud fue aceptada. El cliente ya puede realizar el pago."), null);
        }

        protected void btnConfirmarRechazo_Click(object sender, EventArgs e)
        {
            Ejecutar(() => pedidoBLL.Rechazar(PedidoId, txtMotivoRechazo.Text),
                Traducir("La solicitud fue rechazada."), pnlRechazo);
        }

        protected void btnAprobar_Click(object sender, EventArgs e)
        {
            Ejecutar(() => pedidoBLL.AprobarEtapa(PedidoId),
                Traducir("La etapa fue aprobada. El artista continúa con la siguiente."), null);
        }

        protected void btnFinalizar_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                ProcesarPayouts(pedidoBLL.PlanFinalizacion(PedidoId));
                pedidoBLL.Finalizar(PedidoId);
            }, Traducir("El pedido fue finalizado."), null);
        }

        // Transfiere por la pasarela lo que el plan indica. Reembolso al cliente incluye IVA.
        private void ProcesarPayouts(PlanDistribucion plan)
        {
            if (plan == null) return;   // no había fondos retenidos

            var pasarela = new PasarelaService();
            decimal reembolsoTotal = plan.Reembolso + plan.ReembolsoIva;

            if (reembolsoTotal > 0)
            {
                var respCliente = pasarela.ProcesarPayout(reembolsoTotal);
                if (respCliente.Estado != "Transferido")
                    throw new Exception("La pasarela rechazó el reembolso al cliente.");
            }

            if (plan.Liberacion > 0)
            {
                var respArtista = pasarela.ProcesarPayout(plan.Liberacion);
                if (respArtista.Estado != "Transferido")
                    throw new Exception("La pasarela rechazó la transferencia al artista.");
            }
        }

        protected void btnConfirmarCancelar_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                ProcesarPayouts(pedidoBLL.PlanCancelacion(PedidoId));//SIMULA EL REEMBOLSO.
                pedidoBLL.Cancelar(PedidoId, txtMotivoCancelar.Text);
            }, Traducir("El pedido fue cancelado."), pnlCancelar);
        }

        protected void btnConfirmarDisputa_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) { pnlDisputa.Visible = true; return; }

            Ejecutar(() => pedidoBLL.AbrirDisputa(PedidoId, txtMotivoDisputa.Text),
                Traducir("La disputa fue abierta. El pedido quedó congelado hasta que un administrador la resuelva."), pnlDisputa);
        }

        protected void btnConfirmarEntrega_Click(object sender, EventArgs e)
        {
            var guardados = new List<ArchivoBE>();
            pnlEntrega.Visible = true;

            try
            {
                string error;
                if (!GuardarArchivos(fuEntrega, guardados, out error))
                {
                    MostrarError(TraducirError(error));
                    return;
                }

                pedidoBLL.Entregar(PedidoId, txtComentarioEntrega.Text, guardados);

                Session["MsgExito"] = Traducir("El entregable fue enviado al cliente para su evaluación.");
                Response.Redirect(Request.RawUrl, false);
            }
            catch (Exception ex)
            {
                BorrarFisicos(guardados);   // no dejar archivos huérfanos si falló la BLL
                MostrarError(TraducirError(ex.Message));
            }
        }

        protected void btnConfirmarRevision_Click(object sender, EventArgs e)
        {
            pnlRevision.Visible = true;
            if (!Page.IsValid) return;

            var guardados = new List<ArchivoBE>();

            try
            {
                string error;
                if (!GuardarArchivos(fuRevision, guardados, out error))
                {
                    MostrarError(TraducirError(error));
                    return;
                }

                pedidoBLL.SolicitarRevision(PedidoId, txtComentarioRevision.Text, guardados);

                Session["MsgExito"] = Traducir("La solicitud de corrección fue enviada al artista.");
                Response.Redirect(Request.RawUrl, false);
            }
            catch (Exception ex)
            {
                BorrarFisicos(guardados);
                MostrarError(TraducirError(ex.Message));
            }
        }

        // Ejecuta una acción de la BLL; si sale bien redirige a la misma página (evita reenvío del formulario)
        private void Ejecutar(Action accion, string mensajeExito, Panel panelAReabrir)
        {
            try
            {
                accion();
                Session["MsgExito"] = mensajeExito;
                Response.Redirect(Request.RawUrl, false);
            }
            catch (Exception ex)
            {
                if (panelAReabrir != null) panelAReabrir.Visible = true;
                MostrarError(TraducirError(ex.Message));
            }
        }

        // ===================== Archivos =====================

        // Valida TODOS antes de guardar alguno. Devuelve false si alguno no es válido.
        private bool GuardarArchivos(FileUpload fu, List<ArchivoBE> resultado, out string error)
        {
            error = null;

            var archivos = fu.PostedFiles.Where(f => f != null && f.ContentLength > 0).ToList();
            if (archivos.Count == 0) return true;   // la BLL decide si el mínimo es obligatorio

            var tipos = new List<string>();

            foreach (HttpPostedFile f in archivos)
            {
                if (f.ContentLength > MaxBytes)
                {
                    error = "El archivo '" + Path.GetFileName(f.FileName) + "' supera el tamaño máximo permitido (10 MB).";
                    return false;
                }

                string ext = Path.GetExtension(f.FileName).ToLowerInvariant();
                if (!Permitidas.Contains(ext))
                {
                    error = "El formato de '" + Path.GetFileName(f.FileName) + "' no es compatible. Use JPG, PNG, GIF, WEBP, PDF o ZIP.";
                    return false;
                }

                string mime = DetectarTipoPorFirma(f);
                if (mime == null)
                {
                    error = "El archivo '" + Path.GetFileName(f.FileName) + "' está dañado o su contenido no coincide con su formato.";
                    return false;
                }

                tipos.Add(mime);
            }

            string carpetaUrl = CarpetaUploads + PedidoId + "/";
            string carpetaFisica = Server.MapPath(carpetaUrl);
            Directory.CreateDirectory(carpetaFisica);

            for (int i = 0; i < archivos.Count; i++)
            {
                string original = Path.GetFileName(archivos[i].FileName);
                if (original.Length > 150) original = original.Substring(original.Length - 150);

                // Nombre físico = GUID (nunca el nombre que manda el cliente)
                string nombreFisico = Guid.NewGuid().ToString("N") + Path.GetExtension(original).ToLowerInvariant();
                archivos[i].SaveAs(Path.Combine(carpetaFisica, nombreFisico));

                resultado.Add(new ArchivoBE
                {
                    NombreArchivo = original,
                    UrlArchivo = carpetaUrl + nombreFisico,
                    TipoArchivo = tipos[i],
                    DVH = string.Empty
                });
            }

            return true;
        }

        private void BorrarFisicos(List<ArchivoBE> archivos)
        {
            foreach (var a in archivos)
            {
                try
                {
                    string ruta = Server.MapPath(a.UrlArchivo);
                    if (File.Exists(ruta)) File.Delete(ruta);
                }
                catch { }
            }
        }

        // Lee los primeros bytes y devuelve el MIME real, o null si no coincide con un formato soportado
        private string DetectarTipoPorFirma(HttpPostedFile f)
        {
            var s = f.InputStream;
            byte[] h = new byte[12];
            s.Position = 0;
            int n = s.Read(h, 0, h.Length);
            s.Position = 0;

            if (n < 4) return null;

            if (h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF) return "image/jpeg";
            if (h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47) return "image/png";
            if (h[0] == 0x47 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x38) return "image/gif";
            if (h[0] == 0x25 && h[1] == 0x50 && h[2] == 0x44 && h[3] == 0x46) return "application/pdf";   // %PDF
            if (h[0] == 0x50 && h[1] == 0x4B && h[2] == 0x03 && h[3] == 0x04) return "application/zip";   // PK..

            if (n >= 12 && h[0] == 0x52 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x46 &&
                h[8] == 0x57 && h[9] == 0x45 && h[10] == 0x42 && h[11] == 0x50)
                return "image/webp";

            return null;
        }

        // ===================== Mensajes =====================

        private void MostrarError(string mensaje)
        {
            lblExito.Visible = false;
            lblError.Text = Server.HtmlEncode(mensaje);
            lblError.Visible = true;
        }

        private void MostrarExito(string mensaje)
        {
            lblError.Visible = false;
            lblExito.Text = Server.HtmlEncode(mensaje);
            lblExito.Visible = true;
        }

        // Arma el script del modal de confirmación con el mensaje traducido
        private string ScriptConfirmar(string mensaje)
        {
            string msg = Traducir(mensaje).Replace("\\", "\\\\").Replace("'", "\\'");
            return "return saConfirmar(this, '" + msg + "');";
        }
    }
    // Un bloque de la línea de tiempo (público para que el Repeater lo lea con Eval)
    public class ItemLineaTiempo
    {
        public DateTime Fecha { get; set; }
        public string Autor { get; set; }
        public string Titulo { get; set; }
        public string Texto { get; set; }
        public string Clase { get; set; }               // tl-cliente | tl-artista | tl-sistema
        public List<ArchivoBE> Archivos { get; set; } = new List<ArchivoBE>();
        public string FechaTexto { get { return Fecha.ToString("dd/MM/yyyy HH:mm"); } }
    }
}