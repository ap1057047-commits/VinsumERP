using ClosedXML.Excel;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Application.Commands;
using Microsoft.Extensions.Configuration;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GeneratePendingDrsCommandHandler : IRequestHandler<GeneratePendingDrsCommand, PendingDrsResponse>
    {
        private readonly ERPContext _context;
        private readonly IConfiguration _configuration;

        public GeneratePendingDrsCommandHandler(ERPContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<PendingDrsResponse> Handle(GeneratePendingDrsCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var sql = @"
                    SELECT 
                        x.NEW_ZONE AS Zone,
                        b.frombrn AS DrsBrn,
                        CONVERT(VARCHAR, b.mnfhdrid) AS DrsNo,
                        b.lorryid AS VehNo,
                        a.origin AS BkgStn,
                        CONVERT(VARCHAR, a.dwbno) AS DktNo,
                        CONVERT(varchar(11), a.dwb_date, 106) AS DktDt,
                        CONVERT(varchar(11), a.delivery_time, 106) AS DlyDt,
                        CONVERT(varchar(11), b.manifestdate, 106) AS DrsDt,
                        b.MODE AS Mode,
                        a.payment_type AS Basis,
                        (SELECT customer_name FROM customer WHERE CUSTOMER_CODE = a.shipper_code) AS Consigner,
                        (SELECT customer_name FROM customer WHERE CUSTOMER_CODE = a.consignee_code) AS Consignee
                    FROM dwb_data a WITH (NOLOCK)
                    JOIN Tblmnfdetail c WITH (NOLOCK) ON (a.dwbno = c.dwbno)
                    JOIN mnfheader b WITH (NOLOCK) ON (c.mnfhdrid = b.mnfhdrid)
                    JOIN branch_master x WITH (NOLOCK) ON (b.frombrn = x.branch_code)
                    WHERE b.ack_ind != 'Y'
                        AND CAST(b.manifestdate AS date) BETWEEN {0} AND CAST(DATEADD(day, -1, GETDATE()) AS date)
                        AND b.manifesttype = 'DC'
                    ORDER BY 1, 2, 3";

                var data = await _context.Database
                    .SqlQueryRaw<PendingDrsItem>(sql, request.FromDate.Date)
                    .ToListAsync(cancellationToken);

                if (!data.Any())
                {
                    return new PendingDrsResponse 
                    { 
                        NoData = true, 
                        Error = "Validation : No Data Found To Export !" 
                    };
                }

                // Generate Excel
                var excelData = GenerateExcel(data);
                return new PendingDrsResponse 
                { 
                    Data = data, 
                    ExcelData = excelData 
                };
            }
            catch (Exception ex)
            {
                return new PendingDrsResponse 
                { 
                    Error = ex.Message.Replace("'", "").Replace("\"", "'").Replace("\r", "\\r").Replace("\n", "\\n") 
                };
            }
        }

        private static byte[] GenerateExcel(List<PendingDrsItem> data)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("DRS Pending Report");

            // Add headers
            var headers = new[]
            {
                "ZONE", "DRS_BRN", "DRS_No", "VehNo", "BKG_STN", "DKT_No",
                "DKT_DT", "DLY_DT", "DRS_DT", "MODE", "BASIS", "Consigner", "Consignee"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cell(1, i + 1).Value = headers[i];
                worksheet.Cell(1, i + 1).Style.Font.Bold = true;
            }

            // Add data
            for (int row = 0; row < data.Count; row++)
            {
                var item = data[row];
                worksheet.Cell(row + 2, 1).Value = item.Zone;
                worksheet.Cell(row + 2, 2).Value = item.DrsBrn;
                worksheet.Cell(row + 2, 3).Value = item.DrsNo;
                worksheet.Cell(row + 2, 4).Value = item.VehNo ?? "";
                worksheet.Cell(row + 2, 5).Value = item.BkgStn;
                worksheet.Cell(row + 2, 6).Value = item.DktNo;
                worksheet.Cell(row + 2, 7).Value = item.DktDt;
                worksheet.Cell(row + 2, 8).Value = item.DlyDt ?? "";
                worksheet.Cell(row + 2, 9).Value = item.DrsDt;
                worksheet.Cell(row + 2, 10).Value = item.Mode ?? "";
                worksheet.Cell(row + 2, 11).Value = item.Basis ?? "";
                worksheet.Cell(row + 2, 12).Value = item.Consigner ?? "";
                worksheet.Cell(row + 2, 13).Value = item.Consignee ?? "";
            }

            // Auto-fit columns
            worksheet.ColumnsUsed().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}