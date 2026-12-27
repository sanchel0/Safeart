using BE;
using DAL;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL
{
    public class ObraBLL
    {
        ObraDAL obraDAL;

        public ObraBLL()
        {
            obraDAL = new ObraDAL();
        }

        public void Insert(ObraBE pObra)
        {
            ValidarTexto(pObra);

            if (string.IsNullOrWhiteSpace(pObra.NombreArchivo) ||
                string.IsNullOrWhiteSpace(pObra.UrlArchivo) ||
                string.IsNullOrWhiteSpace(pObra.TipoArchivo))
                throw new Exception("Los datos del archivo son obligatorios.");

            // El dueño siempre es el usuario logueado, no lo que mande la página
            pObra.ArtistaId = SessionManager.User.ID;
            pObra.FechaCreacion = DateTime.Now;
            pObra.Activo = true; // toda obra nueva nace activa
            pObra.DVH = string.Empty; // placeholder: DVH es NOT NULL, lo recalcula UpdateDV

            int nuevoId = obraDAL.Insert(pObra);
            pObra.ObraId = nuevoId;

            EventoBLL.Insert(Operacion.CargarObra, null, EventoBLL.FormatearDetalleId(nuevoId));
            new DigitoVerificadorBLL().UpdateDV(nuevoId.ToString(), "Obra");
        }

        public void Update(ObraBE pObra)
        {
            ValidarTexto(pObra);
            VerificarPropiedad(pObra.ObraId);

            obraDAL.Update(pObra);

            EventoBLL.Insert(Operacion.ModificarObra, null, EventoBLL.FormatearDetalleId(pObra.ObraId));
            new DigitoVerificadorBLL().UpdateDV(pObra.ObraId.ToString(), "Obra");
        }

        public void Delete(int pId) // Baja lógica (Activo = 0)
        {
            VerificarPropiedad(pId);

            obraDAL.Delete(pId);

            EventoBLL.Insert(Operacion.EliminarObra, null, EventoBLL.FormatearDetalleId(pId));
            new DigitoVerificadorBLL().UpdateDV(pId.ToString(), "Obra");
        }

        public ObraBE GetById(int pId)
        {
            return obraDAL.GetById(pId);
        }

        // Solo obras activas
        public List<ObraBE> GetByArtista(int pArtistaId)
        {
            return obraDAL.GetByArtista(pArtistaId);
        }

        // Valida que la obra exista, esté activa y pertenezca al usuario logueado
        private ObraBE VerificarPropiedad(int pId)
        {
            var existente = obraDAL.GetById(pId);

            if (existente == null || !existente.Activo || existente.ArtistaId != SessionManager.User.ID)
                throw new Exception("La obra no existe o no le pertenece.");

            return existente;
        }

        private void ValidarTexto(ObraBE o)
        {
            o.Titulo = o.Titulo?.Trim();
            o.Descripcion = o.Descripcion?.Trim();

            if (string.IsNullOrWhiteSpace(o.Titulo))
                throw new Exception("Existen campos obligatorios vacíos.");

            if (o.Titulo.Length > 100 || (o.Descripcion != null && o.Descripcion.Length > 500))
                throw new Exception("Algún campo supera la longitud máxima permitida.");

            if (!TieneLetras(o.Titulo))
                throw new Exception("El título debe contener letras.");

            if (!string.IsNullOrEmpty(o.Descripcion) && !TieneLetras(o.Descripcion))
                throw new Exception("La descripción debe contener letras.");
        }

        private static bool TieneLetras(string texto)
        {
            return texto.Any(char.IsLetter);
        }

        public List<ObraBE> GetAllParaModeracion()
        {
            return obraDAL.GetAllParaModeracion();
        }

        // Devuelve true si el correo al artista se pudo enviar
        public bool DarDeBajaPorModeracion(int pObraId, string motivo, string observacion)
        {
            if (string.IsNullOrWhiteSpace(motivo))
                throw new Exception("Debe indicar el motivo de la baja.");
            if (observacion != null && observacion.Length > 500)
                throw new Exception("Algún campo supera la longitud máxima permitida.");

            ObraBE obra = obraDAL.GetById(pObraId);
            if (obra == null)
                throw new Exception("La obra no existe.");
            if (!obra.Activo)
                throw new Exception("La obra ya se encuentra dada de baja.");

            // 1. Baja lógica
            //obraDAL.Delete(pObraId);
            obraDAL.DarDeBajaModeracion(pObraId);

            // 2. Bitácora + dígito verificador
            EventoBLL.Insert(Operacion.DarDeBajaObra, null, EventoBLL.FormatearDetalleId(pObraId));
            new DigitoVerificadorBLL().UpdateDV(pObraId.ToString(), "Obra");

            // 3. Aviso al artista (si falla el mail, la baja igual queda hecha)
            try
            {
                UsuarioBE artista = new UsuarioBLL().GetById(obra.ArtistaId);
                if (artista == null || string.IsNullOrWhiteSpace(artista.Correo)) return false;

                CorreoService.Enviar(TipoCorreo.BajaObra, new DatosCorreo
                {
                    Destinatario = artista.Correo,
                    TituloObra = obra.Titulo,
                    Motivo = motivo,
                    Observacion = observacion
                });
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void ReactivarPorModeracion(int pObraId)
        {
            ObraBE obra = obraDAL.GetById(pObraId);
            if (obra == null)
                throw new Exception("La obra no existe.");
            if (obra.Activo)
                throw new Exception("La obra ya se encuentra activa.");

            obraDAL.Reactivar(pObraId);

            EventoBLL.Insert(Operacion.ReactivarObra, null, EventoBLL.FormatearDetalleId(pObraId));
            new DigitoVerificadorBLL().UpdateDV(pObraId.ToString(), "Obra");
        }

        // Todas las obras del artista (activas e inactivas)
        public List<ObraBE> GetByArtistaTodas(int pArtistaId)
        {
            return obraDAL.GetByArtistaTodas(pArtistaId);
        }

        // El artista reactiva una obra que él mismo eliminó
        public void ReactivarPropia(int pId)
        {
            var existente = obraDAL.GetById(pId);

            if (existente == null || existente.ArtistaId != SessionManager.User.ID)
                throw new Exception("La obra no existe o no le pertenece.");
            if (existente.Activo)
                throw new Exception("La obra ya se encuentra activa.");
            if (existente.BajaPorModeracion)
                throw new Exception("La obra fue dada de baja por moderación y no puede reactivarla.");

            obraDAL.Reactivar(pId);

            EventoBLL.Insert(Operacion.ReactivarObra, null, EventoBLL.FormatearDetalleId(pId));
            new DigitoVerificadorBLL().UpdateDV(pId.ToString(), "Obra");
        }
    }
}