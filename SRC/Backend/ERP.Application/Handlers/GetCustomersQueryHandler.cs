using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetCustomersQueryHandler : IRequestHandler<GetCustomersQuery, List<string>>
    {
        private readonly ERPContext _context;
        private readonly IConfiguration _configuration;

        public GetCustomersQueryHandler(ERPContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<List<string>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.SearchQuery))
                return new List<string>();

            var customers = await _context.Database
                .SqlQueryRaw<string>(@"
                    SELECT TOP 10 customer_name + ' - ' + CONVERT(varchar, CUSTOMER_CODE) AS Value
                    FROM Customer WITH (NOLOCK)
                    WHERE IsActive='Y' AND customer_name LIKE {0}", $"%{request.SearchQuery}%")
                .ToListAsync(cancellationToken);

            return customers;
        }
    }
}