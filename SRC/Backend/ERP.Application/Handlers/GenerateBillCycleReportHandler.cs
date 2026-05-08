using ClosedXML.Excel;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GenerateBillCycleReportCommandHandler
        : IRequestHandler<GenerateBillCycleReportCommand, BillCycleReportResponse>
    {
        private readonly ERPContext _context;

        public GenerateBillCycleReportCommandHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<BillCycleReportResponse> Handle(
            GenerateBillCycleReportCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                var sql = @"EXEC Sp_Billcycle_EF @fromDate, @toDate";

                var parameters = new[]
                {
                    new SqlParameter("@fromDate", request.FromDate),
                    new SqlParameter("@toDate", request.ToDate)
                };

                var data = await _context.Database
                    .SqlQueryRaw<BillCycleReportItem>(sql, parameters)
                    .ToListAsync(cancellationToken);

                if (!data.Any())
                {
                    return new BillCycleReportResponse
                    {
                        NoData = true,
                        Error = "No data found"
                    };
                }

                if (!request.ExportToExcel)
                {
                    return new BillCycleReportResponse { Data = data };
                }

                var excel = GenerateExcel(data);
                return new BillCycleReportResponse
                {
                    Data = data,
                    ExcelData = excel
                };
            }
            catch (Exception ex)
            {
                return new BillCycleReportResponse
                {
                    Error = ex.Message
                };
            }
        }

        private static byte[] GenerateExcel(List<BillCycleReportItem> data)
        {
            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("Bill Cycle Report");

            var headers = new[]
            {
                "DWB No","Docket Date","Delivery Date","Days","Avg",
                "Pod Send","Pod Receive","Pod Days","Pod Avg",
                "Bill Dispatch","Bill Submit","Bill Days","Bill Avg",
                "Payment Receive","Total Days Till Submission",
                "Payment Days","Payment Avg"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                sheet.Cell(1, i + 1).Value = headers[i];
                sheet.Cell(1, i + 1).Style.Font.Bold = true;
            }

            for (int r = 0; r < data.Count; r++)
            {
                var d = data[r];
                sheet.Cell(r + 2, 1).Value = d.DwbNo;
                sheet.Cell(r + 2, 2).Value = d.DocketDate;
                sheet.Cell(r + 2, 3).Value = d.DeliveryDate;
                sheet.Cell(r + 2, 4).Value = d.DeliveryDays;
                sheet.Cell(r + 2, 5).Value = d.DeliveryAvg;

                sheet.Cell(r + 2, 6).Value = d.PodSendDate;
                sheet.Cell(r + 2, 7).Value = d.PodReceiveDate;
                sheet.Cell(r + 2, 8).Value = d.PodDays;
                sheet.Cell(r + 2, 9).Value = d.PodAvg;

                sheet.Cell(r + 2, 10).Value = d.BillDate;
                sheet.Cell(r + 2, 11).Value = d.BillSubmitDate;
                sheet.Cell(r + 2, 12).Value = d.BillDays;
                sheet.Cell(r + 2, 13).Value = d.BillAvg;

                sheet.Cell(r + 2, 14).Value = d.PaymentReceiveDate;
                sheet.Cell(r + 2, 15).Value = d.TotalDaysTillSubmission;
                sheet.Cell(r + 2, 16).Value = d.PaymentDays;
                sheet.Cell(r + 2, 17).Value = d.PaymentAvg;
            }

            sheet.ColumnsUsed().AdjustToContents();

            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }
    }
}
