using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class SearchCityHandler
    : IRequestHandler<SearchCityQuery, List<string>>
    {
        private readonly ERPContext _dbContext;

        public SearchCityHandler(ERPContext dbContext) => _dbContext = dbContext;

        public async Task<List<string>> Handle(SearchCityQuery request, CancellationToken ct)
        {
            const string sql = @"
                SELECT DISTINCT CityName
                FROM CityMaster
                WHERE CityName LIKE @Prefix
                  AND IsActive = 'Y'
                ORDER BY CityName";

            var result = new List<string>();

            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync(ct);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            var p = cmd.CreateParameter();
            p.ParameterName = "@Prefix";
            p.Value = $"{request.Prefix}%";
            cmd.Parameters.Add(p);

            using var reader = await cmd.ExecuteReaderAsync(ct);

            while (await reader.ReadAsync(ct))
            {
                result.Add(reader.GetString(0));
            }

            return result;
        }
    }
}
