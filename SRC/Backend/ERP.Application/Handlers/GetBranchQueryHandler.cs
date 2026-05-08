using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetBranchQueryHandler : IRequestHandler<GetBranchQuery, List<GetBranchDto>>
    {
        private readonly ERPContext _dbContext;

        public GetBranchQueryHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<GetBranchDto>> Handle(GetBranchQuery request, CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT Branch_Code, Branch_Code + ' - ' + Branch_Name AS Branch 
                FROM branch_master 
                WHERE IsActive = 'Y' 
                ORDER BY Branch_Code";

            return await _dbContext.Database
                .SqlQueryRaw<GetBranchDto>(sql)
                .ToListAsync(cancellationToken);
        }
    }
}
