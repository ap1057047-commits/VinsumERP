using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetAbsenceMasterQuery : IRequest<List<AbsenceMasterDto>>
    {
        public int DivCode { get; set; }
    }

    public class GetAbsenceMasterQueryHandler : IRequestHandler<GetAbsenceMasterQuery, List<AbsenceMasterDto>>
    {
        private readonly OracleDbContext _context;

        public GetAbsenceMasterQueryHandler(OracleDbContext context)
        {
            _context = context;
        }

        public async Task<List<AbsenceMasterDto>> Handle(GetAbsenceMasterQuery request, CancellationToken cancellationToken)
        {
            string sql = @"
                SELECT 
                    NVL(T.LEAVE_ID, 0) AS LeaveId,
                    NVL(T.BUSINESS_UNIT, 0) AS UnitId, 
                    NVL((SELECT MAX(B.UNIT_NAME) FROM HRM_BUSNESS_UNIT_MAST B WHERE B.UNIT_ID = T.BUSINESS_UNIT AND B.DIV_CODE = T.DIV_CODE), ' ') AS UnitName,
                    NVL(T.DIV_CODE, 0) AS DivCode,
                    NVL(T.LEAVE_CODE, ' ') AS LeaveCode,
                    NVL(T.LEAVE_NAME, ' ') AS LeaveName,
                    NVL(T.LEAVE_MODE, ' ') AS LeaveMode,
                    NVL(T.LEAVE_CAL, ' ') AS LeaveCalc,
                    NVL(T.LEAVE_DAYS, 0) AS LeaveDays,
                    NVL(T.VALID, 'IV') AS Valid,
                    NVL(M.USER_NAME, ' ') AS UserName,
                    NVL(TO_CHAR(T.AUD_DATE, 'DD-Mon-yyyy HH12:MI:SS AM'), ' ') AS AudDate,
                    NVL(K.USER_NAME, ' ') AS LastUserName,
                    NVL(TO_CHAR(T.LAST_UPD_DATE, 'DD-Mon-yyyy HH12:MI:SS AM'), ' ') AS LastAudDate

                FROM HRM_LEAVE_MAST T
                LEFT JOIN CM_LOGIN_DTL M ON T.DIV_CODE = M.DIV_CODE AND T.AUD_USER = M.USER_CODE
                LEFT JOIN CM_LOGIN_DTL K ON T.DIV_CODE = K.DIV_CODE AND T.LAST_UPD_USER = K.USER_CODE
                
                WHERE T.DIV_CODE = {0}
                ORDER BY T.LEAVE_ID";

            return await _context.Database.SqlQueryRaw<AbsenceMasterDto>(sql, request.DivCode)
                .ToListAsync(cancellationToken);
        }
    }
}
