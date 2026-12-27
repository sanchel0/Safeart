using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class ObraBE
    {
        public ObraBE()
        {
            Activo = true; // toda obra nueva nace activa
        }
        public int ObraId { get; set; }
        public int ArtistaId { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string NombreArchivo { get; set; }
        public string UrlArchivo { get; set; }
        public string TipoArchivo { get; set; }
        public System.DateTime FechaCreacion { get; set; }
        public string DVH { get; set; }
        public string NombreArtista { get; set; }
        public bool Activo { get; set; }
        public bool BajaPorModeracion { get; set; }
    }
}
