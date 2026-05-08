using MediatR;
using ERP.Application.Queries;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ERP.Infrastructure.Data;
using ERP.Application.DTOs;
using ERP.Domain.Entities.Current;

namespace ERP.Application.Handlers
{
    public class GetDistinctZonesQueryHandler : IRequestHandler<GetDistinctZonesQuery, IEnumerable<ZoneDto>>
    {
        private readonly ERPContext _context;

        public GetDistinctZonesQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ZoneDto>> Handle(GetDistinctZonesQuery request, CancellationToken cancellationToken)
        {
            IQueryable<BranchMaster> query = _context.BranchMasters
                .Where(b => b.NewZone != null && b.IsActive == "Y");

            if (request.BranchType != "CRPRT" && !string.IsNullOrWhiteSpace(request.BranchCode))
            {
                query = query.Where(b => b.BranchCode == request.BranchCode);
            }
            var zones = await query
                .Select(b => b.NewZone!) // Select the non-null string
                .Distinct()
                .OrderBy(zone => zone)
                .Select(zone => new ZoneDto { Zone = zone })
                .ToListAsync(cancellationToken);

            return zones;
        }
    }
}