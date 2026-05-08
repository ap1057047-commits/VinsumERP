using Microsoft.Data.SqlClient;
using System.Data;

namespace ERP.Infrastructure.Data
{
    /// <summary>
    /// Handles execution of database queries and mapping results to objects
    /// </summary>
    public class QueryExecutor
    {
        private readonly string _connectionString;

        public QueryExecutor(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Executes a stored procedure and maps results to a list of entities
        /// </summary>
        public async Task<List<T>> ExecuteStoredProcedureAsync<T>(
            string storedProcedure,
            SqlParameter[] parameters,
            CancellationToken cancellationToken = default) where T : class, new()
        {
            var result = new List<T>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync(cancellationToken);

                using (var command = new SqlCommand(storedProcedure, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 120; // 2 minutes timeout

                    if (parameters != null && parameters.Length > 0)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    using (var reader = await command.ExecuteReaderAsync(cancellationToken))
                    {
                        result = await MapDataReaderToListAsync<T>(reader, cancellationToken);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Maps SqlDataReader to a list of entities
        /// </summary>
        private async Task<List<T>> MapDataReaderToListAsync<T>(
            SqlDataReader reader,
            CancellationToken cancellationToken) where T : class, new()
        {
            var result = new List<T>();
            var properties = typeof(T).GetProperties();
            var columnNames = GetColumnNames(reader);

            while (await reader.ReadAsync(cancellationToken))
            {
                var item = MapSingleRow<T>(reader, properties, columnNames);
                result.Add(item);
            }

            return result;
        }

        /// <summary>
        /// Maps a single row from SqlDataReader to an entity
        /// </summary>
        private T MapSingleRow<T>(
            SqlDataReader reader,
            System.Reflection.PropertyInfo[] properties,
            Dictionary<string, int> columnNames) where T : class, new()
        {
            var item = new T();

            foreach (var property in properties)
            {
                try
                {
                    var columnName = property.Name;

                    // Check if column exists (case-insensitive)
                    var matchingColumn = columnNames.Keys
                        .FirstOrDefault(k => k.Equals(columnName, StringComparison.OrdinalIgnoreCase));

                    if (matchingColumn != null)
                    {
                        var ordinal = columnNames[matchingColumn];

                        if (!reader.IsDBNull(ordinal))
                        {
                            var value = reader.GetValue(ordinal);
                            SetPropertyValue(property, item, value);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log the error if needed, but continue mapping other properties
                    System.Diagnostics.Debug.WriteLine($"Error mapping property {property.Name}: {ex.Message}");
                    continue;
                }
            }

            return item;
        }

        /// <summary>
        /// Sets property value with type conversion
        /// </summary>
        private void SetPropertyValue(
            System.Reflection.PropertyInfo property,
            object target,
            object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return;
            }

            try
            {
                // Handle nullable types
                var propertyType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;

                // Special handling for different types
                if (propertyType == typeof(bool) && value is int intValue)
                {
                    property.SetValue(target, intValue != 0);
                }
                else if (propertyType == typeof(decimal) && value is double doubleValue)
                {
                    property.SetValue(target, Convert.ToDecimal(doubleValue));
                }
                else if (propertyType.IsEnum)
                {
                    property.SetValue(target, Enum.ToObject(propertyType, value));
                }
                else if (propertyType == typeof(Guid) && value is string guidString)
                {
                    property.SetValue(target, Guid.Parse(guidString));
                }
                else
                {
                    property.SetValue(target, Convert.ChangeType(value, propertyType));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error setting property {property.Name}: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets all column names and their ordinal positions from the reader
        /// </summary>
        private Dictionary<string, int> GetColumnNames(SqlDataReader reader)
        {
            var columnNames = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < reader.FieldCount; i++)
            {
                columnNames[reader.GetName(i)] = i;
            }

            return columnNames;
        }

        /// <summary>
        /// Executes a query and returns the first result or default
        /// </summary>
        public async Task<T> ExecuteStoredProcedureSingleAsync<T>(
            string storedProcedure,
            SqlParameter[] parameters,
            CancellationToken cancellationToken = default) where T : class, new()
        {
            var result = await ExecuteStoredProcedureAsync<T>(storedProcedure, parameters, cancellationToken);
            return result.FirstOrDefault();
        }

        /// <summary>
        /// Executes a stored procedure and returns a DataTable
        /// </summary>
        public async Task<DataTable> ExecuteStoredProcedureDataTableAsync(
            string storedProcedure,
            SqlParameter[] parameters,
            CancellationToken cancellationToken = default)
        {
            var dataTable = new DataTable();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync(cancellationToken);

                using (var command = new SqlCommand(storedProcedure, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 120;

                    if (parameters != null && parameters.Length > 0)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    using (var adapter = new SqlDataAdapter(command))
                    {
                        await Task.Run(() => adapter.Fill(dataTable), cancellationToken);
                    }
                }
            }

            return dataTable;
        }
    }
}
