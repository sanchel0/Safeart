using BLL;
using Services;
using System;
using System.Web;
using System.Web.SessionState;

namespace Safeart
{
    public class Comprobante : IHttpHandler, IRequiresSessionState
    {
        public void ProcessRequest(HttpContext ctx)
        {
            if (!SessionManager.IsLogged)
            {
                ctx.Response.StatusCode = 401;
                ctx.Response.Write(T("Debe iniciar sesión."));
                return;
            }

            int id;
            if (!int.TryParse(ctx.Request.QueryString["id"], out id))
            {
                ctx.Response.StatusCode = 400;
                ctx.Response.Write(T("Solicitud inválida."));
                return;
            }

            try
            {
                string tipo = (ctx.Request.QueryString["tipo"] ?? "").ToLowerInvariant();
                string nombre;
                byte[] pdf;

                switch (tipo)
                {
                    case "factura":   // id = pagoId
                        pdf = new FacturaBLL().GenerarPdf(id, out nombre);
                        break;
                    case "trx":       // id = transaccionId (liquidación o reembolso)
                        pdf = new ComprobanteBLL().GenerarPdf(id, out nombre);
                        break;
                    case "reemsus":   // id = reembolsoId
                        pdf = new ComprobanteBLL().GenerarPdfReembolsoSuscripcion(id, out nombre);
                        break;
                    default:
                        throw new Exception("El documento solicitado no existe o no le pertenece.");
                }

                ctx.Response.Clear();
                ctx.Response.ContentType = "application/pdf";
                ctx.Response.AddHeader("Content-Disposition", "inline; filename=\"" + nombre + "\"");
                ctx.Response.AddHeader("Content-Length", pdf.Length.ToString());
                ctx.Response.BinaryWrite(pdf);
            }
            catch (Exception ex)
            {
                ctx.Response.Clear();
                ctx.Response.TrySkipIisCustomErrors = true;
                ctx.Response.StatusCode = 404;
                ctx.Response.ContentType = "text/plain";
                ctx.Response.Write(T(ex.Message));   // no ex.ToString()
            }
        }

        public bool IsReusable { get { return false; } }

        private string T(string clave)
        {
            if (string.IsNullOrEmpty(clave))
                return clave;

            return TranslationService.Translate(clave);
        }
    }
}