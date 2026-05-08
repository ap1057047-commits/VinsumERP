using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class GetBillingDashboardSummaryQueryHandler : IRequestHandler<GetBillingDashboardSummaryQuery, BillingDashboardSummaryDto>
{
    private readonly ERPContext _context;

    private const string SummarySql = @"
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
)
SELECT
    (SELECT COUNT(*) FROM Base) AS TotalCount,
    (SELECT SUM(TotalCharge) FROM Base) AS TotalAmount,
    (SELECT COUNT(*) FROM Base WHERE DELIVERY_TIME IS NULL AND Actual_Dly_Date IS NULL) AS UndeliveredCount,
    (SELECT SUM(TotalCharge) FROM Base WHERE DELIVERY_TIME IS NULL AND Actual_Dly_Date IS NULL) AS UndeliveredAmount,
    (SELECT COUNT(*) FROM Base WHERE DELIVERY_TIME IS NOT NULL OR Actual_Dly_Date IS NOT NULL) AS DeliveredCount,
    (SELECT SUM(TotalCharge) FROM Base WHERE DELIVERY_TIME IS NOT NULL OR Actual_Dly_Date IS NOT NULL) AS DeliveredAmount;
";

    public GetBillingDashboardSummaryQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<BillingDashboardSummaryDto> Handle(GetBillingDashboardSummaryQuery request, CancellationToken cancellationToken)
    {
        var results = await _context.Database
            .SqlQueryRaw<SummarySqlResult>(SummarySql)
            .ToListAsync(cancellationToken);

        var result = results.FirstOrDefault();

        var asOfDate = System.DateTime.Now.ToString("dd-MMM-yyyy");

        return new BillingDashboardSummaryDto
        {
            TotalUnbilled = new BillingDashboardMetricDto
            {
                Count = result?.TotalCount ?? 0,
                Amount = result?.TotalAmount ?? 0,
                AsOfDate = asOfDate
            },
            UndeliveredUnbilled = new BillingDashboardMetricDto
            {
                Count = result?.UndeliveredCount ?? 0,
                Amount = result?.UndeliveredAmount ?? 0,
                AsOfDate = asOfDate
            },
            DeliveredUnbilled = new BillingDashboardMetricDto
            {
                Count = result?.DeliveredCount ?? 0,
                Amount = result?.DeliveredAmount ?? 0,
                AsOfDate = asOfDate
            }
        };
    }

    private sealed class SummarySqlResult
    {
        public int TotalCount { get; set; }

        public decimal? TotalAmount { get; set; }

        public int UndeliveredCount { get; set; }

        public decimal? UndeliveredAmount { get; set; }

        public int DeliveredCount { get; set; }

        public decimal? DeliveredAmount { get; set; }
    }
}

