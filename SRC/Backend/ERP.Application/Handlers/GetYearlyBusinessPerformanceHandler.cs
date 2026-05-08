using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetYearlyBusinessPerformanceHandler
    : IRequestHandler<GetYearlyBusinessPerformanceQuery,
                      List<Dictionary<string, object>>>
    {
        private readonly ERPContext _db;

        public GetYearlyBusinessPerformanceHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<List<Dictionary<string, object>>> Handle(
            GetYearlyBusinessPerformanceQuery request,
            CancellationToken ct)
        {
            var data = new List<Dictionary<string, object>>();

            using var conn = _db.Database.GetDbConnection();
            await conn.OpenAsync(ct);

            using var cmd = conn.CreateCommand();
            cmd.CommandText =
                $"EXEC sp_BusinessPerformanceOnFinYear '{request.FromDate}','{request.ToDate}','{request.Zone}','{request.Branch}'";

            using var reader = await cmd.ExecuteReaderAsync(ct);

            while (await reader.ReadAsync(ct))
            {
                var row = new Dictionary<string, object>();

                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[reader.GetName(i)] =
                        reader.IsDBNull(i)
                            ? null
                            : reader.GetValue(i);
                }

                data.Add(row);
            }

            return data;
        }
    }
}
