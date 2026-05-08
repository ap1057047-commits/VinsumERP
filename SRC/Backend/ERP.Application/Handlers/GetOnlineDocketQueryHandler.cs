using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetOnlineDocketQueryHandler : IRequestHandler<GetOnlineDocketQuery, OnlineDocketResponse>
    {
        private readonly ERPContext _dbContext;

        public GetOnlineDocketQueryHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OnlineDocketResponse> Handle(GetOnlineDocketQuery request, CancellationToken cancellationToken)
        {
            string sqlQuery = $@"
            SELECT CAST(MAX(dwbid)+1 AS VARCHAR) AS UID 
            FROM cm_stat_dtl 
            WHERE branch_code='{request.BranchCode}'";

            var result = await _dbContext.Database
                .SqlQueryRaw<string>(sqlQuery)
                .ToListAsync(cancellationToken);

            string nextDocket = result?.FirstOrDefault()?.Trim() ?? "N";

            return new OnlineDocketResponse
            {
                NextDocketNumber = nextDocket
            };
        }
    }
}
