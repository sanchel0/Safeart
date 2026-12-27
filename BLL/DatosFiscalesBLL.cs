using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BLL
{
    public class DatosFiscalesBLL
    {
        public static readonly string[] Condiciones =
            { "Consumidor Final", "Monotributista", "Responsable Inscripto", "Exento" };

        private DatosFiscalesDAL dal = new DatosFiscalesDAL();

        public DatosFiscalesBE Obtener(int usuarioId) => dal.GetByUsuarioId(usuarioId);

        public static string NormalizarCuit(string c) =>
            Regex.Replace(c ?? "", @"[\s\-]", "");

        // Dígito verificador (módulo 11)
        public static bool CuitValido(string cuit)
        {
            /*if (!Regex.IsMatch(cuit ?? "", @"^\d{11}$")) return false;
            int[] f = { 5, 4, 3, 2, 7, 6, 5, 4, 3, 2 };
            int suma = 0;
            for (int i = 0; i < 10; i++) suma += (cuit[i] - '0') * f[i];
            int dv = 11 - (suma % 11);
            if (dv == 11) dv = 0;
            return dv == cuit[10] - '0';*/
            return Regex.IsMatch(cuit ?? "", @"^\d{11}$");
        }

        public static string NormalizarCbuAlias(string v) => (v ?? "").Trim();

        // CBU: 22 dígitos. Alias: 6 a 20 caracteres alfanuméricos, punto o guion.
        public static bool CbuAliasValido(string v)
        {
            v = NormalizarCbuAlias(v);
            return Regex.IsMatch(v, @"^\d{22}$") ||
                   Regex.IsMatch(v, @"^[a-zA-Z0-9.\-]{6,20}$");
        }

        // Permite letras (con tildes/ñ), números, espacios y puntuación comercial básica, exigiendo al menos una letra
        public static bool RazonSocialValida(string r)
        {
            r = (r ?? "").Trim();
            return Regex.IsMatch(r, @"^(?=.*\p{L})[\p{L}\d\s.,&'""\-()]{2,150}$");
        }

        // Se llama ANTES de insertar el usuario, para no dejar usuarios huérfanos
        public void Validar(DatosFiscalesBE d, bool esArtista, bool validarCuit = true)
        {
            if (d == null || string.IsNullOrWhiteSpace(d.CondicionIVA) || string.IsNullOrWhiteSpace(d.RazonSocial) ||
                (validarCuit && string.IsNullOrWhiteSpace(d.CuitCuil)))
                throw new Exception("Existen campos obligatorios vacíos.");

            if (!Condiciones.Contains(d.CondicionIVA))
                throw new Exception("La condición frente al IVA no es válida.");

            if (d.RazonSocial.Trim().Length > 150)
                throw new Exception("La razón social supera la longitud máxima permitida.");

            if (validarCuit && !CuitValido(NormalizarCuit(d.CuitCuil)))
                throw new Exception("El CUIT/CUIL no es válido.");

            if (!RazonSocialValida(d.RazonSocial))
                throw new Exception("La razón social debe contener letras y caracteres válidos (sin ser solo números o símbolos).");

            // CBU/Alias: obligatorio solo para artistas
            if (esArtista)
            {
                if (string.IsNullOrWhiteSpace(d.CbuAlias))
                    throw new Exception("El CBU/Alias es obligatorio para artistas.");

                if (!CbuAliasValido(d.CbuAlias))
                    throw new Exception("El CBU/CVU o alias no es válido.");
            }
        }

        public void Crear(int usuarioId, DatosFiscalesBE d, bool esArtista)
        {
            Validar(d, esArtista);
            d.UsuarioId = usuarioId;
            d.CuitCuil = NormalizarCuit(d.CuitCuil);
            d.RazonSocial = d.RazonSocial.Trim();
            // Un cliente nunca guarda CBU/Alias, aunque alguien lo mande manipulando el form
            d.CbuAlias = esArtista ? NormalizarCbuAlias(d.CbuAlias) : null;
            dal.Insert(d);
            new DigitoVerificadorBLL().UpdateDV(usuarioId.ToString(), "DatosFiscales");
        }

        // Si ya existen, el CUIT/CUIL NO se toca. Si no existen (usuario viejo), se crean.
        public void Modificar(int usuarioId, DatosFiscalesBE nuevos, bool esArtista)
        {
            var actual = dal.GetByUsuarioId(usuarioId);
            if (actual == null) { Crear(usuarioId, nuevos, esArtista); return; }

            Validar(nuevos, esArtista, validarCuit: false);
            actual.CondicionIVA = nuevos.CondicionIVA;
            actual.RazonSocial = nuevos.RazonSocial.Trim();
            actual.CbuAlias = esArtista ? NormalizarCbuAlias(nuevos.CbuAlias) : null;
            dal.Update(actual);
            new DigitoVerificadorBLL().UpdateDV(usuarioId.ToString(), "DatosFiscales");
        }

        /*public void Migrar(int usuarioId, DatosFiscalesBE d, bool esArtista)
        {
            Validar(d, esArtista, validarCuit: true);
            d.UsuarioId = usuarioId;
            d.CuitCuil = NormalizarCuit(d.CuitCuil);
            d.RazonSocial = d.RazonSocial.Trim();
            d.CbuAlias = esArtista ? NormalizarCbuAlias(d.CbuAlias) : null;

            var actual = dal.GetByUsuarioId(usuarioId);
            if (actual == null)
            {
                dal.Insert(d);
            }
            else
            {
                dal.UpdateMigracion(d);
            }

            new DigitoVerificadorBLL().UpdateDV(usuarioId.ToString(), "DatosFiscales");
        }*/
    }
}
