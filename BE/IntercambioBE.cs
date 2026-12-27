using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class IntercambioBE
    {
        public int IntercambioArchivoId { get; set; }
        public int PedidoId { get; set; }
        public int UsuarioId { get; set; }
        public string Etapa { get; set; }
        public string Tipo { get; set; }
        public string Comentario { get; set; }
        public DateTime Fecha { get; set; }
        public string DVH { get; set; }
        public string AutorUsername { get; set; }   // solo en consultas con JOIN
        public List<ArchivoBE> Archivos { get; set; } = new List<ArchivoBE>();
    }
}
