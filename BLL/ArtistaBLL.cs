using BE;
using DAL;
using System.Collections.Generic;

namespace BLL
{
    // Consultas publicas de artistas (solo lectura, sin bitacora)
    public class ArtistaBLL
    {
        ArtistaDAL artistaDAL;

        public ArtistaBLL()
        {
            artistaDAL = new ArtistaDAL();
        }

        public List<UsuarioBE> Buscar(string texto)
        {
            return artistaDAL.Buscar(texto);
        }

        // null si el artista no existe o no es visible publicamente
        public UsuarioBE GetPerfilPublico(int pArtistaId)
        {
            return artistaDAL.GetPerfilPublico(pArtistaId);
        }
    }
}
