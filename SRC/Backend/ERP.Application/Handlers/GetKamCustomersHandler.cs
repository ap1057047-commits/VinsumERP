using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetKamCustomersHandler
    : IRequestHandler<GetKamCustomersQuery, List<KamCustomerDto>>
    {
        private readonly ERPContext _db;

        public GetKamCustomersHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<List<KamCustomerDto>> Handle(
    GetKamCustomersQuery request,
    CancellationToken ct)
        {
            string sql =
                request.UserType == "A"
                ? @"SELECT 
                CAST(CUSTOMER_CODE AS VARCHAR) AS CustomerCode,
                CUSTOMER_NAME AS CustomerName,
                BRANCH
            FROM CUSTOMER
            WHERE ISACTIVE = 'Y'
            ORDER BY CUSTOMER_NAME"
                : @"SELECT 
                CAST(CUSTOMER_CODE AS VARCHAR) AS CustomerCode,
                CUSTOMER_NAME AS CustomerName,
                BRANCH
            FROM CUSTOMER
            WHERE ISACTIVE = 'Y'
              AND MANAGER_EMPLID = @userCode
            ORDER BY CUSTOMER_NAME";

            return await _db.Database
                .SqlQueryRaw<KamCustomerDto>(
                    sql,
                    new SqlParameter("@userCode", request.UserCode)
                )
                .ToListAsync(ct);
        }
    }
}
