using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetCustomerControllingListHandler : IRequestHandler<GetCustomerControllingListQuery, List<CustomerControllingRow>>
    {
        private readonly ERPContext _dbContext;

        public GetCustomerControllingListHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<CustomerControllingRow>> Handle(GetCustomerControllingListQuery request, CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT 
                    CAST(CUSTOMER_CODE AS NVARCHAR(50)) AS CUSTOMER_CODE,
                    CUSTOMER_NAME,
                    BRANCH,
                    CONTROLLING_BRANCH
                FROM CUSTOMER
                WHERE IsActive='Y'
                  AND BRANCH = CASE WHEN {0} = '' THEN BRANCH ELSE {0} END
                  AND CUSTOMER_CODE = CASE WHEN {1} = '' THEN CUSTOMER_CODE ELSE {1} END
                ORDER BY CUSTOMER_NAME";

            return await _dbContext.Database
                .SqlQueryRaw<CustomerControllingRow>(
                    sql,
                    request.Branch ?? "",
                    request.CustomerCode ?? ""
                )
                .ToListAsync(cancellationToken);
        }
    }
}
