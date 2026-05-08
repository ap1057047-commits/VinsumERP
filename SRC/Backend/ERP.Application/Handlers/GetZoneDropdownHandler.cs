using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetZoneDropdownHandler : IRequestHandler<GetZoneDropdownQuery, List<DropdownDto>>
    {
        private readonly ERPContext _dbContext;

        public GetZoneDropdownHandler(ERPContext dbContext) => _dbContext = dbContext;

        public async Task<List<DropdownDto>> Handle(GetZoneDropdownQuery request, CancellationToken cancellationToken)
        {
            string sql =
                @"SELECT DISTINCT NEW_ZONE AS VAL, NEW_ZONE AS TEXT
              FROM BRANCH_MASTER
              WHERE NEW_ZONE IS NOT NULL AND ISACTIVE='Y'
              ORDER BY 1";

            return await _dbContext.Database
                .SqlQueryRaw<DropdownDto>(sql)
                .ToListAsync(cancellationToken);
        }
    }
}
