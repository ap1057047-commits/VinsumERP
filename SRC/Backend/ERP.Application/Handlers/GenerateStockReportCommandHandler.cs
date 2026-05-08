using ClosedXML.Excel;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Application.Commands;
using Microsoft.Extensions.Configuration;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GenerateStockReportCommandHandler : IRequestHandler<GenerateStockReportCommand, StockReportResponse>
    {
        private readonly ERPContext _context;
        private readonly IConfiguration _configuration;

        public GenerateStockReportCommandHandler(ERPContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

     public async Task<StockReportResponse> Handle(GenerateStockReportCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Validate and sanitize inputs
                request.Page = Math.Max(1, request.Page);
                request.PageSize = Math.Min(500, Math.Max(1, request.PageSize));

                // Build WHERE clause
                var whereClauses = new List<string> { "mh.ack_ind='N'", "dd.DELIVERY_TIME is null" };
                var parameters = new List<object>();
                var paramIndex = 0;

                if (!string.IsNullOrEmpty(request.FromBranch))
                {
                    whereClauses.Add($"mh.FromBrn = {paramIndex}");
                    parameters.Add(request.FromBranch);
                    paramIndex++;
                }

                if (request.ToBranches.Any())
                {
                    var placeholders = string.Join(",", request.ToBranches.Select((_, i) => $"{paramIndex + i}"));
                    whereClauses.Add($"DD.DESTINATION IN ({placeholders})");
                    parameters.AddRange(request.ToBranches);
                    paramIndex += request.ToBranches.Count;
                }

                if (!string.IsNullOrEmpty(request.Mode))
                {
                    whereClauses.Add($"dd.PRODUCT_CODE = {paramIndex}");
                    parameters.Add(request.Mode);
                    paramIndex++;
                }

                var whereClause = "WHERE " + string.Join(" AND ", whereClauses);

                var baseSql = @"
                    SELECT 
                        dd.Dwbno,
                        CONVERT(varchar, dd.DWB_DATE, 106) AS BookingDate,
                        BM.NEW_ZONE AS Zone,
                        dd.Origin,
                        dd.Destination,
                        dd.SHIPPER_CODE AS CNorCode,
                        (SELECT customer_name FROM Customer WHERE CUSTOMER_CODE = dd.SHIPPER_CODE) AS CNorName,
                        dd.CONSIGNEE_CODE AS CNeeCode,
                        (SELECT customer_name FROM Customer WHERE CUSTOMER_CODE = dd.CONSIGNEE_CODE) AS CNeeName,
                        dd.PAYMENT_TYPE AS BookingBasis,
                        dd.PRODUCT_CODE AS Mode,
                        dd.ACTUALWEIGHT AS ActWt,
                        dd.TOTAL_PCS AS TotalPkgs,
                        (SELECT SUM(ItemQty) FROM DWBItemDetails did WHERE did.Dwbno = dd.dwbno) AS TotalQty,
                        CONVERT(varchar, tmd.MnfHdrId) AS ChallanNo,
                        CASE 
                            WHEN mh.ManifestType='DC' THEN 'Delivery'
                            WHEN mh.ManifestType='PC' THEN 'Pickup'
                            WHEN mh.ManifestType='LC' THEN 'Local'
                            WHEN mh.ManifestType='RC' THEN 'Route'
                            WHEN mh.ManifestType='SC' THEN 'Supplementary'
                        END AS ClnType,
                        ClnOrgZone.NEW_ZONE AS ClnOrgZone,
                        ClnDestZone.NEW_ZONE AS ClnDestZone,
                        FORMAT(mh.ManifestDate, 'dd-MM-yyyy HH:mm') AS ChallanDate,
                        mh.FromBrn AS ChllanOrigin,
                        mh.ToBrn AS ChallanDestination,
                        mh.RefNo AS TCSNo,
                        ISNULL(mh.LorryId, mh.Flight_Train_No) AS VehlNo,
                        CASE WHEN MH.ManifestType='DC' THEN '' ELSE 'Intransit' END AS Status,
                        DATEDIFF(dd, mh.ManifestDate, GETDATE()) AS IntransitDays,
                        CASE 
                            WHEN EXISTS (SELECT * FROM BillDetail bd WHERE bd.Invoice_Type != 'C' AND bd.DWBNO = dd.DWBNO) 
                            THEN 'Billed' 
                            ELSE 'Unbilled' 
                        END AS BillStatus
                    FROM DWB_DATA dd WITH (NOLOCK)
                    JOIN BRANCH_MASTER BM WITH (NOLOCK) ON (DD.ORIGIN = BM.BRANCH_CODE)
                    JOIN Tblmnfdetail tmd WITH (NOLOCK) ON (dd.DWBNO = tmd.dwbno)
                    JOIN MnfHeader mh WITH (NOLOCK) ON (mh.MnfHdrId = tmd.MnfHdrId)
                    JOIN branch_master ClnOrgZone WITH (NOLOCK) ON (mh.FromBrn = ClnOrgZone.Branch_code)
                    JOIN branch_master ClnDestZone WITH (NOLOCK) ON (mh.ToBrn = ClnDestZone.Branch_code)";

                var orderClause = "ORDER BY DATEDIFF(dd, mh.ManifestDate, GETDATE()) DESC, dd.Origin, dd.Destination";

                if (request.Export)
                {
                    // Export all data
                    var exportSql = $"{baseSql} {whereClause} {orderClause}";
                    var exportData = await _context.Database
                        .SqlQueryRaw<StockReportItem>(exportSql, parameters.ToArray())
                        .ToListAsync(cancellationToken);

                    var excelData = GenerateExcel(exportData);
                    return new StockReportResponse
                    {
                        ExcelData = excelData,
                        Total = exportData.Count,
                        Rows = exportData
                    };
                }

                // Get total count
                var countSql = $"SELECT COUNT(*) AS Value FROM ({baseSql} {whereClause}) AS Q";
                var totalResult = await _context.Database
                    .SqlQueryRaw<int>(countSql, parameters.ToArray())
                    .FirstOrDefaultAsync(cancellationToken);

                // Get paged data
                var offset = (request.Page - 1) * request.PageSize;
                var pagedSql = $@"
                    WITH Q AS ({baseSql} {whereClause})
                    SELECT * FROM Q 
                    {orderClause}
                    OFFSET {paramIndex} ROWS 
                    FETCH NEXT {paramIndex + 1} ROWS ONLY";

                parameters.Add(offset);
                parameters.Add(request.PageSize);

                var pagedData = await _context.Database
                    .SqlQueryRaw<StockReportItem>(pagedSql, parameters.ToArray())
                    .ToListAsync(cancellationToken);

                return new StockReportResponse
                {
                    Page = request.Page,
                    PageSize = request.PageSize,
                    Total = totalResult,
                    Rows = pagedData
                };
            }
            catch (Exception ex)
            {
                return new StockReportResponse
                {
                    Error = ex.Message
                };
            }
        }



       private static byte[] GenerateExcel(List<StockReportItem> data)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Intransit");

            // Add headers
            var headers = new[]
            {
                "Dwbno", "BookingDate", "Zone", "Origin", "Destination", "CNorCode", "CNorName",
                "CNeeCode", "CNeeName", "BookingBasis", "Mode", "ActWt", "TotalPkgs", "TotalQty",
                "ChallanNo", "ClnType", "ClnOrgZone", "ClnDestZone", "ChallanDate", "ChllanOrigin",
                "ChallanDestination", "TCSNo", "VehlNo", "Status", "IntransitDays", "BillStatus"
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
                worksheet.Cell(row + 2, 1).Value = item.Dwbno;
                worksheet.Cell(row + 2, 2).Value = item.BookingDate;
                worksheet.Cell(row + 2, 3).Value = item.Zone;
                worksheet.Cell(row + 2, 4).Value = item.Origin;
                worksheet.Cell(row + 2, 5).Value = item.Destination;
                worksheet.Cell(row + 2, 6).Value = item.CNorCode;
                worksheet.Cell(row + 2, 7).Value = item.CNorName ?? "";
                worksheet.Cell(row + 2, 8).Value = item.CNeeCode;
                worksheet.Cell(row + 2, 9).Value = item.CNeeName ?? "";
                worksheet.Cell(row + 2, 10).Value = item.BookingBasis;
                worksheet.Cell(row + 2, 11).Value = item.Mode;
                worksheet.Cell(row + 2, 12).Value = item.ActWt;
                worksheet.Cell(row + 2, 13).Value = item.TotalPkgs;
                worksheet.Cell(row + 2, 14).Value = item.TotalQty ?? 0;
                worksheet.Cell(row + 2, 15).Value = item.ChallanNo;
                worksheet.Cell(row + 2, 16).Value = item.ClnType;
                worksheet.Cell(row + 2, 17).Value = item.ClnOrgZone;
                worksheet.Cell(row + 2, 18).Value = item.ClnDestZone;
                worksheet.Cell(row + 2, 19).Value = item.ChallanDate;
                worksheet.Cell(row + 2, 20).Value = item.ChllanOrigin;
                worksheet.Cell(row + 2, 21).Value = item.ChallanDestination;
                worksheet.Cell(row + 2, 22).Value = item.TCSNo ?? "";
                worksheet.Cell(row + 2, 23).Value = item.VehlNo ?? "";
                worksheet.Cell(row + 2, 24).Value = item.Status;
                worksheet.Cell(row + 2, 25).Value = item.IntransitDays;
                worksheet.Cell(row + 2, 26).Value = item.BillStatus;
            }

            // Auto-fit columns
            worksheet.ColumnsUsed().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}