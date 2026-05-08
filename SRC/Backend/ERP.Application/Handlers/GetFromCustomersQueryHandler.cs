using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using ERP.Application.DTOs;

namespace ERP.Application.Handlers
{
    public class GetFromCustomersQueryHandler : IRequestHandler<GetFromCustomersQuery, IEnumerable<DropdownItemDto>>
    {
        private readonly ERPContext _context;

        // Converted Raw SQL Query (using PascalCase column names)
        private const string RawSql = @"
            SELECT DISTINCT 
                A.BRANCH +' > '+CAST(A.CUSTOMER_CODE AS VARCHAR) +' > '+ A.CUSTOMER_NAME Text,
                CAST(A.CUSTOMER_CODE AS VARCHAR) AS [Value]
                FROM CUSTOMER A 
                JOIN CUST_PORTAL_LOGIN C ON (A.CORP_CUST_CODE=C.CORP_CUST_CODE)
                JOIN RPE_FLOW_MASTER B ON (A.CUSTOMER_CODE=B.FROM_CUSTOMER AND B.DIVISION='VINSUM')
                ORDER BY 1";


        public GetFromCustomersQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DropdownItemDto>> Handle(GetFromCustomersQuery request, CancellationToken cancellationToken)
        {
            var results = await _context.Database
                .SqlQueryRaw<DropdownItemDto>(RawSql)
                .ToListAsync(cancellationToken);

            return results;
        }
    }
}