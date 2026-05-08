using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ERP.Application.Queries;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetSubTypesQueryHandler : IRequestHandler<GetSubTypesQuery, List<string>>
    {
        private readonly ERPContext _context;
        private readonly IConfiguration _configuration;

        public GetSubTypesQueryHandler(ERPContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<List<string>> Handle(GetSubTypesQuery request, CancellationToken cancellationToken)
        {
            if (request.FilterType == FilterType.PRODUCT_CODE)
            {
                var productCodes = await _context.Database
                    .SqlQueryRaw<string>(@"
                        SELECT DISTINCT code AS Value
                        FROM Service_Mode WITH (NOLOCK)
                        ORDER BY code")
                    .ToListAsync(cancellationToken);

                return productCodes;
            }

            if (request.FilterType == FilterType.PAYMENT_TYPE)
            {
                var paymentTypes = await _context.Database
                    .SqlQueryRaw<string>(@"
                        SELECT DISTINCT PAYMENT_TYPE AS Value
                        FROM DWB_DATA WITH (NOLOCK)
                        WHERE PAYMENT_TYPE IN ('BOD','COD','FOC','FOD','PAID','TBB')")
                    .ToListAsync(cancellationToken);

                return paymentTypes;
            }

            return new List<string>();
        }
    }
}