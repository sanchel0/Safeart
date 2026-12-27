using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;

namespace Safeart
{
    public partial class AuditoriaEventos : BasePage
    {
        private EventoBLL _eventoBLL = new EventoBLL();
        protected override Patente? PatenteRequerida => Patente.AuditoriaEventos;
        protected void Page_Load(object sender, EventArgs e)
        {
            ConfigurarXml();

            if (!IsPostBack)
            {
                bool res = new DigitoVerificadorBLL().HayInconsistencias();
                if (res)
                {
                    Response.Redirect("~/Mantenimiento.aspx", false);
                    Context.ApplicationInstance.CompleteRequest(); // Importante para cortar la ejecución actual
                    return;
                }
                // Archiva lo que tenga más de 30 días (si falla, no bloquea la pantalla)
                try { EventoBLL.ArchivarAntiguos(); } catch { }

                CargarEnumEnDropDown<Modulo>(cboModulo);
                CargarEnumEnDropDown<Criticidad>(cboCriticidad);
                CargarEnumEnDropDown<Operacion>(cboOperacion); 
                //CargarOperacionesDesdeBD(cboOperacion);
                RestaurarRangoPorDefecto();
                BuscarYMostrar();
            }
        }

        private void ConfigurarXml()
        {
            xmlEventos.Texto = Traducir("Exportar Resultados a XML");
            xmlEventos.Raiz = Traducir("Eventos");
            xmlEventos.Elemento = Traducir("Evento");
            xmlEventos.NombreArchivo = "eventos";

            xmlEventos.Filtros = new Dictionary<string, string>
    {
        { Traducir("Usuario"), txtUsername.Text },
        { Traducir("Desde"), dtpInicio.Text },
        { Traducir("Hasta"), dtpFin.Text },
        { Traducir("Módulo"), cboModulo.SelectedValue },
        { Traducir("Operación"), cboOperacion.SelectedValue },
        { Traducir("Criticidad"), cboCriticidad.SelectedValue }
    };

            xmlEventos.Traductor = Traducir;
            xmlEventos.TraductorValor = TraducirValorXml;

            // Proyección plana: el control exporta una etiqueta por propiedad
            xmlEventos.ProveedorDatos = () => ObtenerEventosFiltrados().Select(ev => new
            {
                Usuario = ev.Usuario?.Username,
                Fecha = ev.Fecha.ToString("yyyy-MM-dd"),
                Hora = ev.Hora.ToString("HH:mm:ss"),
                Modulo = ev.Modulo.ToString(),
                Operacion = ev.Operacion,
                Criticidad = ev.Criticidad.ToString()
            }).ToList();
        }

        private string TraducirValorXml(string propiedad, string valor)
        {
            switch (propiedad)
            {
                case "Modulo":
                case "Criticidad":
                    return Traducir(valor);
                default:
                    return valor;
            }
        }

        // ===================== Consulta =====================

        private void RestaurarRangoPorDefecto()
        {
            dtpInicio.Text = DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd");
            dtpFin.Text = DateTime.Now.ToString("yyyy-MM-dd");
        }

        private static DateTime? ParsearFecha(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return null;
            return DateTime.ParseExact(texto.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        // Cada filtro es independiente: lo vacío se manda como null
        private List<Evento> ObtenerEventosFiltrados()
        {
            DateTime? fechaInicio = ParsearFecha(dtpInicio.Text);
            DateTime? fechaFin = ParsearFecha(dtpFin.Text);

            if (fechaInicio.HasValue && fechaFin.HasValue)
                _eventoBLL.ValidarFechas(fechaInicio.Value, fechaFin.Value);

            string username = string.IsNullOrWhiteSpace(txtUsername.Text) ? null : txtUsername.Text.Trim();
            string modulo = string.IsNullOrEmpty(cboModulo.SelectedValue) ? null : cboModulo.SelectedValue;
            string operacion = string.IsNullOrEmpty(cboOperacion.SelectedValue) ? null : cboOperacion.SelectedValue;
            string criticidad = string.IsNullOrEmpty(cboCriticidad.SelectedValue) ? null : cboCriticidad.SelectedValue;

            return _eventoBLL.GetEventosFiltrados(username, fechaInicio, fechaFin, modulo, operacion, criticidad)
                   ?? new List<Evento>();
        }

        private void BuscarYMostrar()
        {
            try
            {
                var lista = ObtenerEventosFiltrados();

                dgvEventos.DataSource = lista.Select(ev => new
                {
                    ID = ev.EventoId,
                    Usuario = ev.Usuario?.Username,
                    Fecha = ev.Fecha.ToString("dd/MM/yyyy"),
                    Hora = ev.Hora.ToString("HH:mm:ss"),
                    Modulo = Traducir(ev.Modulo.ToString()),
                    Operacion = Traducir(ev.Operacion),
                    Criticidad = Traducir(ev.Criticidad.ToString())
                }).ToList();
                dgvEventos.DataBind();

                MostrarMensaje("", false);
            }
            catch (Exception ex)
            {
                string mensajeTraducido = TraducirError(ex.Message);
                MostrarMensaje(mensajeTraducido, true);
                RegistrarError(ex);
            }
        }

        protected void btnAplicar_Click(object sender, EventArgs e)
        {
            dgvEventos.PageIndex = 0; // filtro nuevo => primera página
            BuscarYMostrar();
        }

        protected void dgvEventos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            dgvEventos.PageIndex = e.NewPageIndex;
            BuscarYMostrar();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            cboModulo.ClearSelection();
            cboOperacion.ClearSelection();
            cboCriticidad.ClearSelection();
            RestaurarRangoPorDefecto();

            dgvEventos.PageIndex = 0;
            BuscarYMostrar();
            MostrarMensaje(Traducir("Filtros limpiados correctamente."), false);
        }

        // ===================== Exportar XML =====================

        /*protected void btnExportarXML_Click(object sender, EventArgs e)
        {
            try
            {
                var lista = ObtenerEventosFiltrados();

                var doc = new XDocument(
                    new XDeclaration("1.0", "utf-8", "yes"),
                    new XElement("Eventos",
                        lista.Select(ev => new XElement("Evento",
                            new XElement("Usuario", ev.Usuario?.Username),
                            new XElement("Fecha", ev.Fecha.ToString("yyyy-MM-dd")),
                            new XElement("Hora", ev.Hora.ToString("HH:mm:ss")),
                            new XElement("Modulo", ev.Modulo.ToString()),
                            new XElement("Operacion", ev.Operacion.ToString()),
                            new XElement("Criticidad", ev.Criticidad.ToString())
                        ))
                    )
                );

                string nombre = $"Eventos_{DateTime.Now:yyyyMMdd_HHmmss}.xml";

                using (var ms = new MemoryStream())
                {
                    var settings = new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true };
                    using (var writer = XmlWriter.Create(ms, settings))
                    {
                        doc.Save(writer);
                    }

                    Response.Clear();
                    Response.ContentType = "application/xml";
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + nombre);
                    Response.BinaryWrite(ms.ToArray());
                    Response.Flush();
                    Response.SuppressContent = true; // Previene que se envíe contenido adicional de la página
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
            }
            catch (Exception ex)
            {
                string mensajeTraducido = TraducirError(ex.Message);
                MostrarMensaje(mensajeTraducido, true);
                RegistrarError(ex);
            }
        }*/

        // ===================== Helpers =====================

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            Response.Redirect("Index.aspx", false);
        }

        private void RegistrarError(Exception ex)
        {
            /*try { EventoBLL.Insert(Operacion.Error); }
            catch { }*/
        }

        private void CargarOperacionesDesdeBD(DropDownList ddl)
        {
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("-- Seleccione --", ""));

            // Se unen las de Eventos y las del historial para poder filtrar por operaciones viejas
            foreach (var op in _eventoBLL.GetOperaciones())
                ddl.Items.Add(new ListItem(op, op));
        }

        private void CargarEnumEnDropDown<T>(DropDownList ddl) where T : Enum
        {
            ddl.Items.Clear();
            // Traducir la opción por defecto
            string seleccionarTexto = Traducir("-- Seleccione --");
            ddl.Items.Add(new ListItem(seleccionarTexto, ""));

            foreach (var value in Enum.GetValues(typeof(T)))
            {
                string enumName = value.ToString();

                // Traducimos el nombre del enum usando el JSON
                string textoTraducido = Traducir(enumName);

                ddl.Items.Add(new ListItem(textoTraducido, enumName));
            }
        }

        private void MostrarMensaje(string mensaje, bool esError)
        {
            if (string.IsNullOrEmpty(mensaje))
            {
                lblMensaje.Visible = false;
                lblMensaje.Text = "";
                return;
            }

            lblMensaje.Text = Server.HtmlEncode(mensaje);
            lblMensaje.Visible = true;
            lblMensaje.CssClass = esError ? "sa-alert-error" : "sa-alert-success";
        }

        protected void dgvEventos_RowCreated(object sender, GridViewRowEventArgs e)
        {
            // 1. TRADUCIR ENCABEZADOS DE LAS COLUMNAS
            if (e.Row.RowType == DataControlRowType.Header)
            {
                foreach (TableCell cell in e.Row.Cells)
                {
                    // El texto actual de la celda del encabezado es el nombre de la propiedad (ej: "Usuario", "Fecha", "Modulo")
                    string headerOriginal = cell.Text;

                    // Intentamos traducirlo con el JSON (ej: "Usuario" -> "User")
                    string headerTraducido = Traducir(headerOriginal);

                    cell.Text = headerTraducido;
                }
            }

            // 2. TRADUCIR CELDAS DE DATOS (OPCIONAL SI QUERÉS TRADUCIR CONTENIDO INTERNO)
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                foreach (TableCell cell in e.Row.Cells)
                {
                    string cellText = cell.Text;

                    // Si el texto de la celda coincide con una clave de traducción (como un Enum de Módulo u Operación), la traduce
                    string cellTraducida = Traducir(cellText);

                    if (cellTraducida != cellText)
                    {
                        cell.Text = cellTraducida;
                    }
                }
            }
        }
    }
}