using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    // Ejecuta VARIAS operaciones dentro de UNA sola transaccion SQL:
    // o se confirman todas o no se guarda ninguna.
    //
    // NO reemplaza a ConnectionDB: ConnectionDB sigue sirviendo para operaciones de una sola
    // escritura. Esta clase se usa solo en operaciones multi-paso (pagar, liberar fondos, cancelar).
    //
    // Uso:
    //     TransaccionDB.Ejecutar(tx =>
    //     {
    //         int pagoId = pagoDAL.Insert(pago, tx);
    //         ...
    //         // si algo lanza una excepcion, se hace Rollback de TODO automaticamente
    //     });
    public class TransaccionDB : IDisposable
    {
        private readonly SqlConnection _connection;
        private readonly SqlTransaction _transaction;
        private bool _finalizada;

        private TransaccionDB()
        {
            // connectionString es internal en ConnectionDB: accesible desde este mismo proyecto (DAL)
            _connection = new SqlConnection(ConnectionDB.connectionString);
            _connection.Open();
            _transaction = _connection.BeginTransaction();
        }

        // Ejecuta el trabajo; si no hay excepcion hace Commit, si hay hace Rollback y la relanza
        public static void Ejecutar(Action<TransaccionDB> trabajo)
        {
            using (var tx = new TransaccionDB())
            {
                try
                {
                    trabajo(tx);
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        // Igual que la anterior pero devolviendo un valor
        public static T Ejecutar<T>(Func<TransaccionDB, T> trabajo)
        {
            using (var tx = new TransaccionDB())
            {
                try
                {
                    T resultado = trabajo(tx);
                    tx.Commit();
                    return resultado;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        // Devuelve las filas afectadas. Util para UPDATE condicionales:
        //   UPDATE Pedido SET Estado = @Nuevo WHERE PedidoId = @Id AND Estado = @Esperado
        // si devuelve 0, otro usuario cambio el estado antes.
        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlCommand command = CrearComando(query, parameters))
            {
                return command.ExecuteNonQuery();
            }
        }

        // Util para INSERT ... ; SELECT CAST(SCOPE_IDENTITY() AS INT);
        // A diferencia de ConnectionDB.ExecuteScalar, si falla LANZA la excepcion (no devuelve null)
        public object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            using (SqlCommand command = CrearComando(query, parameters))
            {
                return command.ExecuteScalar();
            }
        }

        private SqlCommand CrearComando(string query, SqlParameter[] parameters)
        {
            if (_finalizada)
                throw new InvalidOperationException("La transacción ya fue finalizada.");

            // OJO: cada SqlParameter solo puede usarse en UN comando. Crear parametros nuevos en cada llamada.
            SqlCommand command = new SqlCommand(query, _connection, _transaction);
            command.CommandType = CommandType.Text;

            if (parameters != null)
                command.Parameters.AddRange(parameters);

            return command;
        }

        private void Commit()
        {
            _transaction.Commit();
            _finalizada = true;
        }

        private void Rollback()
        {
            if (_finalizada) return;

            try { _transaction.Rollback(); }
            catch { /* la conexion pudo haberse cortado: no ocultar la excepcion original */ }

            _finalizada = true;
        }

        public void Dispose()
        {
            if (!_finalizada)
                Rollback();

            _transaction.Dispose();
            _connection.Dispose();
        }
    }
}