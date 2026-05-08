using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetKamCustomerDetailsHandler
    : IRequestHandler<GetKamCustomerDetailsQuery, List<KamEditableRowDto>>
    {
        private readonly ERPContext _db;

        public GetKamCustomerDetailsHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<List<KamEditableRowDto>> Handle(
            GetKamCustomerDetailsQuery req,
            CancellationToken ct)
        {
            const string sql = @"
            SELECT
                C.BRANCH,
                CAST(C.CUSTOMER_CODE AS VARCHAR) AS CustomerCode,
                C.CUSTOMER_NAME + '-' + CAST(C.CUSTOMER_CODE AS VARCHAR) AS CustomerName,
                CAST(C.KAM_EMPLID AS VARCHAR) AS KamEmplid,
                CAST(C.SALES_PERSON_EMPLID AS VARCHAR) AS SalesPersonEmplid,
                CAST(C.MANAGER_EMPLID AS VARCHAR) AS ManagerEmplid,
                ISNULL(C.MONTHLY_CONTRACTED_VALUE, 0) AS MonthlyContractedValue,
                ISNULL(C.MONTHLY_POTENTIAL_VALUE, 0) AS MonthlyPotentialValue
            FROM CUSTOMER C
            WHERE C.CUSTOMER_CODE = @customerCode
              AND C.ISACTIVE = 'Y'";

            return await _db.Database
                .SqlQueryRaw<KamEditableRowDto>(
                    sql,
                    new SqlParameter("@customerCode", req.CustomerCode)
                )
                .ToListAsync(ct);
        }
    }
}
