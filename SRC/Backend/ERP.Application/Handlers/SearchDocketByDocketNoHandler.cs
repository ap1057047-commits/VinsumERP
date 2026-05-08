using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class SearchDocketByDocketNoHandler : IRequestHandler<SearchDocketByDocketNoQuery, Dictionary<string, object>?>
    {
        private readonly ERPContext _dbContext;

        public SearchDocketByDocketNoHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Dictionary<string, object>?> Handle(
            SearchDocketByDocketNoQuery request,
            CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT bookletNo, From_Location, To_Location, Dispatch_Date,
                       From_Series, To_Series,
                       (To_Series - From_Series + 1) AS Quantity,
                       (SELECT COUNT(*) FROM Stationary_Dtl 
                        WHERE LRNUMBER BETWEEN From_Series AND To_Series 
                        AND IsActive='N') AS Used,
                       STATUS, Received_Branch, StationaryType  
                FROM Stationery_Allocation
                WHERE @DocketNo BETWEEN From_Series AND To_Series
            ";

            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync(cancellationToken);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            var p = cmd.CreateParameter();
            p.ParameterName = "@DocketNo";
            p.Value = request.DocketNo;
            cmd.Parameters.Add(p);

            using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
                return null;

            var row = new Dictionary<string, object>();
            for (int i = 0; i < reader.FieldCount; i++)
                row[reader.GetName(i)] =
                    reader.IsDBNull(i) ? null : reader.GetValue(i);

            return row;
        }
    }
}
