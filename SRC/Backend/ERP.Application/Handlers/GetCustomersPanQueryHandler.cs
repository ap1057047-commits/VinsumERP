using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetCustomersPanQueryHandler : IRequestHandler<GetCustomersPanQuery, List<DropdownItemDto>>
    {
        private readonly ERPContext _dbContext;

        public GetCustomersPanQueryHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<DropdownItemDto>> Handle(GetCustomersPanQuery request, CancellationToken cancellationToken)
        {
            if (request.IsCodeWise)
            {
                string strQuery = @"
                SELECT DISTINCT 
                    concat(a.CUSTOMER_CODE,' - ',a.customer_name,' - ',a.PAN_NUMBER,' - ',a.BRANCH) AS Text, 
                    CAST(A.CUSTOMER_CODE AS varchar) AS Value  
                FROM CUSTOMER A
                    JOIN rpe_flow_master c ON (c.from_customer=a.customer_code OR a.CUSTOMER_CODE=c.TO_CUSTOMER)
                WHERE a.IsActive='Y' 
                UNION
                SELECT DISTINCT 
                    concat(a.CUSTOMER_CODE,' - ',a.customer_name,' - ',a.PAN_NUMBER,' - ',a.BRANCH) AS Text, 
                    CAST(A.CUSTOMER_CODE AS varchar) AS Value  
                FROM CUSTOMER A 
                WHERE A.PAN_NUMBER='AASCA2569B' ORDER BY Text";

                return await _dbContext.Database
                    .SqlQueryRaw<DropdownItemDto>(strQuery)
                    .ToListAsync(cancellationToken);
            }
            else
            {
                string strQuery = @"
                SELECT DISTINCT 
                    isnull(b.Corp_cust_name, a.customer_name) AS ""Text"", 
                    A.PAN_NUMBER AS ""Value"" 
                FROM 
                    CUSTOMER A
                    JOIN CORP_CUSTOMER_MAST b ON (a.CUSTOMER_CODE = b.customer_code)
                    JOIN rpe_flow_master c ON (c.from_customer = a.customer_code OR a.CUSTOMER_CODE = c.TO_CUSTOMER)
                WHERE 
                    a.IsActive = 'Y' 
                    AND isnull(a.PAN_NUMBER, '') <> '' 
                ORDER BY 1";

                return await _dbContext.Database
                    .SqlQueryRaw<DropdownItemDto>(strQuery)
                    .ToListAsync(cancellationToken);
            }
        }
    }
}
