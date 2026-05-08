using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetBranchDetailsHandler : IRequestHandler<GetBranchDetailsQuery, List<BranchDetailsDto>>
    {
        private readonly ERPContext _context;

        public GetBranchDetailsHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<BranchDetailsDto>> Handle(GetBranchDetailsQuery request, CancellationToken cancellationToken)
        {
            var sql = @"
                SELECT
                    branch_code      AS BranchCode,
                    branch_name      AS BranchName,
                    branch_address   AS BranchAddress,
                    branch_city      AS BranchCity,
                    Branch_PinCode   AS BranchPincode,
                    ContactPerson    AS ContactPerson,
                    MobileNo         AS ContactNo,
                    GSTIN,
                    Branch_State     AS BranchState,
                    NEW_ZONE         AS Zone
                FROM branch_master
                WHERE IsActive = 'y'
            ";

            return await _context.Database
                .SqlQueryRaw<BranchDetailsDto>(sql)
                .ToListAsync(cancellationToken);
        }
    }
}
