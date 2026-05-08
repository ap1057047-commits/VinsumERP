using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetCustomerDropdownDtoHandler : IRequestHandler<GetCustomerDropdownQuery, List<CustomerDropdownItemDto>>
    {
        private readonly ERPContext _dbContext;

        public GetCustomerDropdownDtoHandler(ERPContext dbContext) => _dbContext = dbContext;

        public async Task<List<CustomerDropdownItemDto>> Handle(GetCustomerDropdownQuery request, CancellationToken cancellationToken)
        {
            string sql = $@"
            SELECT CAST(CUSTOMER_CODE AS VARCHAR) AS VAL,
                   CAST(CUSTOMER_CODE AS VARCHAR) + ' > ' + BRANCH + ' > ' + CUSTOMER_NAME AS TEXT
            FROM CUSTOMER
            WHERE IsActive='Y' AND BRANCH='{request.BranchCode}'
            ORDER BY CUSTOMER_NAME";

            return await _dbContext.Database
                .SqlQueryRaw<CustomerDropdownItemDto>(sql)
                .ToListAsync(cancellationToken);
        }
    }
}
