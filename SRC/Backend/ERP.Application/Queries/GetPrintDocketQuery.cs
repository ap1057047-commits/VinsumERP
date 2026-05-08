using MediatR;
using System.Collections.Generic;

public record GetPrintDocketQuery(long DocketNumber) : IRequest<PrintDocketResponse>;

public class PrintDocketResponse
{
    public DocketPrintDetailModel? DocketDetails { get; set; }
    public List<InvoiceItemDetailModel> InvoiceItems { get; set; } = new();
    public List<ChargeDetailModel> Charges { get; set; } = new();
    public List<RpeDetailModel> PackagingDetails { get; set; } = new();
    public string? AmountInWords { get; set; } = string.Empty;

    public Dictionary<string, bool> PaymentChecks { get; set; } = new();
    public Dictionary<string, bool> ProductChecks { get; set; } = new();
    public Dictionary<string, bool> ServiceChecks { get; set; } = new();
    public Dictionary<string, bool> ServiceTypeChecks { get; set; } = new();
}

public class DocketPrintDetailModel
{
    // Core Details
    public long? Dwbno { get; set; }
    public string? DwbDate { get; set; } = string.Empty;
    public string? ProductCode { get; set; } = string.Empty;
    public long? TotalPcs { get; set; }
    public decimal? ActualWeight { get; set; }
    public decimal? ChargableWeight { get; set; }
    public string? PaymentType { get; set; } = string.Empty; // Freight Type: PAID, TO PAY, etc.
    public int? TotalDeclaredValue { get; set; }
    public string? Purmitno { get; set; } = string.Empty;
    public int? Cod { get; set; }
    public string? Packing { get; set; } = string.Empty;
    public string? Material { get; set; } = string.Empty;

    // Location
    public string? Origin { get; set; } = string.Empty;
    public string? Destination { get; set; } = string.Empty;

    // Consignor (CNOR)
    public string? Cnor { get; set; } = string.Empty;
    public string? Cnoradd { get; set; } = string.Empty;
    public string? CnorGstin { get; set; } = string.Empty;
    public string? CnorMob { get; set; } = string.Empty;
    public int? ShipperCode { get; set; }

    // Consignee (CNEE)
    public string? Cnee { get; set; } = string.Empty;
    public string? Cneeadd { get; set; } = string.Empty;
    public string? CneeGstin { get; set; } = string.Empty;
    public string? CneeMob { get; set; } = string.Empty;
    public int? ConsigneeCode { get; set; }

    // Service Info
    public string? PService { get; set; } = string.Empty;
    public string? PServiceType { get; set; } = string.Empty;
    public string? OtherLrno { get; set; } = string.Empty;
    public string? OtherTransport { get; set; } = string.Empty;
    public string? SpecialInstruction { get; set; } = string.Empty;
    public string? Lbh { get; set; } = string.Empty;
}

public class InvoiceItemDetailModel
{
    public string? InvoiceNo { get; set; } = string.Empty;
    public string? Date { get; set; } = string.Empty;
    public string? PartName { get; set; } = string.Empty;
    public string? PartNo { get; set; } = string.Empty;
    public int NoOfPcs { get; set; }
    public string? Ewaybillno { get; set; } = string.Empty;
    public int ItemValue { get; set; }
}

public class ChargeDetailModel
{
    public string? ChargeDesc { get; set; } = string.Empty;
    public decimal Value { get; set; }
}

public class RpeDetailModel
{
    public string? RpeType { get; set; } = string.Empty;
    public string? RpeIdKitId { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string? PartName { get; set; } = string.Empty;
    public string? Remarks { get; set; } = string.Empty;
}