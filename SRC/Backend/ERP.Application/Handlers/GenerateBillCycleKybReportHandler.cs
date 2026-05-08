using ClosedXML.Excel;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GenerateBillCycleKybReportCommandHandler
        : IRequestHandler<GenerateBillCycleKybReportCommand, BillCycleKybReportResponse>
    {
        private readonly ERPContext _context;

        public GenerateBillCycleKybReportCommandHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<BillCycleKybReportResponse> Handle(
            GenerateBillCycleKybReportCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                var sql = @"
SELECT
    A.Dwbno AS DwbNo,
    CONVERT(VARCHAR, A.DWB_DATE, 106) AS DocketDate,
    CNOR.CUSTOMER_CODE AS CustomerCode,
    CNOR.CUSTOMER_NAME AS CustomerName,
    CASE 
        WHEN A.PAYMENT_TYPE='BOD' THEN A.DESTINATION
        WHEN A.PAYMENT_TYPE='TBB' THEN A.ORIGIN
    END AS BillingBranch,
    A.Origin,
    A.Destination,
    CONVERT(VARCHAR, A.DELIVERY_TIME, 106) AS DeliveryDate,
    DATEDIFF(DAY, A.DWB_DATE, A.DELIVERY_TIME) AS Days,

    CAST((
        SELECT ROUND(AVG(CAST(DATEDIFF(DAY, DD.DWB_DATE, DD.DELIVERY_TIME) AS FLOAT)),2)
        FROM DWB_DATA DD
        JOIN POD_CODDISPATCH BA ON DD.DWBNO=BA.DOCKETNO AND BA.TYPE='POD'
        WHERE DD.DWB_DATE BETWEEN @fromDate AND @toDate
    ) AS DECIMAL(18,2)) AS Avg,

    CONVERT(VARCHAR, C.CREATEDDATE, 106) AS PodSend,
    CONVERT(VARCHAR, C.MODIFYDATE, 106) AS PodReceive,
    DATEDIFF(DAY, C.CREATEDDATE, C.MODIFYDATE) AS PodDays,

    CAST((
        SELECT ROUND(AVG(CAST(DATEDIFF(DAY, C.CREATEDDATE, C.MODIFYDATE) AS FLOAT)),2)
        FROM DWB_DATA A
        JOIN POD_CODDISPATCH B ON A.DWBNO=B.DOCKETNO AND B.TYPE='POD'
        JOIN POD_CODDISPATCH_HEAD C ON B.REFERENCENO=C.REFERENCENO
        WHERE A.DWB_DATE BETWEEN @fromDate AND @toDate
    ) AS DECIMAL(18,2)) AS PodAvg,

    CONVERT(VARCHAR, D.INVOICEDATE, 106) AS BillDate,
    CONVERT(VARCHAR, E.SUBMISSION_DATE, 106) AS BillSubmit,
    DATEDIFF(DAY, D.INVOICEDATE, E.SUBMISSION_DATE) AS BillDays,

    CAST((
        SELECT ROUND(AVG(CAST(DATEDIFF(DAY, D.INVOICEDATE, E.SUBMISSION_DATE) AS FLOAT)),2)
        FROM DWB_DATA A
        JOIN BILLDETAIL D ON A.DWBNO=D.DWBNO
        JOIN BILLHEADER E ON D.GROUPINVNUMBER=E.GROUPINVNUMBER
        WHERE A.DWB_DATE BETWEEN @fromDate AND @toDate
    ) AS DECIMAL(18,2)) AS BillAvg,

    CONVERT(VARCHAR, F.ADJUSTMENTDATE, 106) AS PaymentReceive,
    DATEDIFF(DAY, A.DWB_DATE, F.ADJUSTMENTDATE) AS TotalDaysTillSubmission,
    DATEDIFF(DAY, E.Submission_Date, F.ADJUSTMENTDATE) AS PaymentDays,

    CAST((
        SELECT ROUND(AVG(CAST(DATEDIFF(DAY, E.Submission_Date, F.ADJUSTMENTDATE) AS FLOAT)),2)
        FROM DWB_DATA A
        JOIN BILLDETAIL D ON A.DWBNO=D.DWBNO
        JOIN BILLHEADER E ON D.GROUPINVNUMBER=E.GROUPINVNUMBER
        JOIN PAYMENTADJUSTMENT F ON E.GROUPINVNUMBER=F.GROUPINVNUMBER
        WHERE A.DWB_DATE BETWEEN @fromDate AND @toDate
    ) AS DECIMAL(18,2)) AS PaymentAvg

FROM DWB_DATA A
JOIN POD_CODDISPATCH B ON A.DWBNO=B.DOCKETNO AND B.TYPE='POD'
JOIN POD_CODDISPATCH_HEAD C ON B.REFERENCENO=C.REFERENCENO
JOIN BILLDETAIL D ON A.DWBNO=D.DWBNO
JOIN BILLHEADER E ON D.GROUPINVNUMBER=E.GROUPINVNUMBER
JOIN PAYMENTADJUSTMENT F ON E.GROUPINVNUMBER=F.GROUPINVNUMBER
JOIN CUSTOMER CNOR ON CNOR.CUSTOMER_CODE=A.SHIPPER_CODE
JOIN BRANCH_MASTER BM ON BM.BRANCH_CODE=A.BILLBRN
WHERE A.DWB_DATE BETWEEN @fromDate AND @toDate
  AND A.PAYMENT_TYPE NOT IN ('PAID','FOD')
";

                if (request.UserBranch != "GGCO")
                {
                    sql += @"
AND BM.NEW_ZONE IN (
    SELECT NEW_ZONE FROM BRANCH_MASTER WHERE BRANCH_CODE = @userBranch
)";
                }
                else
                {
                    sql += " AND BM.NEW_ZONE = @zone";
                }

                var parameters = new List<SqlParameter>
                {
                    new("@fromDate", request.FromDate),
                    new("@toDate", request.ToDate),
                    new("@userBranch", request.UserBranch),
                    new("@zone", request.Zone)
                };

                var data = await _context.Database
                    .SqlQueryRaw<BillCycleKybReportItem>(sql, parameters.ToArray())
                    .ToListAsync(cancellationToken);

                if (!data.Any())
                {
                    return new BillCycleKybReportResponse
                    {
                        NoData = true,
                        Error = "No data found"
                    };
                }

                if (!request.ExportToExcel)
                    return new BillCycleKybReportResponse { Data = data };

                var excel = GenerateExcel(data);
                return new BillCycleKybReportResponse
                {
                    Data = data,
                    ExcelData = excel
                };
            }
            catch (Exception ex)
            {
                return new BillCycleKybReportResponse
                {
                    Error = ex.Message
                };
            }
        }

        private static byte[] GenerateExcel(List<BillCycleKybReportItem> data)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Bill Cycle KYB");

            var headers = new[]
            {
                "DWB No","Docket Date","Customer Code","Customer Name","Billing Branch",
                "Origin","Destination","Delivery Date","Days","Avg",
                "Pod Send","Pod Receive","Pod Days","Pod Avg",
                "Bill Date","Bill Submit","Bill Days","Bill Avg",
                "Payment Receive","Total Days","Payment Days","Payment Avg"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(1, i + 1).Value = headers[i];
                ws.Cell(1, i + 1).Style.Font.Bold = true;
            }

            for (int r = 0; r < data.Count; r++)
            {
                var d = data[r];
                ws.Cell(r + 2, 1).Value = d.DwbNo;
                ws.Cell(r + 2, 2).Value = d.DocketDate;
                ws.Cell(r + 2, 3).Value = d.CustomerCode;
                ws.Cell(r + 2, 4).Value = d.CustomerName;
                ws.Cell(r + 2, 5).Value = d.BillingBranch;
                ws.Cell(r + 2, 6).Value = d.Origin;
                ws.Cell(r + 2, 7).Value = d.Destination;
                ws.Cell(r + 2, 8).Value = d.DeliveryDate;
                ws.Cell(r + 2, 9).Value = d.Days;
                ws.Cell(r + 2, 10).Value = d.Avg;
                ws.Cell(r + 2, 11).Value = d.PodSend;
                ws.Cell(r + 2, 12).Value = d.PodReceive;
                ws.Cell(r + 2, 13).Value = d.PodDays;
                ws.Cell(r + 2, 14).Value = d.PodAvg;
                ws.Cell(r + 2, 15).Value = d.BillDate;
                ws.Cell(r + 2, 16).Value = d.BillSubmit;
                ws.Cell(r + 2, 17).Value = d.BillDays;
                ws.Cell(r + 2, 18).Value = d.BillAvg;
                ws.Cell(r + 2, 19).Value = d.PaymentReceive;
                ws.Cell(r + 2, 20).Value = d.TotalDaysTillSubmission;
                ws.Cell(r + 2, 21).Value = d.PaymentDays;
                ws.Cell(r + 2, 22).Value = d.PaymentAvg;
            }

            ws.ColumnsUsed().AdjustToContents();

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return ms.ToArray();
        }
    }
}
