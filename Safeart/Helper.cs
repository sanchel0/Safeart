using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Safeart
{
    public class Helper
    {
        public static int MigrarTodosLosDatosFiscales()
        {
            var usuarioBLL = new UsuarioBLL();
            var fiscalBLL = new DatosFiscalesBLL();

            var usuarios = usuarioBLL.GetAll();
            int procesados = 0;

            foreach (var usuario in usuarios)
            {
                DatosFiscalesBE datos = fiscalBLL.Obtener(usuario.ID);
                if (datos == null)
                    continue;

                // Determina si tiene rol de artista para conservar o limpiar CbuAlias según regla de negocio
                bool esArtista = usuario.Rol != null &&
                    string.Equals(usuario.Rol.Nombre, "Artista", StringComparison.OrdinalIgnoreCase);

                //fiscalBLL.Migrar(usuario.ID, datos, esArtista);
                procesados++;
            }

            return procesados;
        }

        public static void MigrarUsernamesAEncriptado()
        {
            var usuarioBLL = new UsuarioBLL();

            // En esta etapa, ConvertToEntity aún devuelve Username en texto plano
            List<UsuarioBE> usuarios = usuarioBLL.GetAll();

            foreach (var usuario in usuarios)
            {
                if (string.IsNullOrWhiteSpace(usuario.Username))
                    continue;

                // Llama a Update de BLL; esta a su vez invoca a DAL y actualiza DV
                usuarioBLL.Update(usuario);
            }
        }

        public static void ResetearPasswords()
        {/*
            UsuarioBLL usuarioBLL = new UsuarioBLL();

            var usuarios = new Dictionary<string, string>
            {//23- CLI _ 21-ART _ 19-ADMIN _ 24-WEB _ 25-CONT
                { "santiagodanielbravo918@gmail.com", "Artist4123@" },//ArtistaBravo - ART
                { "correo5@gmail.com", "Admin5123@" },//AdminRudolf - ADMIN
                { "correo6@gmail.com", "Admin123@" },//AdminSanty6 - ADMIN
                { "918.daniel.bravo.819@gmail.com", "Client1123@" },//ClienteMaty - CLI
                { "correo2@gmail.com", "Client2123@" },//ClienteJose - CLI
                { "correo3@gmail.com", "Artist3123@" },//ArtistaGime - ART
                { "correo7@gmail.com", "Webmaster123@" },//WebmasterUser - WEB
                //{ "correoExample@gmail.com", "Daniel123@" }
            };

            foreach (var item in usuarios)
            {
                usuarioBLL.ActualizarPassword(item.Key, item.Value);
            }*/
        }

        // 1) Actualizar correos puntuales según Username
        public static void ActualizarCorreos()
        {
            UsuarioBLL usuarioBLL = new UsuarioBLL();

            var correosPorUsername = new Dictionary<string, string>
            {
                { "User4", "santiagodanielbravo918@gmail.com" },
                { "User5", "correo5@gmail.com" },
                { "user6", "correo6@gmail.com" },
                { "Username1", "918.daniel.bravo.819@gmail.com" },
                { "Username2", "correo2@gmail.com" },
                { "Username3", "correo3@gmail.com" },
                { "Username7", "correo7@gmail.com" }
            };

            foreach (var item in correosPorUsername)
            {
                usuarioBLL.ActualizarCorreo(item.Key, item.Value);
            }
        }

        // 2) Resetear todos los usuarios a un correo por defecto
        public static void ResetearCorreosPorDefecto(string correoPorDefecto = "default@safeart.local")
        {
            UsuarioBLL usuarioBLL = new UsuarioBLL();
            var todosLosUsuarios = usuarioBLL.GetAll();

            foreach (var usuario in todosLosUsuarios)
            {
                if (!string.IsNullOrWhiteSpace(usuario.Username))
                {
                    usuarioBLL.ActualizarCorreo(usuario.Username, correoPorDefecto);
                }
            }
        }
    }
}