using ClosedXML.Excel;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Application.Commands;
using Microsoft.Extensions.Configuration;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GenerateBookingReportCommandHandler : IRequestHandler<GenerateBookingReportCommand, BookingReportResponse>
    {
        private readonly ERPContext _context;
        private readonly IConfiguration _configuration;

        public GenerateBookingReportCommandHandler(ERPContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<BookingReportResponse> Handle(GenerateBookingReportCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Build dynamic WHERE clause
                var whereClauses = new List<string> { "CAST(DD.CREATE_DATE AS DATE) BETWEEN {0} AND {1}" };
                var parameters = new List<object> { request.FromDate.Date, request.ToDate.Date };
                var paramIndex = 2;

                // Add zone filter
                if (request.Zones.Any())
                {
                    var zonePlaceholders = string.Join(",", request.Zones.Select((_, i) => $"{paramIndex + i}"));
                    whereClauses.Add($"DD.ORGZONE IN ({zonePlaceholders})");
                    parameters.AddRange(request.Zones);
                    paramIndex += request.Zones.Count;
                }

                // Add customer/branch filters
                if (request.FilterType == BookingFilterType.SHIPPER_CODE || request.FilterType == BookingFilterType.CONSIGNEE_CODE)
                {
                    var code = ParseCustomerCodeFromLabel(request.Customer);
                    if (string.IsNullOrEmpty(code))
                        return new BookingReportResponse { Error = "Validation: Select Customer!" };

                    var fieldName = request.FilterType == BookingFilterType.SHIPPER_CODE ? "CNOR_CODE" : "CNEE_CODE";
                    whereClauses.Add($"DD.{fieldName} = {paramIndex}");
                    parameters.Add(code);
                    paramIndex++;
                }
                else if (request.FilterType == BookingFilterType.Origin)
                {
                    if (!request.Branches.Any())
                        return new BookingReportResponse { Error = "Validation: Select Branch!" };

                    var branchCodes = request.Branches.Select(b => b.Split(" - ")[0]).ToList();
                    var branchPlaceholders = string.Join(",", branchCodes.Select((_, i) => $"{paramIndex + i}"));
                    whereClauses.Add($"DD.ORIGIN IN ({branchPlaceholders})");
                    parameters.AddRange(branchCodes);
                    paramIndex += branchCodes.Count;
                }
                else if (request.FilterType == BookingFilterType.DESTINATION)
                {
                    if (!request.Branches.Any())
                        return new BookingReportResponse { Error = "Validation: Select Branch!" };

                    var branchCodes = request.Branches.Select(b => b.Split(" - ")[0]).ToList();
                    var branchPlaceholders = string.Join(",", branchCodes.Select((_, i) => $"{paramIndex + i}"));
                    whereClauses.Add($"DD.DESTINATION IN ({branchPlaceholders})");
                    parameters.AddRange(branchCodes);
                    paramIndex += branchCodes.Count;
                }
                else if (request.FilterType == BookingFilterType.PRODUCT_CODE)
                {
                    if (string.IsNullOrEmpty(request.SubType) || request.SubType == "ALL")
                        return new BookingReportResponse { Error = "Validation: Select Mode!" };

                    whereClauses.Add($"DD.MODE = {paramIndex}");
                    parameters.Add(request.SubType);
                    paramIndex++;

                    if (request.UserType != BookingUserType.CRPRT && !string.IsNullOrEmpty(request.UserBranch))
                    {
                        whereClauses.Add($"DD.ORIGIN = {paramIndex}");
                        parameters.Add(request.UserBranch);
                        paramIndex++;
                    }
                }
                else if (request.FilterType == BookingFilterType.PAYMENT_TYPE)
                {
                    if (string.IsNullOrEmpty(request.SubType) || request.SubType == "ALL")
                        return new BookingReportResponse { Error = "Validation: Select Basis!" };

                    whereClauses.Add($"DD.BASIS = {paramIndex}");
                    parameters.Add(request.SubType);
                    paramIndex++;

                    if (request.UserType != BookingUserType.CRPRT && !string.IsNullOrEmpty(request.UserBranch))
                    {
                        whereClauses.Add($"DD.ORIGIN = {paramIndex}");
                        parameters.Add(request.UserBranch);
                        paramIndex++;
                    }
                }

                var whereClause = string.Join(" AND ", whereClauses);

                var sql = $@"
;WITH DD AS (
  SELECT
    DWB.DWBNO,
    DWB.DWB_DATE,
    DWB.CREATE_DATE,
    DWB.ORIGIN,
    ORGNZN.NEW_ZONE AS ORGZONE,
    DWB.DESTINATION,
    DESTZN.NEW_ZONE AS DESTZONE,
    DWB.PAYMENT_TYPE AS BASIS,
    DWB.PRODUCT_CODE AS MODE,
    DWB.TOTAL_PCS AS PKGS,
    DWB.ACTUALWEIGHT,
    DWB.CHARGABLE_WEIGHT,
    CNOR.CUSTOMER_CODE AS CNOR_CODE,
    CNOR.CUSTOMER_NAME AS CNOR_NAME,
    CNEE.CUSTOMER_CODE AS CNEE_CODE,
    CNEE.CUSTOMER_NAME AS CNEE_NAME,
    BSC.CUSTOMER_CODE AS BILLING_CODE,
    BSC.CUSTOMER_NAME AS BILL_CUSTOMER_NAME,
    CORP.CORP_CUST_CODE,
    CORP.CORP_CUST_NAME,
    DWB.DELIVERY_BRN,
    DLYZN.NEW_ZONE AS Delivery_Zone,
    DWB.DELIVERY_TIME,
    ISNULL(BD.GROUPINVNUMBER,'') AS BILLNO,
    DWB.P_SERVICE,
    DWB.P_SERVICE_TYPE,
    DWB.CFT_WEIGHT
  FROM DWB_DATA DWB WITH (NOLOCK)
  JOIN CUSTOMER CNOR WITH (NOLOCK) ON DWB.SHIPPER_CODE=CNOR.CUSTOMER_CODE
  JOIN CUSTOMER CNEE WITH (NOLOCK) ON DWB.CONSIGNEE_CODE=CNEE.CUSTOMER_CODE
  JOIN CUSTOMER BSC WITH (NOLOCK) ON DWB.BILL_CUSTOMER_CODE=BSC.CUSTOMER_CODE
  JOIN BRANCH_MASTER ORGNZN WITH (NOLOCK) ON DWB.ORIGIN=ORGNZN.BRANCH_CODE
  JOIN BRANCH_MASTER DESTZN WITH (NOLOCK) ON DWB.DESTINATION=DESTZN.BRANCH_CODE
  JOIN BRANCH_MASTER DLYZN WITH (NOLOCK) ON DWB.DELIVERY_BRN=DLYZN.BRANCH_CODE
  LEFT JOIN CORP_CUSTOMER_MAST CORP WITH (NOLOCK) ON CORP.CUSTOMER_CODE=CNEE.CUSTOMER_CODE
  LEFT JOIN BILLDETAIL BD WITH (NOLOCK) ON DWB.DWBNO=BD.DWBNO AND BD.INVOICE_TYPE='R'
),
VHL AS (
  SELECT B.DWBNO, ISNULL(A.LORRYID, A.FLIGHT_TRAIN_NO) AS VHL
  FROM MNFHEADER A WITH (NOLOCK)
  JOIN TBLMNFDETAIL B WITH (NOLOCK) ON A.MNFHDRID=B.MNFHDRID
  JOIN TBLMNFDETAIL C WITH (NOLOCK) ON B.DWBNO=C.DWBNO
  WHERE A.MANIFESTTYPE='DC'
  GROUP BY B.DWBNO, A.LORRYID, A.FLIGHT_TRAIN_NO, B.MNFHDRID
  HAVING B.MNFHDRID=MAX(C.MNFHDRID)
),
POD AS (
  SELECT A.DOCKETNO, A.REFERENCENO, CONVERT(VARCHAR, B.CREATEDDATE, 106) AS CREATE_DATE
  FROM POD_CODDISPATCH A WITH (NOLOCK)
  LEFT JOIN POD_CODDISPATCH_HEAD B WITH (NOLOCK) ON A.REFERENCENO=B.REFERENCENO
  JOIN POD_CODDISPATCH C WITH (NOLOCK) ON A.DOCKETNO=C.DOCKETNO
  WHERE A.TYPE='POD'
  GROUP BY A.DOCKETNO, A.REFERENCENO, B.CREATEDDATE
  HAVING A.REFERENCENO=MAX(C.REFERENCENO)
),
PODREC AS (
  SELECT A.DOCKETNO, B.DISPATCHTO, CONVERT(VARCHAR, B.MODIFYDATE, 106) AS MODIFYDATE
  FROM POD_CODDISPATCH A WITH (NOLOCK)
  LEFT JOIN POD_CODDISPATCH_HEAD B WITH (NOLOCK) ON A.REFERENCENO=B.REFERENCENO
  JOIN POD_CODDISPATCH C WITH (NOLOCK) ON A.DOCKETNO=C.DOCKETNO
  WHERE A.TYPE='POD' AND B.MODIFYBY IS NOT NULL
  GROUP BY A.DOCKETNO, B.DISPATCHTO, B.MODIFYDATE, A.REFERENCENO
  HAVING A.REFERENCENO=MAX(C.REFERENCENO)
),
DRS AS (
  SELECT DTL.DWBNO, HDR.MNFHDRID, HDR.Entry_On, HDR.ack_date, HDR.LORRYID, TCS.TCS_NO,
         CAST(TCS.DATE AS DATE) AS TCS_DATE, ISNULL(TCS.lorry_hire, TCS.Total) AS TCS_AMT
  FROM MNFHEADER HDR WITH (NOLOCK)
  JOIN TBLMNFDETAIL DTL WITH (NOLOCK) ON HDR.MNFHDRID=DTL.MNFHDRID
  JOIN TBLMNFDETAIL DTL1 WITH (NOLOCK) ON DTL.DWBNO=DTL1.DWBNO
  JOIN MNFHEADER HDR1 WITH (NOLOCK) ON HDR1.MNFHDRID=DTL1.MNFHDRID AND HDR1.MANIFESTTYPE='DC' AND HDR1.MODE='ROAD'
  LEFT JOIN TCS_ENTRY TCS WITH (NOLOCK) ON HDR.REFNO=TCS.TCS_NO
  WHERE HDR.ManifestType='DC' AND HDR.MODE='ROAD'
  GROUP BY DTL.DWBNO, HDR.MNFHDRID, HDR.Entry_On, HDR.LORRYID, TCS.TCS_NO, CAST(TCS.DATE AS DATE), ISNULL(TCS.lorry_hire, TCS.Total), HDR.ack_date
  HAVING HDR.MNFHDRID=MAX(HDR1.MNFHDRID)
),
DRS1 AS (
  SELECT DTL.DWBNO, HDR.MNFHDRID, HDR.Entry_On, HDR.ack_date AS ack_date, HDR.LORRYID, TCS.TCS_NO,
         CAST(TCS.DATE AS DATE) AS TCS_DATE, ISNULL(TCS.lorry_hire, TCS.Total) AS TCS_AMT
  FROM MNFHEADER HDR WITH (NOLOCK)
  JOIN TBLMNFDETAIL DTL WITH (NOLOCK) ON HDR.MNFHDRID=DTL.MNFHDRID
  JOIN TBLMNFDETAIL DTL1 WITH (NOLOCK) ON DTL.DWBNO=DTL1.DWBNO
  JOIN MNFHEADER HDR1 WITH (NOLOCK) ON HDR1.MNFHDRID=DTL1.MNFHDRID AND HDR1.MANIFESTTYPE!='DC' AND HDR1.MODE='ROAD'
  LEFT JOIN TCS_ENTRY TCS WITH (NOLOCK) ON HDR.REFNO=TCS.TCS_NO
  WHERE HDR.ManifestType!='DC' AND HDR.MODE='ROAD'
  GROUP BY DTL.DWBNO, HDR.MNFHDRID, HDR.Entry_On, HDR.LORRYID, TCS.TCS_NO, CAST(TCS.DATE AS DATE), ISNULL(TCS.lorry_hire, TCS.Total), HDR.ack_date
  HAVING HDR.MNFHDRID=MAX(HDR1.MNFHDRID)
)
SELECT
  DD.DWBNO AS DktNo,
  CONVERT(VARCHAR, DD.DWB_DATE, 106) AS DktDate,
  DD.ORIGIN AS Origin,
  DD.ORGZONE AS OriginZone,
  DD.DESTINATION AS Destination,
  DD.DESTZONE AS DestZone,
  DD.BASIS AS Basis,
  DD.MODE AS Mode,
  DD.PKGS AS Pkgs,
  DD.ACTUALWEIGHT AS ActWt,
  DD.CHARGABLE_WEIGHT AS ChWt,
  DD.P_SERVICE AS Service,
  DD.P_SERVICE_TYPE AS ServiceType,
  DD.CNOR_CODE AS CNorCode,
  DD.CNOR_NAME AS CNorName,
  DD.CNEE_CODE AS CNeeCode,
  DD.CNEE_NAME AS CNeeName,
  DD.BILLING_CODE AS BillCustCode,
  DD.BILL_CUSTOMER_NAME AS BillCustName,
  DD.CORP_CUST_CODE AS CorpCode,
  DD.CORP_CUST_NAME AS CorpConsigneeName,
  DD.DELIVERY_BRN AS DeliveryBranch,
  DD.Delivery_Zone AS DeliveryZone,
  FORMAT(DRS1.Ack_Date,'dd-MMM-yyyy HH:mm') AS ArrivalTime,
  FORMAT(DD.DELIVERY_TIME,'dd-MMM-yyyy HH:mm') AS DelTime,
  VHL.VHL AS DeliveryVehicle,
  DD.BILLNO AS BillNo,
  POD.REFERENCENO AS PodStmtNo,
  POD.CREATE_DATE AS PodDispatchDate,
  DATEDIFF(DD, DD.DELIVERY_TIME, POD.CREATE_DATE) AS DispDtDlyDtDays,
  PODREC.DISPATCHTO AS PodRecBrn,
  PODREC.MODIFYDATE AS PodRecDt,
  DATEDIFF(DD, POD.CREATE_DATE, PODREC.MODIFYDATE) AS PodRcvDtDispDtDays,
  DD.CFT_WEIGHT AS CftWt,
  CONVERT(VARCHAR, DRS.MNFHDRID) AS DrsNo,
  FORMAT(DRS.ENTRY_ON,'dd-MMM-yyyy HH:mm') AS DrsDate,
  DRS.LORRYID AS VehicleNo,
  DRS.TCS_NO AS TcsNo,
  FORMAT(DRS.TCS_DATE,'dd-MMM-yyyy') AS TcsDate,
  DRS.TCS_AMT AS TcsAmt
FROM DD
LEFT JOIN VHL ON DD.DWBNO=VHL.DWBNO
LEFT JOIN POD ON DD.DWBNO=POD.DOCKETNO
LEFT JOIN PODREC ON DD.DWBNO=PODREC.DOCKETNO
LEFT JOIN DRS ON DRS.DWBNO=DD.DWBNO
LEFT JOIN DRS1 ON DRS1.DWBNO=DD.DWBNO
WHERE {whereClause}
ORDER BY DD.DWB_DATE";

                var data = await _context.Database
                    .SqlQueryRaw<BookingReportItem>(sql, parameters.ToArray())
                    .ToListAsync(cancellationToken);

                if (!request.ExportToExcel)
                {
                    return new BookingReportResponse { Data = data };
                }

                if (!data.Any())
                {
                    return new BookingReportResponse { NoData = true, Error = "Validation : No Data Found To Export !" };
                }

                // Generate Excel
                var excelData = GenerateExcel(data);
                return new BookingReportResponse { Data = data, ExcelData = excelData };
            }
            catch (Exception ex)
            {
                return new BookingReportResponse { Error = ex.Message };
            }
        }

        private static string? ParseCustomerCodeFromLabel(string? label)
        {
            if (string.IsNullOrEmpty(label)) return null;
            var parts = label.Split('-');
            return parts.Length >= 2 ? parts[^1].Trim() : null;
        }

        private static byte[] GenerateExcel(List<BookingReportItem> data)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Booking Report");

            // Add headers - same as original
            var headers = new[]
            {
                "DKT No.", "DKT Date", "Origin", "Origin Zone", "Destination", "Dest Zone",
                "Basis", "Mode", "Pkgs.", "Act. Wt.", "Ch. Wt.", "Service", "Service Type",
                "C/Nor Code", "C/Nor Name", "C/Nee Code", "C/Nee Name", "Bill Cust Code",
                "Bill Cust Name", "Corp Code", "Corp Consignee Name", "Delivery Branch",
                "Delivery Zone", "Arrival Time", "Del. Time", "Delivery Vehicle", "Bill No",
                "POD STMT No", "POD Dispatch Date", "DispDT-DlyDT(Days)", "POD Rec Brn",
                "POD Rec DT", "PODRcvDT-DispDT(Days)", "CFT Wt", "DRS NO", "DRS Date",
                "Vehicle No.", "TCS No", "TCS Date", "TCS Amt"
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
                worksheet.Cell(row + 2, 1).Value = item.DktNo;
                worksheet.Cell(row + 2, 2).Value = item.DktDate;
                worksheet.Cell(row + 2, 3).Value = item.Origin;
                worksheet.Cell(row + 2, 4).Value = item.OriginZone;
                worksheet.Cell(row + 2, 5).Value = item.Destination;
                worksheet.Cell(row + 2, 6).Value = item.DestZone;
                worksheet.Cell(row + 2, 7).Value = item.Basis;
                worksheet.Cell(row + 2, 8).Value = item.Mode;
                worksheet.Cell(row + 2, 9).Value = item.Pkgs;
                worksheet.Cell(row + 2, 10).Value = item.ActWt;
                worksheet.Cell(row + 2, 11).Value = item.ChWt;
                worksheet.Cell(row + 2, 12).Value = item.Service;
                worksheet.Cell(row + 2, 13).Value = item.ServiceType;
                worksheet.Cell(row + 2, 14).Value = item.CNorCode;
                worksheet.Cell(row + 2, 15).Value = item.CNorName;
                worksheet.Cell(row + 2, 16).Value = item.CNeeCode;
                worksheet.Cell(row + 2, 17).Value = item.CNeeName;
                worksheet.Cell(row + 2, 18).Value = item.BillCustCode;
                worksheet.Cell(row + 2, 19).Value = item.BillCustName;
                worksheet.Cell(row + 2, 20).Value = item.CorpCode;
                worksheet.Cell(row + 2, 21).Value = item.CorpConsigneeName;
                worksheet.Cell(row + 2, 22).Value = item.DeliveryBranch;
                worksheet.Cell(row + 2, 23).Value = item.DeliveryZone;
                worksheet.Cell(row + 2, 24).Value = item.ArrivalTime;
                worksheet.Cell(row + 2, 25).Value = item.DelTime;
                worksheet.Cell(row + 2, 26).Value = item.DeliveryVehicle;
                worksheet.Cell(row + 2, 27).Value = item.BillNo;
                worksheet.Cell(row + 2, 28).Value = item.PodStmtNo;
                worksheet.Cell(row + 2, 29).Value = item.PodDispatchDate;
                worksheet.Cell(row + 2, 30).Value = item.DispDtDlyDtDays;
                worksheet.Cell(row + 2, 31).Value = item.PodRecBrn;
                worksheet.Cell(row + 2, 32).Value = item.PodRecDt;
                worksheet.Cell(row + 2, 33).Value = item.PodRcvDtDispDtDays;
                worksheet.Cell(row + 2, 34).Value = item.CftWt;
                worksheet.Cell(row + 2, 35).Value = item.DrsNo;
                worksheet.Cell(row + 2, 36).Value = item.DrsDate;
                worksheet.Cell(row + 2, 37).Value = item.VehicleNo;
                worksheet.Cell(row + 2, 38).Value = item.TcsNo;
                worksheet.Cell(row + 2, 39).Value = item.TcsDate;
                worksheet.Cell(row + 2, 40).Value = item.TcsAmt;
            }

            // Auto-fit columns
            worksheet.ColumnsUsed().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }

}

