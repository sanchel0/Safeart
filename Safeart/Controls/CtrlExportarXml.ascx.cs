using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml;
using System.Xml.Linq;

namespace Safeart
{
    public partial class CtrlExportarXml : UserControl
    {
        // La página los asigna en cada request (en su Page_Load)
        public string Texto { get { return btnExportar.Text; } set { btnExportar.Text = value; } }
        public string NombreArchivo { get; set; }      // sin extensión
        public string Raiz { get; set; }               // ya traducida por la página
        public string Elemento { get; set; }           // ya traducido por la página
        public Func<IEnumerable> ProveedorDatos { get; set; }   // devuelve TODOS los datos filtrados
        public IDictionary<string, string> Filtros { get; set; }

        // Traduce nombres de etiquetas (propiedades, "Filtros", atributos). Ej: Traductor = Traducir;
        public Func<string, string> Traductor { get; set; }

        // Propiedades cuyo VALOR (string) también se traduce. Ej: { "Tipo" }
        public ICollection<string> PropiedadesValorTraducible { get; set; }
        // Traductor de VALORES (por propiedad). Ej: (prop, valor) => ...
        public Func<string, string, string> TraductorValor { get; set; }

        protected void btnExportar_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;
            byte[] xml;

            try
            {
                if (ProveedorDatos == null) throw new Exception("El exportador no está configurado.");
                xml = GenerarXml(ProveedorDatos());
            }
            catch (Exception ex)
            {
                lblError.Text = Server.HtmlEncode(ex.Message);
                lblError.Visible = true;
                return;
            }

            string archivo = (NombreArchivo ?? "export") + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xml";

            Response.Clear();
            Response.ContentType = "application/xml; charset=utf-8";
            Response.AddHeader("Content-Disposition", "attachment; filename=\"" + archivo + "\"");
            Response.AddHeader("Content-Length", xml.Length.ToString());
            Response.BinaryWrite(xml);
            Response.Flush();
            Response.SuppressContent = true;
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }

        // ---------- Generación del XML ----------

        private byte[] GenerarXml(IEnumerable datos)
        {
            List<object> lista = datos.Cast<object>().ToList();

            var root = new XElement(Nombre(Raiz),
                new XAttribute(Nombre(T("generado")), DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")),
                new XAttribute(Nombre(T("cantidad")), lista.Count));

            if (Filtros != null && Filtros.Count > 0)
                root.Add(new XElement(Nombre(T("Filtros")),
                    Filtros.Select(f => new XElement(Nombre(f.Key), f.Value ?? ""))));

            foreach (object item in lista)
            {
                var el = new XElement(Nombre(Elemento));
                foreach (var p in item.GetType().GetProperties())
                {
                    if (!p.CanRead || p.GetIndexParameters().Length > 0) continue;
                    object v = p.GetValue(item, null);
                    if (v == null) continue;

                    string texto = Formatear(v);
                    if (TraductorValor != null && (v is string || v is Enum))
                        texto = TraductorValor(p.Name, texto);
                    else if ((v is string || v is Enum) && PropiedadesValorTraducible != null && PropiedadesValorTraducible.Contains(p.Name))
                        texto = T(texto);

                    el.Add(new XElement(Nombre(T(p.Name)), texto));
                }
                root.Add(el);
            }

            var doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
            var settings = new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true };

            using (var ms = new MemoryStream())
            {
                using (var w = XmlWriter.Create(ms, settings)) doc.Save(w);
                return ms.ToArray();
            }
        }

        private string T(string clave)
        {
            return Traductor != null ? Traductor(clave) : clave;
        }

        // Un nombre de etiqueta XML no puede tener espacios ni caracteres raros
        private static string Nombre(string s)
        {
            return XmlConvert.EncodeLocalName((s ?? "").Replace(" ", ""));
        }

        private static string Formatear(object v)
        {
            if (v is DateTime) return ((DateTime)v).ToString("yyyy-MM-ddTHH:mm:ss");
            if (v is decimal) return ((decimal)v).ToString("0.00", CultureInfo.InvariantCulture);
            if (v is IFormattable) return ((IFormattable)v).ToString(null, CultureInfo.InvariantCulture);
            return v.ToString();
        }
    }
}