using System;
using System.Collections.Generic;

namespace ERP.Application.DTOs;

public class DocketDeleteSummaryDto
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

    public IList<DocketDeleteInvoiceDto> InvoiceDetails { get; set; } = new List<DocketDeleteInvoiceDto>();

    public bool IsDeleted { get; set; }
}

public class DocketDeleteInvoiceDto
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

public class DocketDeleteCommandResult
{
    public bool Success { get; init; }

    public string Message { get; init; } = string.Empty;

    public static DocketDeleteCommandResult Ok(string message) => new()
    {
        Success = true,
        Message = message
    };

    public static DocketDeleteCommandResult Fail(string message) => new()
    {
        Success = false,
        Message = message
    };
}

