using BE;
using PdfSharp.Drawing.Layout;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    internal static class FacturaPdf
    {
        private static readonly CultureInfo AR = new CultureInfo("es-AR");

        // Datos simulados del emisor
        private const string EmisorNombre = "SafeArt Plataforma";
        private const string EmisorCuit = "30-00000000-0";
        private const string EmisorCondicion = "Responsable Inscripto";

        public static byte[] Crear(FacturaBE f)
        {
            var doc = new PdfDocument();
            doc.Info.Title = TranslationService.Translate("Factura") + " " + f.Tipo + " " + f.NumeroCompleto;
            doc.Info.Author = "SafeArt";

            PdfPage page = doc.AddPage();
            page.Size = PdfSharp.PageSize.A4;

            var fTitulo = new XFont("Arial", 18, XFontStyle.Bold);
            var fMarca = new XFont("Arial", 11, XFontStyle.Regular);
            var fLetra = new XFont("Arial", 30, XFontStyle.Bold);
            var fLabel = new XFont("Arial", 10, XFontStyle.Bold);
            var fValor = new XFont("Arial", 11, XFontStyle.Regular);
            var fTotal = new XFont("Arial", 14, XFontStyle.Bold);
            var fPie = new XFont("Arial", 8, XFontStyle.Italic);

            using (XGraphics g = XGraphics.FromPdfPage(page))
            {
                double w = page.Width, m = 40;

                // Encabezado con la letra de la factura al centro
                g.DrawRectangle(new XSolidBrush(XColor.FromArgb(37, 99, 235)), 0, 0, w, 95);
                g.DrawString("SafeArt", fMarca, XBrushes.White, m, 30);
                g.DrawString(TranslationService.Translate("FACTURA"), fTitulo, XBrushes.White, m, 62);
                g.DrawRectangle(new XSolidBrush(XColor.FromArgb(255, 255, 255)), w / 2 - 28, 18, 56, 56);
                g.DrawString(f.Tipo, fLetra, XBrushes.Black, new XRect(w / 2 - 28, 26, 56, 44), XStringFormats.TopCenter);
                g.DrawString("N° " + f.NumeroCompleto, fMarca, XBrushes.White, new XRect(m, 30, w - 2 * m, 20), XStringFormats.TopRight);
                g.DrawString(f.Fecha.ToString("dd/MM/yyyy HH:mm"), fMarca, XBrushes.White, new XRect(m, 50, w - 2 * m, 20), XStringFormats.TopRight);

                double y = 125;

                // Emisor
                g.DrawString(TranslationService.Translate("EMISOR"), fLabel, XBrushes.Gray, m, y); y += 20;
                y = Fila(g, TranslationService.Translate("Razón social"), EmisorNombre, m, y, fLabel, fValor);
                y = Fila(g, "CUIT", EmisorCuit, m, y, fLabel, fValor);
                y = Fila(g, TranslationService.Translate("Condición frente al IVA"), TranslationService.Translate(EmisorCondicion), m, y, fLabel, fValor);

                y += 8; g.DrawLine(XPens.LightGray, m, y, w - m, y); y += 20;

                // Receptor (foto histórica guardada en la factura)
                g.DrawString(TranslationService.Translate("CLIENTE"), fLabel, XBrushes.Gray, m, y); y += 20;
                y = Fila(g, TranslationService.Translate("Razón social"), f.RazonSocial, m, y, fLabel, fValor);
                y = Fila(g, "CUIT/CUIL", FormatearCuit(f.CuitCuil), m, y, fLabel, fValor);
                y = Fila(g, TranslationService.Translate("Condición frente al IVA"), TranslationService.Translate(f.CondicionIVA), m, y, fLabel, fValor);

                y += 8; g.DrawLine(XPens.LightGray, m, y, w - m, y); y += 20;

                // Detalle
                g.DrawString(TranslationService.Translate("Detalle"), fLabel, XBrushes.Gray, m, y);
                new XTextFormatter(g).DrawString(FormatearDetalle(f.Detalle), fValor, XBrushes.Black,
                    new XRect(m, y + 6, w - 2 * m, 40), XStringFormats.TopLeft);
                y += 60;

                g.DrawLine(XPens.LightGray, m, y, w - m, y); y += 20;

                // Importes
                y = Fila(g, TranslationService.Translate("Importe neto"), f.Neto.ToString("C2", AR), m, y, fLabel, fValor);
                y = Fila(g, TranslationService.Translate("IVA") + " " + f.AlicuotaIva.ToString("0.##", AR) + "%",
    f.Iva.ToString("C2", AR), m, y, fLabel, fValor);
                y += 10;
                g.DrawString(TranslationService.Translate("Importe total"), fTotal, XBrushes.Black, m, y);
                g.DrawString(f.Total.ToString("C2", AR), fTotal, XBrushes.Black,
                    new XRect(m, y - 12, w - 2 * m, 20), XStringFormats.TopRight);
                y += 40;

                y = Fila(g, "CAE", f.Cae, m, y, fLabel, fValor);

                g.DrawString(TranslationService.Translate("Documento generado por SafeArt."),
                    fPie, XBrushes.Gray, m, page.Height - 40);
            }

            using (var ms = new MemoryStream())
            {
                doc.Save(ms, false);
                return ms.ToArray();
            }
        }

        private static string FormatearCuit(string c) =>
            c != null && c.Length == 11 ? c.Substring(0, 2) + "-" + c.Substring(2, 8) + "-" + c.Substring(10) : c;

        private static double Fila(XGraphics g, string label, string valor, double m, double y, XFont fl, XFont fv)
        {
            g.DrawString(label, fl, XBrushes.Gray, m, y);
            g.DrawString(string.IsNullOrEmpty(valor) ? "—" : valor, fv, XBrushes.Black, m + 190, y);
            return y + 22;
        }

        private static string FormatearDetalle(string detalle)
        {
            if (string.IsNullOrWhiteSpace(detalle))
                return "—";

            const string prefijoPedido = "Pedido #";
            if (detalle.StartsWith(prefijoPedido, StringComparison.OrdinalIgnoreCase))
            {
                string resto = detalle.Substring(prefijoPedido.Length); // ej: "12 - Diseño de personaje"
                int sepIdx = resto.IndexOf(" - ", StringComparison.Ordinal);

                if (sepIdx >= 0)
                {
                    string numeroPedido = resto.Substring(0, sepIdx).Trim();
                    string tituloServicio = resto.Substring(sepIdx + 3).Trim();
                    string tituloTraducido = TranslationService.Translate(tituloServicio);

                    return TranslationService.Translate("Pedido #") + numeroPedido + " - " + tituloTraducido;
                }

                return TranslationService.Translate("Pedido #") + resto;
            }

            const string prefijoSuscripcion = "Suscripción ";
            if (detalle.StartsWith(prefijoSuscripcion, StringComparison.OrdinalIgnoreCase))
            {
                // ej: "Plan Pro (09/12/2026 al 09/01/2027)"
                string resto = detalle.Substring(prefijoSuscripcion.Length).Trim();
                string planParte = resto;
                string rangoParte = string.Empty;

                int parenIdx = resto.IndexOf(" (", StringComparison.Ordinal);
                if (parenIdx >= 0)
                {
                    planParte = resto.Substring(0, parenIdx).Trim();
                    rangoParte = resto.Substring(parenIdx + 1); // "(09/12/2026 al 09/01/2027)"
                    rangoParte = rangoParte.Replace(" al ", " " + TranslationService.Translate("al") + " ");
                }

                string planTraducido = TranslationService.Translate(planParte);
                string resultado = TranslationService.Translate("Suscripción") + " " + planTraducido;

                if (!string.IsNullOrEmpty(rangoParte))
                    resultado += " " + rangoParte;

                return resultado;
            }

            return TranslationService.Translate(detalle);
        }
    }
}
