using Microsoft.Data.SqlClient;
using System.Data;

namespace ERP.Infrastructure.Data
{
    /// <summary>
    /// Handles execution of database commands (INSERT, UPDATE, DELETE)
    /// </summary>
    public class CommandExecutor
    {
        private readonly string _connectionString;

        public CommandExecutor(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Executes a stored procedure without returning data
        /// </summary>
        public async Task ExecuteNonQueryAsync(
            string storedProcedure,
            SqlParameter[] parameters,
            CancellationToken cancellationToken = default)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync(cancellationToken);

                using (var command = CreateCommand(connection, storedProcedure, parameters))
                {
                    await command.ExecuteNonQueryAsync(cancellationToken);
                }
            }
        }

        /// <summary>
        /// Executes a stored procedure and returns a scalar value
        /// </summary>
        public async Task<T> ExecuteScalarAsync<T>(
            string storedProcedure,
            SqlParameter[] parameters,
            CancellationToken cancellationToken = default)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync(cancellationToken);

                using (var command = CreateCommand(connection, storedProcedure, parameters))
                {
                    var result = await command.ExecuteScalarAsync(cancellationToken);

                    if (result == null || result == DBNull.Value)
                    {
                        return default(T);
                    }

                    return (T)Convert.ChangeType(result, typeof(T));
                }
            }
        }

        /// <summary>
        /// Executes a stored procedure and returns the number of rows affected
        /// </summary>
        public async Task<int> ExecuteNonQueryWithReturnAsync(
            string storedProcedure,
            SqlParameter[] parameters,
            CancellationToken cancellationToken = default)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync(cancellationToken);

                using (var command = CreateCommand(connection, storedProcedure, parameters))
                {
                    return await command.ExecuteNonQueryAsync(cancellationToken);
                }
            }
        }

        /// <summary>
        /// Executes a stored procedure within a transaction
        /// </summary>
        public async Task<bool> ExecuteInTransactionAsync(
            string storedProcedure,
            SqlParameter[] parameters,
            CancellationToken cancellationToken = default)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync(cancellationToken);

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (var command = CreateCommand(connection, storedProcedure, parameters))
                        {
                            command.Transaction = transaction;
                            await command.ExecuteNonQueryAsync(cancellationToken);
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Executes multiple stored procedures within a single transaction
        /// </summary>
        public async Task<bool> ExecuteBatchInTransactionAsync(
            List<(string StoredProcedure, SqlParameter[] Parameters)> commands,
            CancellationToken cancellationToken = default)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync(cancellationToken);

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (var (storedProcedure, parameters) in commands)
                        {
                            using (var command = CreateCommand(connection, storedProcedure, parameters))
                            {
                                command.Transaction = transaction;
                                await command.ExecuteNonQueryAsync(cancellationToken);
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Creates a SqlCommand with the specified parameters
        /// </summary>
        private SqlCommand CreateCommand(
            SqlConnection connection,
            string storedProcedure,
            SqlParameter[] parameters)
        {
            var command = new SqlCommand(storedProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 120 // 2 minutes timeout
            };

            if (parameters != null && parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }

            return command;
        }

        /// <summary>
        /// Executes a stored procedure and retrieves output parameters
        /// </summary>
        public async Task<Dictionary<string, object>> ExecuteWithOutputParametersAsync(
            string storedProcedure,
            SqlParameter[] parameters,
            CancellationToken cancellationToken = default)
        {
            var outputParameters = new Dictionary<string, object>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync(cancellationToken);

                using (var command = CreateCommand(connection, storedProcedure, parameters))
                {
                    await command.ExecuteNonQueryAsync(cancellationToken);

                    // Extract output parameters
                    foreach (SqlParameter param in command.Parameters)
                    {
                        if (param.Direction == ParameterDirection.Output ||
                            param.Direction == ParameterDirection.InputOutput)
                        {
                            outputParameters[param.ParameterName] = param.Value;
                        }
                    }
                }
            }

            return outputParameters;
        }
    }
}
