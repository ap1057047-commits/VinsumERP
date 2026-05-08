using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetCustomersByBranchCodeHandler : IRequestHandler<GetCustomersByBranchCodeQuery, List<CustomerDropdownItem>>
    {
        private readonly ERPContext _dbContext;

        public GetCustomersByBranchCodeHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<CustomerDropdownItem>> Handle(GetCustomersByBranchCodeQuery request, CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT CUSTOMER_NAME AS name,
                       CAST(CUSTOMER_CODE AS NVARCHAR(50)) AS value
                FROM CUSTOMER
                WHERE IsActive='Y' AND BRANCH = {0}
                ORDER BY CUSTOMER_NAME";

            return await _dbContext.Database
                .SqlQueryRaw<CustomerDropdownItem>(sql, request.BranchCode)
                .ToListAsync(cancellationToken);
        }
    }
}
