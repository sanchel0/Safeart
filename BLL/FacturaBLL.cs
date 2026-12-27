using BE;
using DAL;
using Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class FacturaBLL
    {
        public const decimal AlicuotaIva = 21m;
        private const string PuntoVenta = "0001";

        private FacturaDAL dal = new FacturaDAL();
        private static readonly Random rnd = new Random();
        private static readonly object lk = new object();
        private static readonly CultureInfo AR = new CultureInfo("es-AR");

        // Neto (precio del servicio) -> neto + IVA
        public static ResumenCobroBE CalcularCobro(decimal neto)
        {
            decimal iva = Math.Round(neto * AlicuotaIva / 100m, 2, MidpointRounding.AwayFromZero);
            return new ResumenCobroBE { Neto = neto, AlicuotaIva = AlicuotaIva, Iva = iva, Total = neto + iva };
        }

        // Sin datos fiscales no se puede facturar (usuarios anteriores a esta funcionalidad)
        public DatosFiscalesBE ObtenerDatosParaFacturar(int usuarioId)
        {
            DatosFiscalesBE fiscal = new DatosFiscalesBLL().Obtener(usuarioId);
            if (fiscal == null)
                throw new Exception("Para pagar necesitás completar tus datos fiscales desde Mi Perfil.");
            return fiscal;
        }

        // Se llama DENTRO de la TransaccionDB del pago. Para suscripciones: pedidoId = null, suscripcionId = X.
        // Después del commit, el llamador hace UpdateDV(facturaId, "Factura").
        internal int Emitir(int usuarioId, int pagoId, int? pedidoId, int? suscripcionId, string detalle,
                            ResumenCobroBE r, DatosFiscalesBE fiscal, DateTime fecha, TransaccionDB tx)
        {
            if (detalle.Length > 200) detalle = detalle.Substring(0, 200);

            var f = new FacturaBE
            {
                PagoId = pagoId,
                UsuarioId = usuarioId,
                PedidoId = pedidoId,
                SuscripcionId = suscripcionId,
                Fecha = fecha,
                // SafeArt es Responsable Inscripto: A a otro RI, B al resto
                Tipo = fiscal.CondicionIVA == "Responsable Inscripto" ? "A" : "B",
                PuntoVenta = PuntoVenta,
                Detalle = detalle,
                AlicuotaIva = r.AlicuotaIva,
                Neto = r.Neto,
                Iva = r.Iva,
                Total = r.Total,
                RazonSocial = fiscal.RazonSocial,
                CuitCuil = fiscal.CuitCuil,
                CondicionIVA = fiscal.CondicionIVA,
                Cae = GenerarCae()
            };
            return dal.Insert(f, tx);
        }

        private static string GenerarCae()
        {
            var sb = new StringBuilder(14);
            lock (lk) { for (int i = 0; i < 14; i++) sb.Append(rnd.Next(10)); }
            return sb.ToString();
        }

        // La factura debe ser del usuario logueado. Mismo mensaje si no existe o es ajena.
        public FacturaBE GetPropia(int pagoId)
        {
            FacturaBE f = dal.GetByPago(pagoId);
            if (f == null || f.UsuarioId != SessionManager.User.ID)
                throw new Exception("La factura no existe o no le pertenece.");
            return f;
        }

        // Para el modal de éxito (?ok=)
        public FacturaBE GetReciente(int pagoId, int minutos = 30)
        {
            FacturaBE f = GetPropia(pagoId);
            if ((DateTime.Now - f.Fecha).TotalMinutes > minutos)
                throw new Exception("El pago no es reciente.");
            return f;
        }

        public byte[] GenerarPdf(int pagoId, out string nombreArchivo)
        {
            FacturaBE f = GetPropia(pagoId);
            nombreArchivo = "Factura-" + f.Tipo + "-" + f.NumeroCompleto + ".pdf";
            return FacturaPdf.Crear(f);
        }

        public void EnviarFactura(int pagoId)
        {
            FacturaBE f = GetPropia(pagoId);
            byte[] pdf = FacturaPdf.Crear(f);

            UsuarioBE usuario = new UsuarioBLL().GetById(SessionManager.User.ID);
            if (usuario == null || string.IsNullOrWhiteSpace(usuario.Correo))
                throw new Exception("El usuario no tiene un correo registrado.");

            var sb = new StringBuilder();
            sb.AppendLine(TranslationService.Translate("Hola") + " " + usuario.Nombre + ",");
            sb.AppendLine();
            sb.AppendLine(TranslationService.Translate("Recibimos tu pago correctamente. Esta es tu factura:"));
            sb.AppendLine();
            sb.AppendLine(TranslationService.Translate("Factura") + " " + f.Tipo + " " + f.NumeroCompleto);
            sb.AppendLine(TranslationService.Translate("Fecha:") + " " + f.Fecha.ToString("dd/MM/yyyy HH:mm"));
            sb.AppendLine(f.Detalle);
            sb.AppendLine(TranslationService.Translate("Neto:") + " " + f.Neto.ToString("C2", AR));
            sb.AppendLine("IVA " + f.AlicuotaIva.ToString("0.##", AR) + "%: " + f.Iva.ToString("C2", AR));
            sb.AppendLine(TranslationService.Translate("Total:") + " " + f.Total.ToString("C2", AR));
            sb.AppendLine();
            sb.AppendLine(TranslationService.Translate("Adjuntamos la factura en PDF. También podés descargarla cuando quieras desde Mis Finanzas."));
            sb.AppendLine();
            sb.AppendLine(TranslationService.Translate("Equipo SafeArt"));

            // Mismo filtro de pruebas que tenías en ComprobanteBLL
            /*const string correoAutorizado = "santiagodanielbravo918@gmail.com";
            if (!usuario.Correo.Equals(correoAutorizado, StringComparison.OrdinalIgnoreCase))
                return;*/

            CorreoService.Enviar(TipoCorreo.Factura, new DatosCorreo
            {
                Destinatario = usuario.Correo,
                TipoFactura = f.Tipo,
                NumeroFactura = f.NumeroCompleto,
                Cuerpo = sb.ToString(),
                AdjuntoPdf = pdf
            });
            EventoBLL.Insert(Operacion.EnviarComprobante);
        }
    }
}
