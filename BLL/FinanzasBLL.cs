using BE;
using DAL;
using Services;
using System;
using System.Collections.Generic;

namespace BLL
{
    public class FinanzasBLL
    {
        private FinanzasDAL finanzasDAL = new FinanzasDAL();

        public static bool EsArtista()
        {
            var rol = SessionManager.User.Rol;
            return rol != null && (rol.Nombre == "Artista" || rol.Nombre == "Artista");
        }

        public static bool EsCliente()
        {
            var rol = SessionManager.User.Rol;
            return rol != null && rol.Nombre == "Cliente";
        }

        private static void ValidarFechas(DateTime? desde, DateTime? hasta)
        {
            if (desde.HasValue && hasta.HasValue && desde.Value > hasta.Value)
                throw new Exception("La fecha 'Desde' no puede ser posterior a 'Hasta'.");
        }

        // Cliente
        public decimal GetFondosEnCustodia()
        {
            if (!EsCliente()) throw new Exception("Solo los clientes tienen fondos en custodia.");
            return finanzasDAL.GetFondosEnCustodia(SessionManager.User.ID);
        }

        public List<MovimientoFinancieroBE> GetMovimientosCliente(DateTime? desde, DateTime? hasta)
        {
            if (!EsCliente()) throw new Exception("Esta consulta es solo para clientes.");
            ValidarFechas(desde, hasta);
            return finanzasDAL.GetMovimientosCliente(SessionManager.User.ID, desde, hasta);
        }

        // Artista
        public List<MovimientoFinancieroBE> GetIngresosArtista(DateTime? desde, DateTime? hasta)
        {
            if (!EsArtista()) throw new Exception("Esta consulta es solo para artistas.");
            ValidarFechas(desde, hasta);
            return finanzasDAL.GetIngresosArtista(SessionManager.User.ID, desde, hasta);
        }

        public List<MovimientoFinancieroBE> GetPagosSuscripcion(DateTime? desde, DateTime? hasta)
        {
            if (!EsArtista()) throw new Exception("Esta consulta es solo para artistas.");
            ValidarFechas(desde, hasta);
            return finanzasDAL.GetPagosSuscripcion(SessionManager.User.ID, desde, hasta);
        }

        // Admin: ingresos de la empresa (suscripciones + comisiones). tipo vacío = todos.
        public List<IngresoPlataformaBE> GetIngresosPlataforma(DateTime? desde, DateTime? hasta, string tipo)
        {

            ValidarFechas(desde, hasta);

            if (!string.IsNullOrEmpty(tipo) && tipo != TipoIngresoPlataforma.Suscripcion && tipo != TipoIngresoPlataforma.Comision)
                throw new Exception("El tipo de ingreso no es válido.");

            return finanzasDAL.GetIngresosPlataforma(desde, hasta, tipo);
        }
    }
}