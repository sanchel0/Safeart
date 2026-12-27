using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public enum TipoCorreo
    {
        RecuperacionClave,
        BajaObra,
        ComprobantePago,
        Factura
    }

    // Contenedor de datos: cada tipo de correo usa solo los campos que le corresponden
    public class DatosCorreo
    {
        public string Destinatario { get; set; }
        public string Enlace { get; set; }
        public string TituloObra { get; set; }
        public string Motivo { get; set; }
        public string Observacion { get; set; }
        public string NumeroComprobante { get; set; }
        public string TipoFactura { get; set; }
        public string NumeroFactura { get; set; }
        public string Cuerpo { get; set; }
        public byte[] AdjuntoPdf { get; set; }
    }

    public static class CorreoService
    {
        // Factory: decide qué subclase concreta crear
        private static NotificacionCorreo Crear(TipoCorreo tipo, DatosCorreo d)
        {
            switch (tipo)
            {
                case TipoCorreo.RecuperacionClave:
                    return new CorreoRecuperacionClave(d.Destinatario, d.Enlace);
                case TipoCorreo.BajaObra:
                    return new CorreoBajaObra(d.Destinatario, d.TituloObra, d.Motivo, d.Observacion);
                case TipoCorreo.ComprobantePago:
                    return new CorreoComprobantePago(d.Destinatario, d.NumeroComprobante, d.Cuerpo, d.AdjuntoPdf);
                case TipoCorreo.Factura:
                    return new CorreoFactura(d.Destinatario, d.TipoFactura, d.NumeroFactura, d.Cuerpo, d.AdjuntoPdf);
                default:
                    throw new NotSupportedException("Tipo de correo no soportado: " + tipo);
            }
        }

        public static bool Enviar(TipoCorreo tipo, DatosCorreo datos)
        {
            if (datos == null) throw new ArgumentNullException(nameof(datos));
            return Crear(tipo, datos).Enviar();
        }
    }
}
