using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetDocketDrsVehicleQueryHandler : IRequestHandler<GetDocketDrsVehicleQuery, ApiResponseDto<List<DocketDrsVehicleDto>>>
    {
        private readonly ERPContext _context;

        public GetDocketDrsVehicleQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<DocketDrsVehicleDto>>> Handle(GetDocketDrsVehicleQuery request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.FromDate == DateTime.MinValue)
                    return Fail("Please Enter From Date !!");

                if (request.ToDate == DateTime.MinValue)
                    return Fail("Please Enter To Date !!");

                var sql = """
                SELECT 
                    CAST(a.dwbno AS varchar(50)) DktNo,
                    FORMAT(a.dwb_date,'dd-MMM-yyyy') DktDt,
                    a.origin BkgStn,
                    a.destination DlyStn,
                    CAST(a.ACTUALWEIGHT AS varchar(20)) ACTUALWEIGHT,
                    CAST(a.CHARGABLE_WEIGHT AS varchar(20)) CHARGABLE_WEIGHT,

                    CAST(b.mnfhdrid AS varchar(50)) Route_CLN,
                    b.FromBrn RT_CLN_FROM,
                    b.ToBrn RT_CLN_TO,
                    FORMAT(b.ManifestDate,'dd-MMM-yyyy') RT_CLN_DT,
                    b.Lorryid RT_CLN_TRK,
                    CAST(b.refno AS varchar(50)) AS ROUTE_TCSNO,

                    CAST(c.mnfhdrid AS varchar(50)) DRS_NO,
                    c.FromBrn DRS_FROM,
                    c.ToBrn DRS_TO,
                    FORMAT(c.ManifestDate,'dd-MMM-yyyy') DRS_DATE,
                    c.Lorryid DRS_TRK,
                    CAST(c.refno AS varchar(50)) AS DRS_TCSNO,

                    FORMAT(c.Ack_Date,'dd-MMM-yyyy hh:mm tt') DRS_CloseDt,
                    d.customer_name
                FROM DWB_DATA a
                JOIN Tblmnfdetail BB ON a.dwbno = BB.dwbno
                JOIN mnfheader b ON b.mnfhdrid = BB.mnfhdrid
                JOIN Tblmnfdetail CC ON a.dwbno = CC.dwbno
                JOIN mnfheader c ON c.mnfhdrid = CC.mnfhdrid
                JOIN customer d ON a.consignee_code = d.customer_code
                WHERE 
                    b.lorryid <> c.LorryId
                    AND b.ManifestType = 'RC'
                    AND c.ManifestType = 'DC'
                    AND a.ACTUALWEIGHT >= 2000
                    AND a.DWB_DATE BETWEEN @fromDate AND @toDate
                    AND b.tobrn = a.destination
                    AND c.FromBrn = a.DESTINATION
                    AND c.lorryid <> 'SELF'
                    AND CAST(b.ack_date AS date) = CAST(c.manifestdate AS date)
                ORDER BY a.destination
            """;

                var data = await _context.Database
                    .SqlQueryRaw<DocketDrsVehicleDto>(
                        sql,
                        new SqlParameter("@fromDate", request.FromDate),
                        new SqlParameter("@toDate", request.ToDate)
                    )
                    .ToListAsync(cancellationToken);

                return new ApiResponseDto<List<DocketDrsVehicleDto>>
                {
                    Success = true,
                    Data = data
                };
            }
            catch (Exception ex)
            {
                var msg = ex.Message
                    .Replace("'", "")
                    .Replace("\"", "'")
                    .Replace("\r", "\\r")
                    .Replace("\n", "\\n");

                return Fail(msg);
            }
        }

        private static ApiResponseDto<List<DocketDrsVehicleDto>> Fail(string msg) =>
            new() { Success = false, Message = msg };
    }
}
