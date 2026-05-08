using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetZonesForBookingQueryHandler : IRequestHandler<GetZonesForBookingQuery, List<string>>
    {
        private readonly ERPContext _context;
        private readonly IConfiguration _configuration;

        public GetZonesForBookingQueryHandler(ERPContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<List<string>> Handle(GetZonesForBookingQuery request, CancellationToken cancellationToken)
        {
            var zones = await _context.Database
                .SqlQueryRaw<string>(@"
                    SELECT DISTINCT NEW_ZONE AS Value
                    FROM BRANCH_MASTER WITH (NOLOCK)
                    WHERE NEW_ZONE IS NOT NULL AND ISACTIVE='Y'
                    ORDER BY NEW_ZONE")
                .ToListAsync(cancellationToken);

            return zones;
        }
    }
}