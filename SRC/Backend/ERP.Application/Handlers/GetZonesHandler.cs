using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetZonesHandler : IRequestHandler<GetZonesQueries, List<ZoneDropdownDto>>
    {
        private readonly ERPContext _dbContext;

        public GetZonesHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<ZoneDropdownDto>> Handle(GetZonesQueries request, CancellationToken cancellationToken)
        {
            string sql = request.Branch == "GGCO"
            ? "SELECT DISTINCT New_Zone AS TEXT FROM Branch_Master WHERE IsActive='Y'"
            : "SELECT DISTINCT New_Zone AS TEXT FROM Branch_Master WHERE IsActive='Y' AND Branch_code = {0}";

            return request.Branch == "GGCO"
                ? await _dbContext.Database.SqlQueryRaw<ZoneDropdownDto>(sql).ToListAsync(cancellationToken)
                : await _dbContext.Database.SqlQueryRaw<ZoneDropdownDto>(sql, request.Branch).ToListAsync(cancellationToken);
        }
    }
}
