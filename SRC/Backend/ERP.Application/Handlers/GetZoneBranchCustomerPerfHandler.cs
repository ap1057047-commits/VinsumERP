using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetZoneBranchCustomerPerfHandler : IRequestHandler<GetZoneBranchCustomerPerfQuery, List<Dictionary<string, object>>>
    {
        private readonly ERPContext _dbContext;

        public GetZoneBranchCustomerPerfHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Dictionary<string, object>>> Handle(
        GetZoneBranchCustomerPerfQuery request,
        CancellationToken cancellationToken)
        {
            var result = new List<Dictionary<string, object>>();

            string interval = request.Basis switch
            {
                "Weekly" => "W",
                "Monthly" => "M",
                "Quarterly" => "Q",
                _ => ""
            };

            if (string.IsNullOrWhiteSpace(request.Type))
                throw new Exception("Type is required");

            if (string.IsNullOrWhiteSpace(request.Basis))
                throw new Exception("Basis is required");

            if (string.IsNullOrWhiteSpace(request.FromDate))
                throw new Exception("From Date required");

            string proc =
                request.Type == "Booking"
                    ? "SP_PERFORMANCE1"
                    : "SP_PERFORMANCE4";

            string sql = $@"
            DECLARE @P_START_DATE DATE = '{request.FromDate}';
            DECLARE @P_END_DATE DATE   = '{request.ToDate}';
            EXEC {proc} 
                @P_START_DATE=@P_START_DATE,
                @P_END_DATE=@P_END_DATE,
                @P_Interval='{interval}';
        ";

            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync(cancellationToken);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.CommandType = CommandType.Text;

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
