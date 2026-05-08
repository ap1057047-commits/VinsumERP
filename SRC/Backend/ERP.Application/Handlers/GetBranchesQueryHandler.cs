using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Domain.Entities.Current;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ERP.Application.Handlers
{
    public class GetBranchesQueryHandler : IRequestHandler<GetBranchesQuery, List<BranchMaster>>
    {
        private readonly ERPContext _context;
        private readonly IConfiguration _configuration;

        public GetBranchesQueryHandler(ERPContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<List<BranchMaster>> Handle(GetBranchesQuery request, CancellationToken cancellationToken)
        {
            var sql = @"
                SELECT Branch_Code AS BranchCode, Branch_Code + ' - ' + Branch_Name AS Branch
                FROM Branch_Master WITH (NOLOCK)
                WHERE IsActive='Y'";

            var parameters = new List<object>();

            if (request.UserType != UserType.CRPRT && !string.IsNullOrEmpty(request.UserBranch))
            {
                sql += " AND Branch_Code = {0}";
                parameters.Add(request.UserBranch);
            }

            sql += " ORDER BY Branch_Name";

            var branches = await _context.Database
                .SqlQueryRaw<BranchMaster>(sql, parameters.ToArray())
                .ToListAsync(cancellationToken);

            return branches;
        }
    }
}