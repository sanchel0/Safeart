using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    // 1. Recuperación de contraseña
    public class CorreoRecuperacionClave : NotificacionCorreo
    {
        private readonly string _enlace;

        public CorreoRecuperacionClave(string destinatario, string enlace) : base(destinatario)
        {
            _enlace = enlace;
        }

        protected override string ObtenerAsunto()
        {
            return TranslationService.Translate("Restablecer contraseña - SafeArt");
        }

        protected override string ObtenerCuerpo()
        {
            return TranslationService.Translate("Hola,") + "\n\n" +
                   TranslationService.Translate("Has solicitado restablecer tu contraseña. Haz clic en el siguiente enlace para continuar:") + "\n\n" +
                   _enlace + "\n\n" +
                   TranslationService.Translate("Si no lo solicitaste, ignora este mensaje.");
        }
    }

    // 2. Baja de obra por moderación
    public class CorreoBajaObra : NotificacionCorreo
    {
        private readonly string _tituloObra;
        private readonly string _motivo;
        private readonly string _observacion;

        public CorreoBajaObra(string destinatario, string tituloObra, string motivo, string observacion)
            : base(destinatario)
        {
            _tituloObra = tituloObra;
            _motivo = motivo;
            _observacion = observacion;
        }

        protected override string ObtenerAsunto()
        {
            return TranslationService.Translate("Obra dada de baja - SafeArt");
        }

        protected override string ObtenerCuerpo()
        {
            // La observación es texto libre del moderador: no se traduce
            string obs = string.IsNullOrWhiteSpace(_observacion)
                ? ""
                : TranslationService.Translate("Observaciones:") + " " + _observacion + "\n";

            return TranslationService.Translate("Hola,") + "\n\n" +
                   TranslationService.Translate("Tu obra fue dada de baja por el equipo de moderación de SafeArt.") + "\n\n" +
                   TranslationService.Translate("Obra:") + " " + _tituloObra + "\n" +
                   TranslationService.Translate("Motivo:") + " " + _motivo + "\n" + obs;
        }
    }

    // 3. Comprobante de pago (con PDF)
    public class CorreoComprobantePago : NotificacionCorreo
    {
        private readonly string _numeroComprobante;
        private readonly string _cuerpo;
        private readonly byte[] _pdf;

        public CorreoComprobantePago(string destinatario, string numeroComprobante, string cuerpo, byte[] pdf)
            : base(destinatario)
        {
            _numeroComprobante = numeroComprobante;
            _cuerpo = cuerpo;
            _pdf = pdf;
        }

        protected override string ObtenerAsunto()
        {
            return TranslationService.Translate("Comprobante de pago") + " " + _numeroComprobante + " - SafeArt";
        }

        protected override string ObtenerCuerpo() { return _cuerpo; }
        protected override byte[] ObtenerAdjuntoPdf() { return _pdf; }
        protected override string ObtenerNombreAdjunto() { return _numeroComprobante + ".pdf"; }
    }

    // 4. Factura (con PDF)
    public class CorreoFactura : NotificacionCorreo
    {
        private readonly string _tipoFactura;
        private readonly string _numeroCompleto;
        private readonly string _cuerpo;
        private readonly byte[] _pdf;

        public CorreoFactura(string destinatario, string tipoFactura, string numeroCompleto, string cuerpo, byte[] pdf)
            : base(destinatario)
        {
            _tipoFactura = tipoFactura;
            _numeroCompleto = numeroCompleto;
            _cuerpo = cuerpo;
            _pdf = pdf;
        }

        protected override string ObtenerAsunto()
        {
            return TranslationService.Translate("Factura") + " " + _tipoFactura + " " + _numeroCompleto + " - SafeArt";
        }

        protected override string ObtenerCuerpo() { return _cuerpo; }
        protected override byte[] ObtenerAdjuntoPdf() { return _pdf; }
        protected override string ObtenerNombreAdjunto() { return "Factura-" + _tipoFactura + "-" + _numeroCompleto + ".pdf"; }
    }
}