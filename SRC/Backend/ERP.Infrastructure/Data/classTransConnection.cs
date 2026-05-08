using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace ERP.Infrastructure.Data
{
    public class classTransConnection
    {
        private readonly string _connectionString;
        private SqlConnection _connection;
        private SqlTransaction _transaction;

        public classTransConnection(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // ---------------- TRANSACTION ----------------

        public void TransactionBegin()
        {
            _connection = new SqlConnection(_connectionString);
            _connection.Open();
            _transaction = _connection.BeginTransaction();
        }

        public void Transaction_Commit()
        {
            _transaction?.Commit();
        }

        public void Transaction_Rollback()
        {
            _transaction?.Rollback();
        }

        public void ConnectionClose()
        {
            if (_connection != null && _connection.State != ConnectionState.Closed)
            {
                _connection.Close();
            }
        }

        // ---------------- DATA ACCESS ----------------

        public SqlDataReader getDataReaderTrans(string sql)
        {
            SqlCommand cmd = new SqlCommand(sql, _connection, _transaction);
            return cmd.ExecuteReader();
        }

        public DataSet getDataSet(string sql)
        {
            DataSet ds = new DataSet();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                {
                    da.Fill(ds);
                }
            }

            return ds;
        }

        public int ExecuteNonQueryTrans(string sql)
        {
            SqlCommand cmd = new SqlCommand(sql, _connection, _transaction);
            return cmd.ExecuteNonQuery();
        }

    }
}
