using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetCustomersForBookingQueryHandler : IRequestHandler<GetCustomersForBookingQuery, List<string>>
    {
        private readonly ERPContext _context;
        private readonly IConfiguration _configuration;

        public GetCustomersForBookingQueryHandler(ERPContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<List<string>> Handle(GetCustomersForBookingQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.SearchQuery))
                return new List<string>();

            var customers = await _context.Database
                .SqlQueryRaw<string>(@"
                    SELECT TOP 10 customer_name + ' - ' + CONVERT(varchar, CUSTOMER_CODE) AS Value
                    FROM Customer WITH (NOLOCK)
                    WHERE IsActive='Y' AND customer_name LIKE {0}
                    ORDER BY customer_name", $"%{request.SearchQuery}%")
                .ToListAsync(cancellationToken);

            return customers;
        }
    }
}
