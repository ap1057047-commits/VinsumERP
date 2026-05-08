using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetUnreceivedChallansQueryHandler
        : IRequestHandler<GetUnreceivedChallansQuery, List<UnreceivedChallanDto>>
    {
        private readonly ERPContext _context;

        public GetUnreceivedChallansQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<UnreceivedChallanDto>> Handle(
            GetUnreceivedChallansQuery request,
            CancellationToken cancellationToken)
        {
            var result = new List<UnreceivedChallanDto>();

            var sql = @"
SELECT 
    bm.new_zone Zone,
    HDR.MNFHDRID CLN_NO,
    HDR.LORRYID VEH_NO,
    CONVERT(VARCHAR, HDR.MANIFESTDATE, 106) AS CLN_DT,
    HDR.FROMBRN,
    HDR.TOBRN,
    HDR.MANIFESTWEIGHT AS [CLN WT],
    DWB.DWBNO
FROM MNFHEADER HDR
JOIN BRANCH_MASTER BM 
    ON (HDR.TOBRN = BM.BRANCH_CODE AND HDR.TOBRN = '" + request.BranchCode + @"')
JOIN TBLMNFDETAIL DTL 
    ON (HDR.MNFHDRID = DTL.MNFHDRID)
JOIN DWB_DATA DWB 
    ON (DTL.DWBNO = DWB.DWBNO AND DWB.PRODUCT_CODE = 'FTL')
LEFT JOIN FLEET_EXPENSE_MASTER FEM 
    ON (HDR.LORRYID = FEM.VEHICLE_NO)
WHERE 
    ISNULL(HDR.ACK_IND, 'X') <> 'Y'
    AND HDR.MANIFESTTYPE = 'RC'
    AND FEM.VEHICLE_NO IS NULL
    AND CAST(HDR.MANIFESTDATE AS DATE) <= CAST(GETDATE() - 10 AS DATE)
    AND DWB.DELIVERY_TIME IS NULL
ORDER BY 1, 7, 5";

            using var command = _context.Database.GetDbConnection().CreateCommand();
            command.CommandText = sql;

            await _context.Database.OpenConnectionAsync(cancellationToken);

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new UnreceivedChallanDto
                {
                    Zone = reader[0]?.ToString(),
                    CLN_NO = reader[1]?.ToString(),
                    VEH_NO = reader[2]?.ToString(),
                    CLN_DT = reader[3]?.ToString(),
                    FROMBRN = reader[4]?.ToString(),
                    TOBRN = reader[5]?.ToString(),
                    CLN_WT = reader[6]?.ToString(),
                    DWBNO = reader[7]?.ToString()
                });
            }

            return result;
        }
    }
}
