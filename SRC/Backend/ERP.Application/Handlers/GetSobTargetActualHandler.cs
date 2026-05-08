using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetSobTargetActualHandler : IRequestHandler<GetSobTargetActualQuery, List<Dictionary<string, object>>>
    {
        private readonly ERPContext _dbContext;

        public GetSobTargetActualHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetSobTargetActualQuery request, CancellationToken cancellationToken)
        {
            var result = new List<Dictionary<string, object>>();

            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync(cancellationToken);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "Sp_CustomerWiseSobTargetVsActual";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@Month", request.Month));

            using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                var row = new Dictionary<string, object>();

                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[reader.GetName(i)] =
                        reader.IsDBNull(i) ? null : reader.GetValue(i);
                }

                result.Add(row);
            }

            return result;
        }
    }
}
