using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Xml.Linq;

namespace Safeart
{
    // Tipo propio para distinguir "certificado inválido" de "no hubo comunicación"
    public class CertificadoPlataformaException : Exception
    {
        public CertificadoPlataformaException(string mensaje) : base(mensaje) { }
    }

    public static class CertificadoPlataforma
    {
        public static string RutaPorDefecto =>
            HostingEnvironment.MapPath("~/App_Data/CertificadoPlataforma.xml");

        public static void ValidarVigencia(string rutaXml)
        {
            if (string.IsNullOrEmpty(rutaXml) || !File.Exists(rutaXml))
                throw new CertificadoPlataformaException("No se encontró el certificado de la plataforma.");

            XElement root;
            try { root = XDocument.Load(rutaXml).Root; }
            catch (Exception) { throw new CertificadoPlataformaException("El certificado de la plataforma es inválido."); }

            if (root == null)
                throw new CertificadoPlataformaException("El archivo de certificado está vacío.");

            DateTime desde, hasta;
            if (!DateTime.TryParseExact(root.Element("FechaDesde")?.Value, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out desde) ||
                !DateTime.TryParseExact(root.Element("FechaHasta")?.Value, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out hasta))
                throw new CertificadoPlataformaException("El certificado de la plataforma tiene fechas inválidas.");

            DateTime hoy = DateTime.Today;
            if (hoy < desde.Date)
                throw new CertificadoPlataformaException("El certificado de la plataforma aún no está vigente.");
            if (hoy > hasta.Date)
                throw new CertificadoPlataformaException("No se pueden procesar pagos: el certificado de la plataforma caducó.");
        }
    }
}