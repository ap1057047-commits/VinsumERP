using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Application.Commands;
using Microsoft.Extensions.Configuration;
using ERP.Application.Queries;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetBranchesForBookingQueryHandler : IRequestHandler<GetBranchesForBookingQuery, List<BranchInfo>>
    {
        private readonly ERPContext _context;
        private readonly IConfiguration _configuration;

        public GetBranchesForBookingQueryHandler(ERPContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<List<BranchInfo>> Handle(GetBranchesForBookingQuery request, CancellationToken cancellationToken)
        {
            var sql = @"
                SELECT Branch_Code AS BranchCode, Branch_Code + ' - ' + Branch_Name AS BranchName
                FROM Branch_Master WITH (NOLOCK)
                WHERE IsActive='Y'";

            var parameters = new List<object>();

            if (request.UserType != BookingUserType.CRPRT && !string.IsNullOrEmpty(request.UserBranch))
            {
                sql += " AND Branch_Code = {0}";
                parameters.Add(request.UserBranch);
            }

            sql += " ORDER BY Branch_Name";

            var branches = await _context.Database
                .SqlQueryRaw<BranchInfo>(sql, parameters.ToArray())
                .ToListAsync(cancellationToken);

            return branches;
        }
    }
}