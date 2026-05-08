using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetCustomersByBranchHandler : IRequestHandler<GetCustomersByBranchQuery, List<CustomerDto>>
    {
        private readonly ERPContext _dbContext;

        public GetCustomersByBranchHandler(ERPContext dbContext) => _dbContext = dbContext;

        public async Task<List<CustomerDto>> Handle(GetCustomersByBranchQuery request, CancellationToken cancellationToken)
        {
            string sql = $@"
            SELECT CUSTOMER_NAME +' > '+ CAST(CUSTOMER_CODE AS VARCHAR) AS Text,
                   CAST(CUSTOMER_CODE AS VARCHAR) AS Value
            FROM CUSTOMER
            WHERE BRANCH='{request.Branch}'
              AND ISNULL(ISACTIVE,'N')='Y'
              AND CUSTOMER_NAME NOT LIKE 'axp%'
        ";

            return await _dbContext.Database
                .SqlQueryRaw<CustomerDto>(sql)
                .ToListAsync(cancellationToken);
        }
    }
}
