using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class SearchCostCodeHandler : IRequestHandler<SearchCostCodeQuery, List<string>>
    {
        private readonly ERPContext _context;

        public SearchCostCodeHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<string>> Handle(
            SearchCostCodeQuery request,
            CancellationToken cancellationToken)
        {
            var sql = @"
                SELECT cost_code_desc + ' > ' + cost_code AS Value
                FROM FIN_COST_CODE_MAST
                WHERE cost_code LIKE '%' + @prefix + '%'
                   OR cost_code_desc LIKE '%' + @prefix + '%'
                ORDER BY Value
            ";

            return await _context.Database
                .SqlQueryRaw<string>(sql,
                    new SqlParameter("@prefix", request.Prefix))
                .ToListAsync(cancellationToken);
        }
    }
}
