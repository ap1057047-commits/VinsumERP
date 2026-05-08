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
    public class SearchCustomersByNameHandler: IRequestHandler<SearchCustomersByNameQuery, List<string>>
    {
        private readonly ERPContext _db;

        public SearchCustomersByNameHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<List<string>> Handle(SearchCustomersByNameQuery request, CancellationToken ct)
        {
            string sql = @$"
        SELECT CUSTOMER_NAME+' > '+CAST(ISNULL(CORP_CUST_CODE,'') AS VARCHAR)+' > '
               +CAST(CUSTOMER_CODE AS VARCHAR) + ' > ' + BRANCH AS DATA
        FROM CUSTOMER
        WHERE IsActive='Y'
          AND CUSTOMER_NAME NOT LIKE 'axpr%'
          AND CUSTOMER_NAME LIKE '%{request.PrefixText}%'
        ORDER BY 1";

            return await _db.Database
                .SqlQueryRaw<string>(sql)
                .ToListAsync(ct);
        }
    }
}
