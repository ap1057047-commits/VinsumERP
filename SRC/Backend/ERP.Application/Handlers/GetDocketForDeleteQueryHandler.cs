using System.Collections.Generic;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class GetDocketForDeleteQueryHandler : IRequestHandler<GetDocketForDeleteQuery, DocketDeleteSummaryDto?>
{
    private readonly ERPContext _context;

    public GetDocketForDeleteQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<DocketDeleteSummaryDto?> Handle(GetDocketForDeleteQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.DocketNo))
        {
            return null;
        }

        var docketNo = request.DocketNo.Trim();

        var docketParam = new SqlParameter("@DocketNo", docketNo);

        const string summarySql = @"
SELECT 
    CAST(D.DWBNO AS VARCHAR(20)) AS DocketNo,
    D.DWB_DATE AS DocketDate,
    D.ORIGIN AS OriginCode,
    D.DESTINATION AS DestinationCode,
    ORGN.BRANCH_NAME AS Origin,
    DEST.BRANCH_NAME AS Destination,
    ISNULL(D.PRODUCT_CODE, '') AS Mode,
    ISNULL(D.PAYMENT_TYPE, '') AS Basis,
    ISNULL(BILL_CUST.CUSTOMER_NAME, '') AS BillCustomer,
    ISNULL(DEL_CUST.CUSTOMER_NAME, '') AS DeliveryCustomer,
    D.TOTAL_PCS AS TotalPcs,
    D.CHARGABLE_WEIGHT AS ChargeWeight,
    D.DELIVERY_TIME AS DeliveryTime,
    ISNULL(D.DELETED,'N') AS DeletedFlag
FROM DWB_DATA D
LEFT JOIN BRANCH_MASTER ORGN ON ORGN.BRANCH_CODE = D.ORIGIN
LEFT JOIN BRANCH_MASTER DEST ON DEST.BRANCH_CODE = D.DESTINATION
LEFT JOIN CUSTOMER BILL_CUST ON BILL_CUST.CUSTOMER_CODE = D.BILL_CUSTOMER_CODE
LEFT JOIN CUSTOMER DEL_CUST ON DEL_CUST.CUSTOMER_CODE = D.CONSIGNEE_CODE
WHERE D.DWBNO = @DocketNo";

        var summaryRow = await _context.Database
            .SqlQueryRaw<DocketDeleteSummaryDbModel>(summarySql, docketParam)
            .FirstOrDefaultAsync(cancellationToken);

        if (summaryRow == null)
        {
            return null;
        }

        var isDeleted = string.Equals(summaryRow.DeletedFlag, "Y", StringComparison.OrdinalIgnoreCase);

        const string invoiceSql = @"
SELECT 
    CAST(InvoiceNo AS VARCHAR(100)) AS InvoiceNo,
    Date AS InvoiceDate,
    ConsignorPartNo,
    ConsigneePartNo,
    ItemSkuId,
    CAST(ItemQty AS DECIMAL(18, 2)) AS ItemQty,
    CAST(PalletId AS VARCHAR(100)) AS PalletId,
    CAST(PalletQty AS DECIMAL(18, 2)) AS PalletQty,
    PalletType,
    CAST(Value AS DECIMAL(18, 2)) AS Value
FROM DWBItemDetails
WHERE Dwbno = @DocketNo";

        var invoiceRows = isDeleted
            ? new List<DocketDeleteInvoiceDbModel>()
            : await _context.Database
                .SqlQueryRaw<DocketDeleteInvoiceDbModel>(invoiceSql, docketParam)
                .ToListAsync(cancellationToken);

        var summary = new DocketDeleteSummaryDto
        {
            DocketNo = summaryRow.DocketNo,
            DocketDate = summaryRow.DocketDate,
            OriginCode = summaryRow.OriginCode,
            DestinationCode = summaryRow.DestinationCode,
            Origin = string.IsNullOrWhiteSpace(summaryRow.Origin) ? summaryRow.OriginCode : summaryRow.Origin,
            Destination = string.IsNullOrWhiteSpace(summaryRow.Destination) ? summaryRow.DestinationCode : summaryRow.Destination,
            Mode = summaryRow.Mode,
            Basis = summaryRow.Basis,
            BillCustomer = summaryRow.BillCustomer,
            DeliveryCustomer = summaryRow.DeliveryCustomer,
            TotalPcs = summaryRow.TotalPcs,
            ChargeWeight = summaryRow.ChargeWeight,
            DeliveryTime = summaryRow.DeliveryTime,
            IsDeleted = isDeleted,
            InvoiceDetails = invoiceRows
                .Select(r => new DocketDeleteInvoiceDto
                {
                    InvoiceNo = r.InvoiceNo,
                    InvoiceDate = r.InvoiceDate,
                    ConsignorPartNo = r.ConsignorPartNo,
                    ConsigneePartNo = r.ConsigneePartNo,
                    ItemSkuId = r.ItemSkuId,
                    ItemQty = r.ItemQty,
                    PalletId = r.PalletId,
                    PalletQty = r.PalletQty,
                    PalletType = r.PalletType,
                    Value = r.Value
                })
                .ToList()
        };

        return summary;
    }

    private sealed class DocketDeleteSummaryDbModel
    {
        public string DocketNo { get; set; } = string.Empty;
        public DateTime? DocketDate { get; set; }
        public string OriginCode { get; set; } = string.Empty;
        public string DestinationCode { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string Mode { get; set; } = string.Empty;
        public string Basis { get; set; } = string.Empty;
        public string BillCustomer { get; set; } = string.Empty;
        public string DeliveryCustomer { get; set; } = string.Empty;
        public long? TotalPcs { get; set; }
        public decimal? ChargeWeight { get; set; }
        public DateTime? DeliveryTime { get; set; }
        public string DeletedFlag { get; set; } = "N";
    }

    private sealed class DocketDeleteInvoiceDbModel
    {
        public string? InvoiceNo { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string? ConsignorPartNo { get; set; }
        public string? ConsigneePartNo { get; set; }
        public string? ItemSkuId { get; set; }
        public decimal? ItemQty { get; set; }
        public string? PalletId { get; set; }
        public decimal? PalletQty { get; set; }
        public string? PalletType { get; set; }
        public decimal? Value { get; set; }
    }
}

