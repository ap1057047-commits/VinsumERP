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
    public class GetToCustomerHandler
    : IRequestHandler<GetToCustomerQuery, List<CustomerDto>>
    {
        private readonly ERPContext _db;

        public GetToCustomerHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<List<CustomerDto>> Handle(
            GetToCustomerQuery request,
            CancellationToken ct)
        {
            string sql = $@"
            SELECT
                CONCAT(CUSTOMER_NAME,' : ',ISNULL(CUSTOMER_CODE,0)) AS [Text],
                CONCAT(
                    ISNULL(CUSTOMER_CODE,0),'>',
                    ISNULL(ADDRESS,''),',',
                    ISNULL(CITY,''),',',
                    ISNULL(STATE,''),',',
                    ISNULL(PIN_code,0)
                ) AS [Value]
            FROM CUSTOMER
            WHERE ISACTIVE='Y'
                AND CUSTOMER_CODE<>103296
                AND LEN(ISNULL(GSTIN,''))>=15
                AND CUSTOMER_NAME NOT LIKE 'vinsum%'
                AND BRANCH = '{request.Branch}'
            ORDER BY 1";

            return await _db.Database
                .SqlQueryRaw<CustomerDto>(sql)
                .ToListAsync(ct);
        }
    }
}
