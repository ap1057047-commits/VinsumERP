using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Application.Commands;
using Microsoft.Extensions.Configuration;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetBranchesForStockQueryHandler : IRequestHandler<GetBranchesForStockQuery, List<BranchOption>>
    {
        private readonly ERPContext _context;
        private readonly IConfiguration _configuration;

        public GetBranchesForStockQueryHandler(ERPContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<List<BranchOption>> Handle(GetBranchesForStockQuery request, CancellationToken cancellationToken)
        {
            var sql = @"
                SELECT Branch_Code AS Value, Branch_Code + ' - ' + Branch_Name AS Label 
                FROM Branch_Master WITH (NOLOCK)
                WHERE IsActive='Y' 
                ORDER BY Branch_Code + ' - ' + Branch_Name";

            var branches = await _context.Database
                .SqlQueryRaw<BranchOption>(sql)
                .ToListAsync(cancellationToken);

            return branches;
        }
    }
}
