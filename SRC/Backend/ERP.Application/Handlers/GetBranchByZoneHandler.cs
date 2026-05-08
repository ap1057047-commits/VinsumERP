using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetBranchByZoneHandler : IRequestHandler<GetBranchByZoneQuery, List<DropdownItemDto>>
    {
        private readonly ERPContext _db;

        public GetBranchByZoneHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<List<DropdownItemDto>> Handle(GetBranchByZoneQuery request, CancellationToken ct)
        {
            string sql = @"
            SELECT 
                Branch_Code + ' - ' + Branch_Name AS [Text],
                Branch_Code AS [Value]
            FROM Branch_Master
            WHERE IsActive='Y'
              AND NEW_ZONE={0}
            ORDER BY [Text]";

            return await _db.Database
                .SqlQueryRaw<DropdownItemDto>(sql, request.Zone)
                .ToListAsync(ct);
        }
    }
}
