using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml;

namespace BLL
{
    public static class XmlExportBLL
    {
        // Una propiedad pública por elemento hijo; las nulas se omiten
        public static byte[] Generar(string raiz, string elemento, IEnumerable datos, IDictionary<string, string> filtros)
        {
            List<object> lista = datos.Cast<object>().ToList();

            var root = new XElement(raiz,
                new XAttribute("generado", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")),
                new XAttribute("cantidad", lista.Count));

            if (filtros != null && filtros.Count > 0)
                root.Add(new XElement("Filtros", filtros.Select(f => new XElement(f.Key, f.Value ?? ""))));

            foreach (object item in lista)
            {
                var el = new XElement(elemento);
                foreach (var p in item.GetType().GetProperties())
                {
                    if (!p.CanRead || p.GetIndexParameters().Length > 0) continue;
                    object v = p.GetValue(item, null);
                    if (v == null) continue;
                    el.Add(new XElement(p.Name, Formatear(v)));
                }
                root.Add(el);
            }

            var doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
            var settings = new XmlWriterSettings { Encoding = new System.Text.UTF8Encoding(false), Indent = true };

            using (var ms = new MemoryStream())
            {
                using (var w = XmlWriter.Create(ms, settings)) doc.Save(w);
                return ms.ToArray();
            }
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
