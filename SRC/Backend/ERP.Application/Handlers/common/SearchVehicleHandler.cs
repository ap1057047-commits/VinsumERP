using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.DTOs.Common;
using ERP.Application.Queries.Common;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers.Common
{
    public class SearchVehicleHandler
        : IRequestHandler<SearchVehicleQuery, List<VehicleDto>>
    {
        private readonly ERPContext _context;

        public SearchVehicleHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<VehicleDto>> Handle(
            SearchVehicleQuery request,
            CancellationToken cancellationToken)
        {
            var sql = @"
SELECT Vehicle_no AS VehicleNo
FROM vehicle_master
WHERE isactive IN ('Y','A')
  AND status='Active'
  AND Vehicle_no LIKE @prefix";

            return await _context.Database
                .SqlQueryRaw<VehicleDto>(
                    sql,
                    new SqlParameter("@prefix", $"%{request.Prefix}%"))
                .ToListAsync(cancellationToken);
        }
    }
}
