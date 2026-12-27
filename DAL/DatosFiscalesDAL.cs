using BE;
using Services;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DatosFiscalesDAL
    {
        public void Insert(DatosFiscalesBE d)
        {
            string query = @"INSERT INTO DatosFiscales (UsuarioId, CuitCuil, CondicionIVA, RazonSocial, CbuAlias)
                             VALUES (@UsuarioId, @Cuit, @Iva, @Razon, @CbuAlias);";
            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, Params(d));
        }

        // El CUIT/CUIL no se actualiza nunca
        public void Update(DatosFiscalesBE d)
        {
            string query = @"UPDATE DatosFiscales
                             SET CondicionIVA = @Iva, RazonSocial = @Razon, CbuAlias = @CbuAlias
                             WHERE UsuarioId = @UsuarioId;";
            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, Params(d));
        }

        // Solo para migración: actualiza también CuitCuil en registros ya existentes
        /*public void UpdateMigracion(DatosFiscalesBE d)
        {
            string query = @"UPDATE DatosFiscales
                     SET CuitCuil = @Cuit,
                         CondicionIVA = @Iva,
                         RazonSocial = @Razon,
                         CbuAlias = @CbuAlias
                     WHERE UsuarioId = @UsuarioId;";
            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, Params(d));
        }*/

        public DatosFiscalesBE GetByUsuarioId(int usuarioId)
        {
            string query = @"SELECT UsuarioId, CuitCuil, CondicionIVA, RazonSocial, CbuAlias
                             FROM DatosFiscales WHERE UsuarioId = @UsuarioId;";
            var p = new[] { new SqlParameter("@UsuarioId", SqlDbType.Int) { Value = usuarioId } };

            using (SqlDataReader r = ConnectionDB.ExecuteReader(query, CommandType.Text, p))
            {
                if (!r.Read()) return null;

                string cuitRaw = r.IsDBNull(1) ? null : r.GetString(1);
                string ivaRaw = r.IsDBNull(2) ? null : r.GetString(2);
                string razonRaw = r.IsDBNull(3) ? null : r.GetString(3);
                string cbuRaw = r.IsDBNull(4) ? null : r.GetString(4);

                return new DatosFiscalesBE
                {
                    UsuarioId = r.GetInt32(0),
                    /*CuitCuil = string.IsNullOrWhiteSpace(cuitRaw) ? null : cuitRaw,
                    CondicionIVA = string.IsNullOrWhiteSpace(ivaRaw) ? null : ivaRaw,
                    RazonSocial = string.IsNullOrWhiteSpace(razonRaw) ? null : razonRaw,
                    CbuAlias = string.IsNullOrWhiteSpace(cbuRaw) ? null : cbuRaw*/
                    CuitCuil = string.IsNullOrWhiteSpace(cuitRaw) ? null : CryptoManager.Decrypt(cuitRaw),
                    CondicionIVA = string.IsNullOrWhiteSpace(ivaRaw) ? null : CryptoManager.Decrypt(ivaRaw),
                    RazonSocial = string.IsNullOrWhiteSpace(razonRaw) ? null : CryptoManager.Decrypt(razonRaw),
                    CbuAlias = string.IsNullOrWhiteSpace(cbuRaw) ? null : CryptoManager.Decrypt(cbuRaw)
                };
            }
        }

        private SqlParameter[] Params(DatosFiscalesBE d)
        {
            object cuitVal = string.IsNullOrWhiteSpace(d.CuitCuil)
                ? (object)DBNull.Value
                : CryptoManager.Encrypt(d.CuitCuil.Trim());

            object ivaVal = string.IsNullOrWhiteSpace(d.CondicionIVA)
                ? (object)DBNull.Value
                : CryptoManager.Encrypt(d.CondicionIVA.Trim());

            object razonVal = string.IsNullOrWhiteSpace(d.RazonSocial)
                ? (object)DBNull.Value
                : CryptoManager.Encrypt(d.RazonSocial.Trim());

            object cbuVal = string.IsNullOrWhiteSpace(d.CbuAlias)
                ? (object)DBNull.Value
                : CryptoManager.Encrypt(d.CbuAlias.Trim());

            return new[]
            {
                new SqlParameter("@UsuarioId", SqlDbType.Int) { Value = d.UsuarioId },
                new SqlParameter("@Cuit", SqlDbType.NVarChar, 100) { Value = cuitVal },
                new SqlParameter("@Iva", SqlDbType.NVarChar, 150) { Value = ivaVal },
                new SqlParameter("@Razon", SqlDbType.NVarChar, 300) { Value = razonVal },
                new SqlParameter("@CbuAlias", SqlDbType.NVarChar, 150) { Value = cbuVal }
            };
        }
    }
}