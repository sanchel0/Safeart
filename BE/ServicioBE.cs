using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class ServicioBE
    {
        public ServicioBE()
        {
            Activo = true;
            FechaCreacion = DateTime.Now;
        }

        public int ServicioId { get; set; }

        // Relación con el usuario artista
        public int ArtistaId { get; set; }
        public UsuarioBE Artista { get; set; }

        public string Categoria { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public decimal PrecioBase { get; set; }
        public int? TiempoEstimadoDias { get; set; } // INT NULL en la base de datos
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string DVH { get; set; }
        public string NombreArtista { get; set; }
    }
}
