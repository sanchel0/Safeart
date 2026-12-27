using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Mail;

namespace Services
{
    // Clase base: contiene el flujo fijo de envío SMTP (se escribe UNA sola vez)
    public abstract class NotificacionCorreo
    {
        // Lee de <appSettings> si existe; si no, usa el valor por defecto
        private static readonly string Remitente = "safeart.soporte@gmail.com";
        private static readonly string Password = "sqat lnzg litw oilm";

        // Únicos destinatarios reales: al resto se les simula el envío
        private static readonly HashSet<string> DestinatariosReales =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "santiagodanielbravo918@gmail.com",
                "918.daniel.bravo.819@gmail.com"
            };

        protected string Destinatario { get; }

        protected NotificacionCorreo(string destinatario)
        {
            Destinatario = destinatario;
        }

        // Devuelve true si se envió (o se simuló) sin problemas
        public bool Enviar()
        {
            // Correo vacío o ficticio: se simula, no se intenta enviar
            if (string.IsNullOrWhiteSpace(Destinatario) ||
                !DestinatariosReales.Contains(Destinatario.Trim()))
            {
                Debug.WriteLine("[CORREO SIMULADO] Para: " + Destinatario +
                                " | Asunto: " + ObtenerAsunto());
                return true;
            }

            try
            {
                using (var mensaje = new MailMessage())
                {
                    mensaje.To.Add(Destinatario.Trim());
                    mensaje.From = new MailAddress(Remitente, TranslationService.Translate("Soporte SafeArt"));
                    mensaje.Subject = ObtenerAsunto();
                    mensaje.Body = ObtenerCuerpo();
                    mensaje.IsBodyHtml = false;

                    MemoryStream ms = null;
                    try
                    {
                        byte[] adjunto = ObtenerAdjuntoPdf();
                        if (adjunto != null)
                        {
                            ms = new MemoryStream(adjunto);
                            mensaje.Attachments.Add(new Attachment(ms, ObtenerNombreAdjunto(), "application/pdf"));
                        }

                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                        using (var smtp = new SmtpClient("smtp.gmail.com", 587))
                        {
                            smtp.EnableSsl = true;
                            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                            smtp.UseDefaultCredentials = false;
                            smtp.Credentials = new NetworkCredential(Remitente, Password);
                            smtp.Send(mensaje);
                        }
                    }
                    finally
                    {
                        ms?.Dispose();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                // Un fallo de correo nunca debe romper el flujo del sistema
                Debug.WriteLine("[CORREO FALLIDO] " + ex.Message);
                return false;
            }
        }

        // Pasos que cada correo concreto debe definir
        protected abstract string ObtenerAsunto();
        protected abstract string ObtenerCuerpo();

        // Hooks opcionales (solo los sobrescribe quien lleva PDF)
        protected virtual byte[] ObtenerAdjuntoPdf() { return null; }
        protected virtual string ObtenerNombreAdjunto() { return null; }
    }
}