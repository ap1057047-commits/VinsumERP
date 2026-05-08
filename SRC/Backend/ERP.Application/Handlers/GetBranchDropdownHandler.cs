using ERP.Application.Queries;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetBranchDropdownHandler : IRequestHandler<GetBranchDropdownQuery, List<DropdownOptionDto>>
    {
        private readonly ERPContext _context;

        public GetBranchDropdownHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<DropdownOptionDto>> Handle(GetBranchDropdownQuery request, CancellationToken cancellationToken)
        {
            var sql = @"
            SELECT DISTINCT
                Branch_Code AS Value,
                Branch_Code + ' - ' + Branch_Name AS Label
            FROM Branch_Master
            WHERE IsActive = 'Y'
            ORDER BY Branch_Code
        ";

            return await _context.Database
                .SqlQueryRaw<DropdownOptionDto>(sql)
                .ToListAsync(cancellationToken);
        }
    }
}
