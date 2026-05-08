using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ERP.Application.DTOs.Common;
using ERP.Application.Queries.Common;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers.Common
{
    public class SearchDocketHandler
        : IRequestHandler<SearchDocketQuery, List<SearchDocketDto>>
    {
        private readonly ERPContext _context;

        public SearchDocketHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<SearchDocketDto>> Handle(
            SearchDocketQuery request,
            CancellationToken cancellationToken)
        {
            var sql = @"
SELECT
    DD.DWBNO            AS DwbNo,
    DD.ORIGIN           AS Origin,
    DD.DESTINATION      AS Destination,
    SH.CUSTOMER_NAME    AS Consignor,
    CN.CUSTOMER_NAME    AS Consignee,
    DD.TOTAL_PCS        AS TotalPcs,
    DD.ACTUALWEIGHT     AS ActualWeight
FROM DWB_DATA DD
LEFT JOIN CUSTOMER SH ON SH.CUSTOMER_CODE = DD.SHIPPER_CODE
LEFT JOIN CUSTOMER CN ON CN.CUSTOMER_CODE = DD.CONSIGNEE_CODE
LEFT JOIN HubStock HS ON HS.Dwbno = DD.DWBNO
WHERE
    HS.Location = @fromBranch
    AND HS.CLN_Exists_Flag <> 'Y'
    AND CONVERT(date, ISNULL(HS.In_Date, DD.DWB_DATE)) <= @manifestDate
    AND (HS.Out_Date IS NULL OR HS.Out_Date = '1900-01-01')
    AND DD.DWBNO LIKE @dwbNo";

            return await _context.Database
                .SqlQueryRaw<SearchDocketDto>(
                    sql,
                    new SqlParameter("@fromBranch", request.FromBranch),
                    new SqlParameter("@manifestDate", request.ManifestDate),
                    new SqlParameter("@dwbNo", $"%{request.DwbNo}%"))
                .ToListAsync(cancellationToken);
        }
    }
}
