using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetLoanMasterQuery : IRequest<List<LoanMasterDto>>
    {
        public int DivCode { get; set; }
    }

    public class GetLoanMasterQueryHandler : IRequestHandler<GetLoanMasterQuery, List<LoanMasterDto>>
    {
        private readonly OracleDbContext _context;

        public GetLoanMasterQueryHandler(OracleDbContext context)
        {
            _context = context;
        }

        public async Task<List<LoanMasterDto>> Handle(GetLoanMasterQuery request, CancellationToken cancellationToken)
        {
            // Using Table name and structure as per source project
            // Note: In some systems DIV_CODE might represent the UnitId for this specific master
            string sql = @"
                SELECT 
                    NVL(T.LOAN_ID, 0) AS LoanId,
                    NVL(T.DIV_CODE, 0) AS UnitId, 
                    NVL((SELECT MAX(B.UNIT_NAME) FROM HRM_BUSNESS_UNIT_MAST B WHERE B.UNIT_ID = T.DIV_CODE AND B.DIV_CODE = T.DIV_CODE), ' ') AS UnitName,
                    NVL(T.LOAN_TYPE, ' ') AS LoanShortName,
                    NVL(T.LOAN_DESC, ' ') AS LoanName,
                    NVL(T.MAX_LIMIT, 0) AS MaxAmount,
                    NVL(T.DIV_CODE, 0) AS DivCode,
                    NVL(T.VALID, 'IV') AS Valid,
                    NVL(M.USER_NAME, ' ') AS UserName,
                    NVL(TO_CHAR(T.AUD_DATE, 'DD-Mon-yyyy HH12:MI:SS AM'), ' ') AS AudDate,
                    NVL(K.USER_NAME, ' ') AS LastUserName,
                    NVL(TO_CHAR(T.LAST_UPD_DATE, 'DD-Mon-yyyy HH12:MI:SS AM'), ' ') AS LastAudDate

                FROM HRM_LOAN_TYPE T
                LEFT JOIN VINSUMCORE.CM_LOGIN_DTL M ON T.DIV_CODE = M.DIV_CODE AND T.AUD_USER = M.USER_CODE
                LEFT JOIN VINSUMCORE.CM_LOGIN_DTL K ON T.DIV_CODE = K.DIV_CODE AND T.LAST_UPD_USER = K.USER_CODE
                
                WHERE T.DIV_CODE = {0}
                ORDER BY T.LOAN_ID";

            return await _context.Database.SqlQueryRaw<LoanMasterDto>(sql, request.DivCode)
                .ToListAsync(cancellationToken);
        }
    }
}
