using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Application.Queries;
using Microsoft.Data.SqlClient;
using ERP.Infrastructure.Data;
using ERP.Application.DTOs;

namespace ERP.Application.Handlers
{
    public class GetToCustomersQueryHandler : IRequestHandler<GetToCustomersQuery, IEnumerable<DropdownItemDto>>
    {
        private readonly ERPContext _context;

        private const string RawSql = @"
            SELECT DISTINCT 
                D.BRANCH + ' > ' + CAST(D.CUSTOMER_CODE AS VARCHAR) +' > '+ D.CUSTOMER_NAME AS [Text],
                CAST(D.CUSTOMER_CODE AS VARCHAR) AS [Value]
            FROM CUST_PORTAL_LOGIN A 
            JOIN CUSTOMER B ON (A.CORP_CUST_CODE=B.CORP_CUST_CODE AND B.CUSTOMER_CODE = @FromCustomerCode)
            JOIN RPE_FLOW_MASTER C ON (B.CUSTOMER_CODE=C.FROM_CUSTOMER AND C.DIVISION='VINSUM')
            JOIN CUSTOMER D ON (C.TO_CUSTOMER=D.CUSTOMER_CODE)";

        public GetToCustomersQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DropdownItemDto>> Handle(
            GetToCustomersQuery request,
            CancellationToken cancellationToken)
        {
            var customerCodeParam = new SqlParameter("@FromCustomerCode", request.FromCustomerCode);

            var results = await _context.Database
                .SqlQueryRaw<DropdownItemDto>(RawSql, customerCodeParam)
                .ToListAsync(cancellationToken);

            return results;
        }
    }
}