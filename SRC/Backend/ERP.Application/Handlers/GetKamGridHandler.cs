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
    public class GetKamGridHandler
    : IRequestHandler<GetKamGridQuery, List<Dictionary<string, object>>>
    {
        private readonly ERPContext _db;

        public GetKamGridHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<List<Dictionary<string, object>>> Handle(
            GetKamGridQuery req,
            CancellationToken ct)
        {
            string customer = req.CustomerCode ?? "";

            string sql = req.UserType == "A"
                ? @$"
                SELECT DISTINCT 
                    C.BRANCH,
                    C.CUSTOMER_NAME+'-'+CAST(C.CUSTOMER_CODE AS VARCHAR) AS CUSTOMER_NAME,
                    K.USERNAME+'-'+CAST(C.KAM_EMPLID AS VARCHAR) AS KAM_PERSON,
                    S.USERNAME+'-'+CAST(C.SALES_PERSON_EMPLID AS VARCHAR) AS SALES_PERSON,
                    M.USERNAME+'-'+CAST(C.MANAGER_EMPLID AS VARCHAR) AS MANAGER,
                    ISNULL(C.MONTHLY_CONTRACTED_VALUE,0) AS MONTHLY_CONTRACTED_VALUE,
                    ISNULL(C.MONTHLY_POTENTIAL_VALUE,0) AS MONTHLY_POTENTIAL_VALUE
                FROM CUSTOMER C
                LEFT JOIN EMPLOYEEMASTER K ON (K.EMPLID=C.KAM_EMPLID AND K.ISACTIVE='Y')
                LEFT JOIN EMPLOYEEMASTER S ON (S.EMPLID=C.SALES_PERSON_EMPLID AND S.ISACTIVE='Y')
                LEFT JOIN EMPLOYEEMASTER M ON (M.EMPLID=C.MANAGER_EMPLID AND M.ISACTIVE='Y')
                WHERE C.ISACTIVE='Y'
                  AND C.CUSTOMER_CODE =
                        CASE WHEN '{customer}'=''
                             THEN C.CUSTOMER_CODE
                             ELSE '{customer}'
                        END
                ORDER BY CUSTOMER_NAME"
                : @$"
                SELECT DISTINCT 
                    C.BRANCH,
                    C.CUSTOMER_NAME+'-'+CAST(C.CUSTOMER_CODE AS VARCHAR) AS CUSTOMER_NAME,
                    K.USERNAME+'-'+CAST(C.KAM_EMPLID AS VARCHAR) AS KAM_PERSON,
                    S.USERNAME+'-'+CAST(C.SALES_PERSON_EMPLID AS VARCHAR) AS SALES_PERSON,
                    M.USERNAME+'-'+CAST(C.MANAGER_EMPLID AS VARCHAR) AS MANAGER,
                    ISNULL(C.MONTHLY_CONTRACTED_VALUE,0) AS MONTHLY_CONTRACTED_VALUE,
                    ISNULL(C.MONTHLY_POTENTIAL_VALUE,0) AS MONTHLY_POTENTIAL_VALUE
                FROM CUSTOMER C
                LEFT JOIN EMPLOYEEMASTER K ON (K.EMPLID=C.KAM_EMPLID AND K.ISACTIVE='Y')
                LEFT JOIN EMPLOYEEMASTER S ON (S.EMPLID=C.SALES_PERSON_EMPLID AND S.ISACTIVE='Y')
                LEFT JOIN EMPLOYEEMASTER M ON (M.EMPLID=C.MANAGER_EMPLID AND M.ISACTIVE='Y')
                WHERE C.ISACTIVE='Y'
                  AND C.MANAGER_EMPLID='{req.UserCode}'
                ORDER BY CUSTOMER_NAME";

            var result = new List<Dictionary<string, object>>();

            var conn = _db.Database.GetDbConnection();
            await conn.OpenAsync(ct);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                var row = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                    row[reader.GetName(i)] =
                        reader.IsDBNull(i) ? null : reader.GetValue(i);
                result.Add(row);
            }

            return result;
        }
    }
}
