using ERP.Application.Queries;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class SearchProductHandler : IRequestHandler<SearchProductQuery, List<string>>
    {
        private readonly ERPContext _dbContext;

        public SearchProductHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<string>> Handle(SearchProductQuery request, CancellationToken cancellationToken)
        {
            var vendor = new List<string>();
            if (!request.IsLooseKitAllowed)
            {
                return vendor;
            }

            string sqlQuery = @"
            SELECT TOP (@Count) RPE_ID + ' - ' + CAST(RPE_SYSTEM_ID AS VARCHAR) + ' - ' + RPE_TYPE 
            FROM RPE_ID_MASTER 
            WHERE RPE_ID LIKE '%' + @PrefixText + '%' OR RPE_SYSTEM_ID LIKE '%' + @PrefixText + '%'";

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@PrefixText", request.PrefixText ?? string.Empty),
                new SqlParameter("@Count", request.Count > 0 ? request.Count : 10)
            };

            vendor = await _dbContext.Database
                .SqlQueryRaw<string>(sqlQuery, parameters.ToArray())
                .ToListAsync(cancellationToken);

            return vendor;
        }
    }
}
