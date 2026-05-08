using ClosedXML.Excel;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using Microsoft.Data.SqlClient;

namespace ERP.Application.Handlers
{
    public class GenerateAwbDocketReportCommandHandler : IRequestHandler<GenerateAwbDocketReportCommand, AwbDocketReportResponse>
    {
        private readonly ERPContext _context;

        public GenerateAwbDocketReportCommandHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<AwbDocketReportResponse> Handle(GenerateAwbDocketReportCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var sql = $@"SELECT
                                CAST(tmd.MnfHdrId AS varchar(50)) AS ChallanNo,
                                CONVERT(varchar(11), mnf.ManifestDate, 106) AS [Date],
                                mnf.Mode AS [Mode],
                                mnf.ManifestType AS [Type],
                                CAST(mnf.refno AS varchar(50)) AS TcsNo,
                                BM.NEW_ZONE AS Zone,
                                CAST(mnf.FromBrn AS varchar(20)) AS Origin,
                                CAST(mnf.ToBrn AS varchar(20)) AS Dest,
                                CAST(mnf.AWBno AS varchar(50)) AS AwbNo,
                                CAST(mnf.Flight_Train_No AS varchar(50)) AS FlightNo,
                                mnf.remarks AS Remark,
                                CASE WHEN mnf.ack_ind = 'Y' THEN 'Received' ELSE 'Intransit' END AS Status,
                                CAST(tmd.Dwbno AS varchar(50)) AS DwbNo,
                                CAST(tmd.FromBranch AS varchar(20)) AS DktOrigin,
                                CAST(tmd.ToBrn AS varchar(20)) AS DktDest,
                                tmd.weight AS Weight,
                                tmd.pcs AS Pkg,
                                (
                                    SELECT SUM(did.ItemQty)
                                    FROM DWBItemDetails did
                                    WHERE tmd.dwbno = did.dwbno
                                    GROUP BY did.dwbno
                                ) AS Qty,
                                cc.CUSTOMER_NAME AS ShipperName,
                                cc1.CUSTOMER_NAME AS ConsigneeName,
                                cc2.CUSTOMER_NAME AS BillCustName
                            from Tblmnfdetail tmd join MnfHeader mnf on (tmd.MnfHdrId = mnf.MnfHdrId)
                            left join DWB_DATA dd on (tmd.Dwbno=dd.DWBNO)
                            JOIN BRANCH_MASTER BM ON (DD.ORIGIN=BM.BRANCH_CODE)
                            join Customer cc on (dd.SHIPPER_CODE=cc.CUSTOMER_CODE)
                            join Customer cc1 on (dd.CONSIGNEE_CODE=cc1.CUSTOMER_CODE)
                            join Customer cc2 on (dd.BILL_CUSTOMER_CODE=cc2.CUSTOMER_CODE)
                            where mnf.Mode='AIR' and mnf.ManifestType='rc' and mnf.ManifestDate between '{request.FromDate.Date}' and '{request.ToDate.Date}'";


                if (!string.IsNullOrWhiteSpace(request.Branch) && request.Branch != "ALL")
                {
                    sql += $@" AND mnf.FromBrn = '{request.Branch}'";
                }

                sql += " ORDER BY tmd.MnfHdrId DESC";

                var data = await _context.Database.SqlQueryRaw<AwbDocketReportItem>(sql).ToListAsync(cancellationToken);

                if (!request.ExportToExcel)
                {
                    return new AwbDocketReportResponse { Data = data };
                }

                if (!data.Any())
                {
                    return new AwbDocketReportResponse { NoData = true, Error = "Error : No data found !" };
                }

                var excel = GenerateExcel(data);
                return new AwbDocketReportResponse { Data = data, ExcelData = excel };
            }
            catch (Exception ex)
            {
                return new AwbDocketReportResponse { Error = ex.Message };
            }
        }

        private static byte[] GenerateExcel(List<AwbDocketReportItem> data)
        {
            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("AWB Docket Report");

            var headers = new[] { "Challan No", "Date", "Mode", "Type", "TCS No", "Zone", "Origin", "Dest", "AWB No", "Flight No", "Remark", "Status", "DWB No", "Dkt Origin", "Dkt Dest", "Weight", "Pkgs", "Qty", "Shipper Name", "Consignee Name", "Bill Cust Name" };

            for (int i = 0; i < headers.Length; i++)
            {
                sheet.Cell(1, i + 1).Value = headers[i];
                sheet.Cell(1, i + 1).Style.Font.Bold = true;
            }

            for (int r = 0; r < data.Count; r++)
            {
                var row = data[r];
                sheet.Cell(r + 2, 1).Value = row.ChallanNo;
                sheet.Cell(r + 2, 2).Value = row.Date;
                sheet.Cell(r + 2, 3).Value = row.Mode;
                sheet.Cell(r + 2, 4).Value = row.Type;
                sheet.Cell(r + 2, 5).Value = row.TcsNo;
                sheet.Cell(r + 2, 6).Value = row.Zone;
                sheet.Cell(r + 2, 7).Value = row.Origin;
                sheet.Cell(r + 2, 8).Value = row.Dest;
                sheet.Cell(r + 2, 9).Value = row.AwbNo;
                sheet.Cell(r + 2, 10).Value = row.FlightNo;
                sheet.Cell(r + 2, 11).Value = row.Remark;
                sheet.Cell(r + 2, 12).Value = row.Status;
                sheet.Cell(r + 2, 13).Value = row.DwbNo;
                sheet.Cell(r + 2, 14).Value = row.DktOrigin;
                sheet.Cell(r + 2, 15).Value = row.DktDest;
                sheet.Cell(r + 2, 16).Value = row.Weight;
                sheet.Cell(r + 2, 17).Value = row.Pkg;
                sheet.Cell(r + 2, 18).Value = row.Qty;
                sheet.Cell(r + 2, 19).Value = row.ShipperName;
                sheet.Cell(r + 2, 20).Value = row.ConsigneeName;
                sheet.Cell(r + 2, 21).Value = row.BillCustName;
            }

            sheet.ColumnsUsed().AdjustToContents();

            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }
    }
}
