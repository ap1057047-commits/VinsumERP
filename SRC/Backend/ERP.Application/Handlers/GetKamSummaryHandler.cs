using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetKamSummaryHandler
    : IRequestHandler<GetKamSummaryQuery, List<KamSummaryRowDto>>
    {
        private readonly ERPContext _db;

        public GetKamSummaryHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<List<KamSummaryRowDto>> Handle(
            GetKamSummaryQuery req,
            CancellationToken ct)
        {
            string sql;

            if (req.UserType == "A")
            {
                sql = @"
                SELECT DISTINCT
                    C.BRANCH,
                    C.CUSTOMER_NAME + '-' + CAST(C.CUSTOMER_CODE AS VARCHAR) AS CustomerName,
                    K.USERNAME + '-' + CAST(C.KAM_EMPLID AS VARCHAR) AS KamPerson,
                    S.USERNAME + '-' + CAST(C.SALES_PERSON_EMPLID AS VARCHAR) AS SalesPerson,
                    M.USERNAME + '-' + CAST(C.MANAGER_EMPLID AS VARCHAR) AS Manager,
                    ISNULL(C.MONTHLY_CONTRACTED_VALUE,0) AS MonthlyContractedValue,
                    ISNULL(C.MONTHLY_POTENTIAL_VALUE,0) AS MonthlyPotentialValue
                FROM CUSTOMER C
                LEFT JOIN EMPLOYEEMASTER K ON (K.EMPLID=C.KAM_EMPLID AND K.ISACTIVE='Y')
                LEFT JOIN EMPLOYEEMASTER S ON (S.EMPLID=C.SALES_PERSON_EMPLID AND S.ISACTIVE='Y')
                LEFT JOIN EMPLOYEEMASTER M ON (M.EMPLID=C.MANAGER_EMPLID AND M.ISACTIVE='Y')
                WHERE C.ISACTIVE='Y'
                  AND (@cust='' OR C.CUSTOMER_CODE=@cust)
                ORDER BY CustomerName";
            }
            else
            {
                sql = @"
                SELECT DISTINCT
                    C.BRANCH,
                    C.CUSTOMER_NAME + '-' + CAST(C.CUSTOMER_CODE AS VARCHAR) AS CustomerName,
                    K.USERNAME + '-' + CAST(C.KAM_EMPLID AS VARCHAR) AS KamPerson,
                    S.USERNAME + '-' + CAST(C.SALES_PERSON_EMPLID AS VARCHAR) AS SalesPerson,
                    M.USERNAME + '-' + CAST(C.MANAGER_EMPLID AS VARCHAR) AS Manager,
                    ISNULL(C.MONTHLY_CONTRACTED_VALUE,0) AS MonthlyContractedValue,
                    ISNULL(C.MONTHLY_POTENTIAL_VALUE,0) AS MonthlyPotentialValue
                FROM CUSTOMER C
                LEFT JOIN EMPLOYEEMASTER K ON (K.EMPLID=C.KAM_EMPLID AND K.ISACTIVE='Y')
                LEFT JOIN EMPLOYEEMASTER S ON (S.EMPLID=C.SALES_PERSON_EMPLID AND S.ISACTIVE='Y')
                LEFT JOIN EMPLOYEEMASTER M ON (M.EMPLID=C.MANAGER_EMPLID AND M.ISACTIVE='Y')
                WHERE C.ISACTIVE='Y'
                  AND C.MANAGER_EMPLID=@userCode
                ORDER BY CustomerName";
            }

            return await _db.Database
                .SqlQueryRaw<KamSummaryRowDto>(
                    sql,
                    new SqlParameter("@cust", req.CustomerCode ?? ""),
                    new SqlParameter("@userCode", req.UserCode ?? "")
                )
                .ToListAsync(ct);
        }
    }
}
