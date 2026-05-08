using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Application.Handlers;

public class GetBrnDaysWiseConnectivityDataHandler : IRequestHandler<GetBrnDaysWiseConnectivityDataQuery, List<Dictionary<string, object>>>
{
    private readonly ERPContext _context;

    public GetBrnDaysWiseConnectivityDataHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<Dictionary<string, object>>> Handle(GetBrnDaysWiseConnectivityDataQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var list = new List<Dictionary<string, object>>();

            using var command = connection.CreateCommand();
            command.CommandText = "EXEC SP_BRN_DAY_WISE_CNCTYVTY_DATA";

            using var reader = await command.ExecuteReaderAsync(cancellationToken);

            var schemaTable = reader.GetSchemaTable();
            var columns = new List<string>();
            if (schemaTable != null)
            {
                foreach (DataRow row in schemaTable.Rows)
                {
                    columns.Add(row["ColumnName"].ToString());
                }
            }

            while (await reader.ReadAsync(cancellationToken))
            {
                var dict = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    dict[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                }
                list.Add(dict);
            }

            return list;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}
