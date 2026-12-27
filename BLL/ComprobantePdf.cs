using BE;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Pdf;
using Services;
using System.Globalization;
using System.IO;

namespace BLL
{
    internal static class ComprobantePdf
    {
        private static readonly CultureInfo AR = new CultureInfo("es-AR");

        private static XColor ColorEncabezado(TipoComprobante t)
        {
            switch (t)
            {
                case TipoComprobante.Liquidacion: return XColor.FromArgb(22, 163, 74);  // verde
                case TipoComprobante.Reembolso: return XColor.FromArgb(234, 120, 40); // naranja
                default: return XColor.FromArgb(37, 99, 235);  // azul
            }
        }

        public static byte[] Crear(ComprobanteBE c)
        {
            var doc = new PdfDocument();
            string titulo = TranslationService.Translate(c.Titulo);
            doc.Info.Title = titulo + " " + c.Numero;
            doc.Info.Author = "SafeArt";

            PdfPage page = doc.AddPage();
            page.Size = PdfSharp.PageSize.A4;

            var fTitulo = new XFont("Arial", 18, XFontStyle.Bold);
            var fMarca = new XFont("Arial", 11, XFontStyle.Regular);
            var fLabel = new XFont("Arial", 10, XFontStyle.Bold);
            var fValor = new XFont("Arial", 11, XFontStyle.Regular);
            var fTotal = new XFont("Arial", 14, XFontStyle.Bold);
            var fPie = new XFont("Arial", 8, XFontStyle.Italic);

            using (XGraphics g = XGraphics.FromPdfPage(page))
            {
                double w = page.Width;
                double m = 40;

                // Encabezado
                g.DrawRectangle(new XSolidBrush(ColorEncabezado(c.Tipo)), 0, 0, w, 95);
                g.DrawString("SafeArt", fMarca, XBrushes.White, m, 30);
                g.DrawString(titulo, fTitulo, XBrushes.White, m, 62);

                double y = 130;

                // Campos comunes a liquidación y reembolso
                y = Fila(g, TranslationService.Translate("N° de comprobante"), c.Numero, m, y, fLabel, fValor);
                y = Fila(g, TranslationService.Translate("Fecha"), c.Fecha.ToString("dd/MM/yyyy HH:mm"), m, y, fLabel, fValor);
                y = Fila(g, TranslationService.Translate(c.EtiquetaParte), c.Parte, m, y, fLabel, fValor);

                if (!string.IsNullOrEmpty(c.CuitCuil))
                    y = Fila(g, "CUIT/CUIL", FormatearCuit(c.CuitCuil), m, y, fLabel, fValor);

                y = Fila(g, TranslationService.Translate(c.EtiquetaConcepto), c.Concepto, m, y, fLabel, fValor);

                // Opcionales según tipo
                if (c.PedidoId.HasValue)
                    y = Fila(g, TranslationService.Translate("Pedido N°"), c.PedidoId.Value.ToString(), m, y, fLabel, fValor);

                if (c.Tipo == TipoComprobante.Liquidacion)
                {
                    y = Fila(g, TranslationService.Translate("CBU / Alias de cobro"),
                        string.IsNullOrWhiteSpace(c.CbuAlias) ? TranslationService.Translate("No registrado") : c.CbuAlias,
                        m, y, fLabel, fValor);
                }

                y = Fila(g, TranslationService.Translate("Estado"), TranslationService.Translate(c.Estado), m, y, fLabel, fValor);

                y += 10;
                g.DrawLine(XPens.LightGray, m, y, w - m, y);
                y += 25;

                if (c.Tipo == TipoComprobante.Liquidacion)
                {
                    // Desglose: bruto - comisión = neto
                    string pct = c.Porcentaje.HasValue
                        ? " (" + c.Porcentaje.Value.ToString("0.##", AR) + "%)"
                        : "";
                    y = Fila(g, TranslationService.Translate("Monto bruto"), (c.MontoBruto ?? c.Monto).ToString("C2", AR), m, y, fLabel, fValor);
                    y = Fila(g, TranslationService.Translate("Comisión SafeArt") + pct, "- " + (c.Comision ?? 0m).ToString("C2", AR), m, y, fLabel, fValor);
                    y += 10;
                    Total(g, TranslationService.Translate("Monto neto acreditado"), c.Monto, m, y, w, fTotal);
                }
                else // Reembolso
                {
                    y = Fila(g, TranslationService.Translate("Medio de pago original"), NombreMedio(c.MedioPago), m, y, fLabel, fValor);
                    y = Fila(g, TranslationService.Translate("Referencia de pago"),
                        c.PagoOrigenId.HasValue ? TranslationService.Translate("Pago #") + c.PagoOrigenId.Value : null, m, y, fLabel, fValor);
                    y = Fila(g, TranslationService.Translate("Tipo de reembolso"),
                        TranslationService.Translate(c.TipoReembolso), m, y, fLabel, fValor);
                    y += 6;

                    if (!string.IsNullOrEmpty(c.Detalle))
                    {
                        var tf = new XTextFormatter(g);
                        g.DrawString(TranslationService.Translate("Detalle"), fLabel, XBrushes.Gray, m, y);
                        tf.DrawString(TranslationService.Translate(c.Detalle), fValor, XBrushes.Black,
                            new XRect(m, y + 6, w - 2 * m, 50), XStringFormats.TopLeft);
                        y += 70;
                    }

                    Total(g, TranslationService.Translate("Monto reembolsado"), c.Monto, m, y, w, fTotal);
                }

                g.DrawString(TranslationService.Translate("Documento generado por SafeArt (simulación académica)."),
                    fPie, XBrushes.Gray, m, page.Height - 40);
            }

            using (var ms = new MemoryStream())
            {
                doc.Save(ms, false);
                return ms.ToArray();
            }
        }

        private static double Fila(XGraphics g, string label, string valor, double m, double y, XFont fl, XFont fv)
        {
            g.DrawString(label, fl, XBrushes.Gray, m, y);
            g.DrawString(string.IsNullOrEmpty(valor) ? "—" : valor, fv, XBrushes.Black, m + 190, y);
            return y + 24;
        }

        private static void Total(XGraphics g, string etiqueta, decimal monto, double m, double y, double w, XFont f)
        {
            g.DrawString(etiqueta, f, XBrushes.Black, m, y);
            g.DrawString(monto.ToString("C2", AR), f, XBrushes.Black,
                new XRect(m, y - 12, w - 2 * m, 20), XStringFormats.TopRight);
        }

        private static string FormatearCuit(string c)
        {
            return c != null && c.Length == 11
                ? c.Substring(0, 2) + "-" + c.Substring(2, 8) + "-" + c.Substring(10)
                : c;
        }

        internal static string NombreMedio(string medio)
        {
            if (medio == "TarjetaCredito") return TranslationService.Translate("Tarjeta de crédito");
            if (medio == "TarjetaDebito") return TranslationService.Translate("Tarjeta de débito");
            return TranslationService.Translate(medio);
        }

        /*private static XColor ColorEncabezado(TipoComprobante t)
        {
            switch (t)
            {
                case TipoComprobante.Liquidacion: return XColor.FromArgb(22, 163, 74);   // verde
                case TipoComprobante.Reembolso: return XColor.FromArgb(234, 120, 40);    // naranja
                default: return XColor.FromArgb(37, 99, 235);                            // azul
            }
        }

        public static byte[] Crear(ComprobanteBE c)
        {
            var doc = new PdfDocument();
            doc.Info.Title = c.Titulo + " " + c.Numero;
            doc.Info.Author = "SafeArt";

            PdfPage page = doc.AddPage();
            page.Size = PdfSharp.PageSize.A4;

            var fTitulo = new XFont("Arial", 18, XFontStyle.Bold);
            var fMarca = new XFont("Arial", 11, XFontStyle.Regular);
            var fLabel = new XFont("Arial", 10, XFontStyle.Bold);
            var fValor = new XFont("Arial", 11, XFontStyle.Regular);
            var fTotal = new XFont("Arial", 14, XFontStyle.Bold);
            var fPie = new XFont("Arial", 8, XFontStyle.Italic);

            using (XGraphics g = XGraphics.FromPdfPage(page))
            {
                double w = page.Width;
                double m = 40;

                // Encabezado
                g.DrawRectangle(new XSolidBrush(ColorEncabezado(c.Tipo)), 0, 0, w, 95);
                g.DrawString("SafeArt", fMarca, XBrushes.White, m, 30);
                g.DrawString(c.Titulo, fTitulo, XBrushes.White, m, 62);

                double y = 130;

                // Campos comunes a los tres tipos
                y = Fila(g, TranslationService.Translate("N° de comprobante"), c.Numero, m, y, fLabel, fValor);
                y = Fila(g, TranslationService.Translate("Fecha"), c.Fecha.ToString("dd/MM/yyyy HH:mm"), m, y, fLabel, fValor);
                y = Fila(g, TranslationService.Translate(c.EtiquetaParte), c.Parte, m, y, fLabel, fValor);
                y = Fila(g, TranslationService.Translate(c.EtiquetaConcepto), c.Concepto, m, y, fLabel, fValor);

                // Opcionales: se muestran solo si el tipo los tiene
                if (c.PedidoId.HasValue)
                    y = Fila(g, TranslationService.Translate("Pedido N°"), c.PedidoId.Value.ToString(), m, y, fLabel, fValor);
                if (!string.IsNullOrEmpty(c.MedioPago))
                    y = Fila(g, TranslationService.Translate("Medio de pago"), NombreMedio(c.MedioPago), m, y, fLabel, fValor);
                y = Fila(g, TranslationService.Translate("Estado"), TranslationService.Translate(c.Estado), m, y, fLabel, fValor);

                y += 10;
                g.DrawLine(XPens.LightGray, m, y, w - m, y);
                y += 25;

                if (c.Tipo == TipoComprobante.Liquidacion)
                {
                    // Desglose: bruto - comisión = neto
                    string pct = c.Porcentaje.HasValue
                        ? " (" + c.Porcentaje.Value.ToString("0.##", AR) + "%)"
                        : "";
                    y = Fila(g, TranslationService.Translate("Monto bruto"), (c.MontoBruto ?? c.Monto).ToString("C2", AR), m, y, fLabel, fValor);
                    y = Fila(g, TranslationService.Translate("Comisión SafeArt") + pct, "- " + (c.Comision ?? 0m).ToString("C2", AR), m, y, fLabel, fValor);
                    y += 10;
                    Total(g, TranslationService.Translate("Monto neto acreditado"), c.Monto, m, y, w, fTotal);
                }
                else
                {
                    // Pago (vigencia de la suscripción) y Reembolso (devolución al medio original)
                    if (!string.IsNullOrEmpty(c.Detalle))
                    {
                        var tf = new XTextFormatter(g);
                        g.DrawString(TranslationService.Translate("Detalle"), fLabel, XBrushes.Gray, m, y);
                        tf.DrawString(c.Detalle, fValor, XBrushes.Black,
                            new XRect(m, y + 6, w - 2 * m, 50), XStringFormats.TopLeft);
                        y += 70;
                    }

                    string etiqueta = c.Tipo == TipoComprobante.Reembolso ? TranslationService.Translate("Monto reembolsado") : TranslationService.Translate("Importe total");
                    Total(g, etiqueta, c.Monto, m, y, w, fTotal);
                }

                g.DrawString(TranslationService.Translate("Documento generado por SafeArt."),
                    fPie, XBrushes.Gray, m, page.Height - 40);
            }

            using (var ms = new MemoryStream())
            {
                doc.Save(ms, false);
                return ms.ToArray();
            }
        }

        private static double Fila(XGraphics g, string label, string valor, double m, double y, XFont fl, XFont fv)
        {
            g.DrawString(label, fl, XBrushes.Gray, m, y);
            g.DrawString(string.IsNullOrEmpty(valor) ? "—" : valor, fv, XBrushes.Black, m + 190, y);
            return y + 24;
        }

        private static void Total(XGraphics g, string etiqueta, decimal monto, double m, double y, double w, XFont f)
        {
            g.DrawString(etiqueta, f, XBrushes.Black, m, y);
            g.DrawString(monto.ToString("C2", AR), f, XBrushes.Black,
                new XRect(m, y - 12, w - 2 * m, 20), XStringFormats.TopRight);
        }

        internal static string NombreMedio(string medio)
        {
            if (medio == "TarjetaCredito") return "Tarjeta de crédito";
            if (medio == "TarjetaDebito") return "Tarjeta de débito";
            return TranslationService.Translate(medio);
        }*/
    }
}