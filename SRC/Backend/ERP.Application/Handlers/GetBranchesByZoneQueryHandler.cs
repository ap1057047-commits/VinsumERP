using MediatR;
using ERP.Application.Queries;
using Microsoft.EntityFrameworkCore;
using ERP.Infrastructure.Data;
using ERP.Application.DTOs;

namespace ERP.Application.Handlers
{
    public class GetBranchesByZoneQueryHandler : IRequestHandler<GetBranchesByZoneQuery, IEnumerable<BranchesDto>>
    {
        private readonly ERPContext _context;

        public GetBranchesByZoneQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BranchesDto>> Handle(GetBranchesByZoneQuery request, CancellationToken cancellationToken)
        {
            string zoneList = string.Join(",", request.SelectedZones.Select(z => $"'{z}'"));
            string sqlQuery = @"SELECT Branch_Code AS BranchCode, (Branch_Code + ' - ' + Branch_Name) AS BranchDisplay 
                    FROM Branch_Master WHERE NEW_ZONE in (" + zoneList + ") and isactive='Y' order by Branch_Name";

            var branches = await _context.Database
                .SqlQueryRaw<BranchesDto>(sqlQuery)
                .ToListAsync(cancellationToken);

            return branches;
        }
    }
}