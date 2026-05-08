using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class GetCcpUnbilledShipmentsQueryHandler : IRequestHandler<GetCcpUnbilledShipmentsQuery, CcpUnbilledShipmentResponseDto>
{
    private readonly ERPContext _context;

    private const string CcpSql = @"
WITH Base AS (
    SELECT
        D.DWBNO,
        ISNULL(D.Total_Charge, 0) AS TotalCharge,
        D.DELIVERY_TIME,
        D.Actual_Dly_Date
    FROM DWB_DATA D WITH (NOLOCK)
    LEFT JOIN BillDetail BD WITH (NOLOCK) ON BD.DWBNO = D.DWBNO
    WHERE ISNULL(D.DELETED, 'N') <> 'Y'
      AND BD.DWBNO IS NULL
      AND (
            ISNULL(D.BillBrn, '') = @BranchCode
         OR ISNULL(D.DELIVERY_BRN, '') = @BranchCode
          )
)
SELECT
    (SELECT COUNT(*) FROM Base) AS TotalCount,
    (SELECT SUM(TotalCharge) FROM Base) AS TotalAmount,
    (SELECT COUNT(*) FROM Base WHERE DELIVERY_TIME IS NOT NULL OR Actual_Dly_Date IS NOT NULL) AS DeliveredCount,
    (SELECT SUM(TotalCharge) FROM Base WHERE DELIVERY_TIME IS NOT NULL OR Actual_Dly_Date IS NOT NULL) AS DeliveredAmount,
    (SELECT COUNT(*) FROM Base WHERE DELIVERY_TIME IS NULL AND Actual_Dly_Date IS NULL) AS UndeliveredCount,
    (SELECT SUM(TotalCharge) FROM Base WHERE DELIVERY_TIME IS NULL AND Actual_Dly_Date IS NULL) AS UndeliveredAmount;
";

    public GetCcpUnbilledShipmentsQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<CcpUnbilledShipmentResponseDto> Handle(GetCcpUnbilledShipmentsQuery request, CancellationToken cancellationToken)
    {
        var branchCode = request.EmpCode?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(branchCode))
        {
            return new CcpUnbilledShipmentResponseDto();
        }

        var branchParam = new SqlParameter("@BranchCode", branchCode);

        var results = await _context.Database
            .SqlQueryRaw<CcpSqlResult>(CcpSql, branchParam)
            .ToListAsync(cancellationToken);

        var result = results.FirstOrDefault();

        var asOfDate = DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);

        string totalMsg = result?.TotalCount > 0
            ? $"Total Un-Billed {result!.TotalCount:N0} (As on {asOfDate}) and the Amount is Rs.{(result.TotalAmount ?? 0):N2}"
            : string.Empty;

        string deliveredMsg = result?.DeliveredCount > 0
            ? $"Total Delivered Un-Billed {result!.DeliveredCount:N0} (As on {asOfDate}) and the Amount is Rs.{(result.DeliveredAmount ?? 0):N2}"
            : string.Empty;

        string undeliveredMsg = result?.UndeliveredCount > 0
            ? $"Total Undelivered Un-Billed {result!.UndeliveredCount:N0} (As on {asOfDate}) and the Amount is Rs.{(result.UndeliveredAmount ?? 0):N2}"
            : string.Empty;

        return new CcpUnbilledShipmentResponseDto
        {
            ResultSetA = string.IsNullOrEmpty(totalMsg) ? null : new CcpUnbilledShipmentMessageDto { Message = totalMsg },
            ResultSetB = string.IsNullOrEmpty(deliveredMsg) ? null : new CcpUnbilledShipmentMessageDto { Message = deliveredMsg },
            ResultSetC = string.IsNullOrEmpty(undeliveredMsg) ? null : new CcpUnbilledShipmentMessageDto { Message = undeliveredMsg }
        };
    }

    private sealed class CcpSqlResult
    {
        public int TotalCount { get; set; }

        public decimal? TotalAmount { get; set; }

        public int DeliveredCount { get; set; }

        public decimal? DeliveredAmount { get; set; }

        public int UndeliveredCount { get; set; }

        public decimal? UndeliveredAmount { get; set; }
    }
}

