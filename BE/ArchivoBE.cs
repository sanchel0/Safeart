using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class ArchivoBE
    {
        public int ArchivoId { get; set; }
        public int IntercambioArchivoId { get; set; }
        public string NombreArchivo { get; set; }   // nombre original (se muestra)
        public string UrlArchivo { get; set; }      // ruta con GUID
        public string TipoArchivo { get; set; }
        public DateTime FechaCarga { get; set; }
        public string DVH { get; set; }
    }
}
