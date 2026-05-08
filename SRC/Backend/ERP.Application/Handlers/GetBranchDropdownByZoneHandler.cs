using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetBranchDropdownByZoneHandler : IRequestHandler<GetBranchDropdownByZoneQuery, List<DropdownDto>>
    {
        private readonly ERPContext _dbContext;

        public GetBranchDropdownByZoneHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<DropdownDto>> Handle(GetBranchDropdownByZoneQuery request, CancellationToken cancellationToken)
        {
            string sql = $@"
            SELECT BRANCH_CODE AS VAL,
                   BRANCH_CODE + ' > ' + BRANCH_NAME AS TEXT
            FROM BRANCH_MASTER
            WHERE ISACTIVE='Y'
              AND NEW_ZONE='{request.Zone}'
            ORDER BY 1";

            return await _dbContext.Database
                .SqlQueryRaw<DropdownDto>(sql)
                .ToListAsync(cancellationToken);
        }
    }
}
