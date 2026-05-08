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
    public class GetCustomerDetailHandler : IRequestHandler<GetCustomerDetailQuery, string>
    {
        private readonly ERPContext _db;

        public GetCustomerDetailHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<string> Handle(GetCustomerDetailQuery request, CancellationToken ct)
        {
            string sql = @$"
        SELECT 
           BRANCH+'>'+CAST(CUSTOMER_CODE AS VARCHAR)+'>'+CUSTOMER_NAME+'>'+TYPE+
           '>'+CAST(PAN_NUMBER AS VARCHAR)+'>'+CAST(GSTIN AS VARCHAR)+'>'+ADDRESS+
           '>'+CITY+'>'+STATE+'>'+CAST(PIN_CODE AS VARCHAR)+'>'+
           DEALING_PERSON1+'>'+E_MAIL1+'>'+
           CASE WHEN ISACTIVE='Y' THEN 'ACTIVE' ELSE 'INACTIVE' END
           AS [Value]
        FROM CUSTOMER
        WHERE CUSTOMER_CODE = {{0}}
    ";

            return await _db.Database
                .SqlQueryRaw<string>(sql, request.CustomerCode)
                .FirstOrDefaultAsync(ct) ?? "N";
        }
    }
}
