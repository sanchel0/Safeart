using BE;
using DAL;
using Services;
using System;
using System.Globalization;
using System.Text;

namespace BLL
{
    public class ComprobanteBLL
    {
        private ComprobanteDAL dal = new ComprobanteDAL();
        private static readonly CultureInfo AR = new CultureInfo("es-AR");

        // Solo transacciones: Liberacion (LIQ) y Reembolso (REM). Las facturas van por FacturaBLL.
        public byte[] GenerarPdf(int transaccionId, out string nombreArchivo)
        {
            ComprobanteBE c = dal.GetTransaccion(transaccionId);

            // Mismo mensaje si no existe, es ajeno o es una comisión (no genera comprobante)
            if (c == null || c.UsuarioDuenioId != SessionManager.User.ID)
                throw new Exception("El comprobante no existe o no le pertenece.");

            nombreArchivo = c.Numero + ".pdf";
            return ComprobantePdf.Crear(c);
        }
        // tipo: "pago" | "trx"
        /*public byte[] GenerarPdf(string tipo, int id, out string nombreArchivo)
        {
            ComprobanteBE c = Obtener(tipo, id);
            nombreArchivo = c.Numero + ".pdf";
            return ComprobantePdf.Crear(c);
        }*/

        // Nunca se confía en el id de la URL: el comprobante debe ser del usuario logueado.
        // Mismo mensaje si no existe o si es de otro (no se puede explorar ids).
        private ComprobanteBE Obtener(string tipo, int id)
        {
            const string noDisponible = "El comprobante no existe o no le pertenece.";
            ComprobanteBE c;

            if (tipo == "pago") c = dal.GetPago(id);
            else if (tipo == "trx") c = dal.GetTransaccion(id);
            else throw new Exception(noDisponible);

            if (c == null || c.UsuarioDuenioId != SessionManager.User.ID)
                throw new Exception(noDisponible);

            return c;
        }

        public byte[] GenerarPdfReembolsoSuscripcion(int reembolsoId, out string nombreArchivo)
        {
            ComprobanteBE c = new ReembolsoSuscripcionDAL().GetComprobante(reembolsoId);
            if (c == null || c.UsuarioDuenioId != SessionManager.User.ID)
                throw new Exception("El comprobante no existe o no le pertenece.");

            nombreArchivo = c.Numero + ".pdf";
            return ComprobantePdf.Crear(c);
        }

        // Para el modal de éxito (?ok=): pago propio y reciente
        public ComprobanteBE GetPagoReciente(int pagoId, int minutos = 30)
        {
            ComprobanteBE c = Obtener("pago", pagoId);
            if ((DateTime.Now - c.Fecha).TotalMinutes > minutos)
                throw new Exception("El pago no es reciente.");
            return c;
        }

        public void EnviarComprobantePago(int pagoId)
        {
            ComprobanteBE c = Obtener("pago", pagoId);
            byte[] pdf = ComprobantePdf.Crear(c);

            UsuarioBE usuario = new UsuarioBLL().GetById(SessionManager.User.ID);
            if (usuario == null || string.IsNullOrWhiteSpace(usuario.Correo))
                throw new Exception("El usuario no tiene un correo registrado.");

            // Traducción de los textos literales del correo
            string hola = TranslationService.Translate("Hola");
            string recibimosPago = TranslationService.Translate("Recibimos tu pago correctamente. Este es el resumen:");
            string lblComprobante = TranslationService.Translate("Comprobante:");
            string lblFecha = TranslationService.Translate("Fecha:");
            string lblMedioPago = TranslationService.Translate("Medio de pago:");
            string lblMontoPagado = TranslationService.Translate("Monto pagado:");
            string msgAdjunto = TranslationService.Translate("Adjuntamos el comprobante en PDF. También podés descargarlo cuando quieras desde Mis Finanzas.");
            string equipoSafeArt = TranslationService.Translate("Equipo SafeArt");

            var sb = new StringBuilder();
            sb.AppendLine(hola + " " + usuario.Nombre + ",");
            sb.AppendLine();
            sb.AppendLine(recibimosPago);
            sb.AppendLine();
            sb.AppendLine(lblComprobante + " " + c.Numero);
            sb.AppendLine(lblFecha + " " + c.Fecha.ToString("dd/MM/yyyy HH:mm"));
            sb.AppendLine(c.EtiquetaConcepto + ": " + c.Concepto);
            if (c.PedidoId.HasValue) sb.AppendLine(TranslationService.Translate("Pedido N°: ") + c.PedidoId.Value);
            if (!string.IsNullOrEmpty(c.Detalle)) sb.AppendLine(c.Detalle);
            sb.AppendLine(lblMedioPago + " " + ComprobantePdf.NombreMedio(c.MedioPago));
            sb.AppendLine(lblMontoPagado + " " + c.Monto.ToString("C2", AR));
            sb.AppendLine();
            sb.AppendLine(msgAdjunto);
            sb.AppendLine();
            sb.AppendLine(equipoSafeArt);

            // Definir el correo autorizado para envíos reales
            //string correoAutorizado = "santiagodanielbravo918@gmail.com";
            CorreoService.Enviar(TipoCorreo.ComprobantePago, new DatosCorreo
            {
                Destinatario = usuario.Correo,
                NumeroComprobante = c.Numero,
                Cuerpo = sb.ToString(),
                AdjuntoPdf = pdf
            });
            EventoBLL.Insert(Operacion.EnviarComprobante);
        }
    }
}