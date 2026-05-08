using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetCustomerListQueryHandler : IRequestHandler<GetCustomerListQuery, List<CustomerListItem>>
    {
        private readonly ERPContext _dbContext;

        public GetCustomerListQueryHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<CustomerListItem>> Handle(GetCustomerListQuery request, CancellationToken ct)
        {
            string sql = request.Type == "N"
                ? @"SELECT DISTINCT
                        A.CORP_CUST_NAME + '  >  ' + CAST(A.CORP_CUST_CODE AS VARCHAR(50)) AS TEXT,
                        CAST(A.CORP_CUST_CODE AS VARCHAR(50)) AS VAL
                    FROM CORP_CUSTOMER_MAST A
                    JOIN RPE_FLOW_MASTER C ON (A.CUSTOMER_CODE = C.FROM_CUSTOMER)
                    LEFT JOIN CUST_PORTAL_LOGIN B ON (A.corp_cust_code = B.CORP_CUST_CODE)
                    WHERE ISNULL(A.CORP_CUST_NAME,'') <> '' 
                      AND B.CORP_CUST_CODE IS NULL
                    ORDER BY 1"
                : @"SELECT DISTINCT
                        A.CORP_CUST_NAME + '  >  ' + CAST(A.CORP_CUST_CODE AS VARCHAR(50)) AS TEXT,
                        CAST(A.CORP_CUST_CODE AS VARCHAR(50)) AS VAL
                    FROM CORP_CUSTOMER_MAST A
                    JOIN CUST_PORTAL_LOGIN B ON (A.corp_cust_code = B.CORP_CUST_CODE)
                    WHERE ISNULL(A.CORP_CUST_NAME,'') <> ''
                    ORDER BY 1";

            return await _dbContext.Database.SqlQueryRaw<CustomerListItem>(sql).ToListAsync(ct);
        }
    }
}
