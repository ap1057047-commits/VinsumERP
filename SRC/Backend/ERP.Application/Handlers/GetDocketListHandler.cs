using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetDocketListHandler : IRequestHandler<GetDocketListQuery, List<Dictionary<string, object>>>
    {
        private readonly ERPContext _dbContext;

        public GetDocketListHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Dictionary<string, object>>> Handle(
            GetDocketListQuery request,
            CancellationToken cancellationToken)
        {
            var result = new List<Dictionary<string, object>>();

            const string sql = @"
                SELECT lrnumber AS [Docket No],
                       IssueDate AS [Issue Date],
                       IssueTo AS [Issue Branch],
                       CASE WHEN IsActive='Y' THEN 'Unused'
                            WHEN IsActive='N' THEN 'Used'
                            ELSE 'Unknown' END AS [Used Status],
                       UsedDate AS [Used Date]
                FROM Stationary_Dtl
                WHERE ID = @BookletNo
            ";

            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync(cancellationToken);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            var p = cmd.CreateParameter();
            p.ParameterName = "@BookletNo";
            p.Value = request.BookletNo;
            cmd.Parameters.Add(p);

            using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                var row = new Dictionary<string, object>();

                for (int i = 0; i < reader.FieldCount; i++)
                    row[reader.GetName(i)] =
                        reader.IsDBNull(i) ? null : reader.GetValue(i);

                result.Add(row);
            }

            return result;
        }
    }

}
