using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class GetCCPTaxInvoiceQueryHandler : IRequestHandler<GetCCPTaxInvoiceQuery, CCPTaxInvoiceDto?>
{
    private readonly ERPContext _context;

    public GetCCPTaxInvoiceQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<CCPTaxInvoiceDto?> Handle(GetCCPTaxInvoiceQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.InvoiceNo))
        {
            return null;
        }

        try
        {
            var invoiceNoParam = new SqlParameter("@InvoiceNo", request.InvoiceNo.Trim());

            // Query for invoice header information
            // This query joins BILLHEADER with BILLHEADER_EINVOICE and CUSTOMER tables
            const string headerSql = @"
                SELECT 
                    CAST(BH.GROUPINVNUMBER AS VARCHAR(50)) AS InvoiceNo,
                    ISNULL(BH.BRANCH, '') AS Branch,
                    FORMAT(BH.INVOICEDATE, 'dd-MMM-yyyy') AS BillDate,
                    CAST(BH.CUSTOMERCODE AS VARCHAR(20)) AS VendorCode,
                    ISNULL(BH.BRANCH_GSTIN, '') AS FromGstNo,
                    ISNULL(BH.CUSTOMER_GSTIN, '') AS ToGstNo,
                    ISNULL(BH.SAC, '') AS SacCode,
                    ISNULL(C.STATE, '') AS PlaceOfSupply,
                    ISNULL(BH.CUSTOMERNAME, '') AS PartyName,
                    ISNULL(ISNULL(C.ADDRESS, '') + ', ' + ISNULL(C.CITY, '') + ', ' + ISNULL(C.STATE, '') + '-' + ISNULL(CONVERT(VARCHAR, C.PIN_code), ''), '') AS Address,
                    ISNULL(C.E_MAIL1, '') AS EmailId,
                    ISNULL(C.PAN_NUMBER, '') AS PanNo,
                    ISNULL(BH.CUSTOMERREF, '') AS PoNumber,
                    ISNULL(BH.DISCOUNTAMOUNT, 0) AS Discount,
                    ISNULL(BH.TAX1, 0) + ISNULL(BH.TAX2, 0) + ISNULL(BH.TAX3, 0) AS Igst,
                    ISNULL(BH.TOTALAMOUNT, 0) AS TotalAmount,
                    ISNULL(EI.ACKNO, '') AS AckNumber,
                    CASE WHEN EI.ACKDT IS NOT NULL THEN FORMAT(EI.ACKDT, 'dd-MMM-yyyy hh:mm:ss tt') ELSE '' END AS AckDate,
                    ISNULL(EI.IRN, '') AS Irn
                FROM BILLHEADER BH WITH(NOLOCK)
                LEFT JOIN BILLHEADER_EINVOICE EI WITH(NOLOCK) ON BH.GROUPINVNUMBER = EI.GROUPINVNUMBER
                LEFT JOIN CUSTOMER C WITH(NOLOCK) ON BH.CUSTOMERCODE = C.CUSTOMER_CODE
                WHERE CAST(BH.GROUPINVNUMBER AS VARCHAR(50)) = @InvoiceNo
                   OR BH.BRANCH + '-' + CAST(BH.BRANCHINVNUMBER AS VARCHAR(50)) = @InvoiceNo";

            var headerResults = await _context.Database
                .SqlQueryRaw<CCPTaxInvoiceHeaderDbModel>(headerSql, invoiceNoParam)
                .ToListAsync(cancellationToken);

            var header = headerResults.FirstOrDefault();
            if (header == null)
            {
                return null;
            }

            // Query for line items
            // This query fetches line items from BillDetail joined with DWB_DATA
            const string lineItemsSql = @"
                SELECT 
                    ISNULL(CAST(BD.DWBNO AS VARCHAR(50)), '') AS CnNo,
                    CASE 
                        WHEN BD.DWB_DATE IS NOT NULL THEN FORMAT(BD.DWB_DATE, 'dd-MMM-yyyy')
                        WHEN D.DWB_DATE IS NOT NULL THEN FORMAT(D.DWB_DATE, 'dd-MMM-yyyy')
                        ELSE ''
                    END AS CnDate,
                    ISNULL(CNOR.CUSTOMER_NAME, '') AS Consignor,
                    CAST(BH.GROUPINVNUMBER AS VARCHAR(50)) AS InvoiceNo,
                    ISNULL(CAST(BD.DWBNO AS VARCHAR(50)), '') AS PartNo,
                    ISNULL(ISNULL(D.TOTAL_PCS, BD.Total_Pcs), 0) AS ItemQty,
                    CASE 
                        WHEN ISNULL(ISNULL(D.TOTAL_PCS, BD.Total_Pcs), 0) > 0 
                        THEN ISNULL(D.CFT_WEIGHT, 0) / ISNULL(ISNULL(D.TOTAL_PCS, BD.Total_Pcs), 1)
                        ELSE 0 
                    END AS CbmPerPart,
                    ISNULL(ISNULL(D.TOTAL_PCS, BD.Total_Pcs), 0) AS Box,
                    ISNULL(D.CFT_WEIGHT, 0) AS ChargeableCbm,
                    ISNULL(CAST(BD.DWBNO AS VARCHAR(50)), '') AS GrnNo,
                    0.00 AS Detention,
                    ISNULL(D.rate, 0) AS Rate,
                    ISNULL(D.Total_Charge, 0) AS TotalFreightValue
                FROM BILLDETAIL BD WITH(NOLOCK)
                INNER JOIN BILLHEADER BH WITH(NOLOCK) ON BD.GROUPINVNUMBER = BH.GROUPINVNUMBER
                LEFT JOIN DWB_DATA D WITH(NOLOCK) ON BD.DWBNO = D.DWBNO
                LEFT JOIN CUSTOMER CNOR WITH(NOLOCK) ON D.SHIPPER_CODE = CNOR.CUSTOMER_CODE
                WHERE (CAST(BH.GROUPINVNUMBER AS VARCHAR(50)) = @InvoiceNo
                   OR BH.BRANCH + '-' + CAST(BH.BRANCHINVNUMBER AS VARCHAR(50)) = @InvoiceNo)
                ORDER BY BD.DWBNO";

            var lineItems = await _context.Database
                .SqlQueryRaw<CCPTaxInvoiceLineItemDbModel>(lineItemsSql, invoiceNoParam)
                .ToListAsync(cancellationToken);

            return new CCPTaxInvoiceDto
            {
                InvoiceNo = header.InvoiceNo ?? request.InvoiceNo,
                Branch = header.Branch ?? string.Empty,
                BillDate = header.BillDate ?? string.Empty,
                VendorCode = header.VendorCode ?? string.Empty,
                FromGstNo = header.FromGstNo ?? string.Empty,
                ToGstNo = header.ToGstNo ?? string.Empty,
                SacCode = header.SacCode ?? string.Empty,
                PlaceOfSupply = header.PlaceOfSupply ?? string.Empty,
                PartyName = header.PartyName ?? string.Empty,
                Address = header.Address ?? string.Empty,
                EmailId = header.EmailId ?? string.Empty,
                PanNo = header.PanNo ?? string.Empty,
                PoNumber = header.PoNumber ?? string.Empty,
                Discount = header.Discount ?? 0,
                Igst = header.Igst ?? 0,
                TotalAmount = header.TotalAmount ?? 0,
                AckNumber = header.AckNumber ?? string.Empty,
                AckDate = header.AckDate ?? string.Empty,
                Irn = header.Irn ?? string.Empty,
                LineItems = lineItems.Select(item => new CCPTaxInvoiceLineItemDto
                {
                    CnNo = item.CnNo ?? string.Empty,
                    CnDate = item.CnDate ?? string.Empty,
                    Consignor = item.Consignor ?? string.Empty,
                    InvoiceNo = item.InvoiceNo ?? string.Empty,
                    PartNo = item.PartNo ?? string.Empty,
                    ItemQty = (int)(item.ItemQty ?? 0),
                    CbmPerPart = item.CbmPerPart ?? 0,
                    Box = (int)(item.Box ?? 0),
                    ChargeableCbm = item.ChargeableCbm ?? 0,
                    GrnNo = item.GrnNo ?? string.Empty,
                    Detention = item.Detention ?? 0,
                    Rate = item.Rate ?? 0,
                    TotalFreightValue = item.TotalFreightValue ?? 0
                }).ToList()
            };
        }
        catch (Exception ex)
        {
            // Log the exception with full details
            var errorMessage = $"Error retrieving CCP Tax Invoice: {ex.Message}";
            if (ex.InnerException != null)
            {
                errorMessage += $" Inner Exception: {ex.InnerException.Message}";
            }
            throw new Exception(errorMessage, ex);
        }
    }

    private sealed class CCPTaxInvoiceHeaderDbModel
    {
        public string? InvoiceNo { get; set; }
        public string? Branch { get; set; }
        public string? BillDate { get; set; }
        public string? VendorCode { get; set; }
        public string? FromGstNo { get; set; }
        public string? ToGstNo { get; set; }
        public string? SacCode { get; set; }
        public string? PlaceOfSupply { get; set; }
        public string? PartyName { get; set; }
        public string? Address { get; set; }
        public string? EmailId { get; set; }
        public string? PanNo { get; set; }
        public string? PoNumber { get; set; }
        public decimal? Discount { get; set; }
        public decimal? Igst { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? AckNumber { get; set; }
        public string? AckDate { get; set; }
        public string? Irn { get; set; }
    }

    private sealed class CCPTaxInvoiceLineItemDbModel
    {
        public string? CnNo { get; set; }
        public string? CnDate { get; set; }
        public string? Consignor { get; set; }
        public string? InvoiceNo { get; set; }
        public string? PartNo { get; set; }
        public long? ItemQty { get; set; }
        public decimal? CbmPerPart { get; set; }
        public long? Box { get; set; }
        public decimal? ChargeableCbm { get; set; }
        public string? GrnNo { get; set; }
        public decimal? Detention { get; set; }
        public decimal? Rate { get; set; }
        public decimal? TotalFreightValue { get; set; }
    }
}

