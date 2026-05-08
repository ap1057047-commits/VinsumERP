using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VwCustomerMisreportMandM
{
    public int Dwbno { get; set; }

    public string? Tmode { get; set; }

    public string? BillingMode { get; set; }

    public DateTime BookingDate { get; set; }

    public string Origin { get; set; } = null!;

    public string OriginName { get; set; } = null!;

    public string? OriginZone { get; set; }

    public string OrgState { get; set; } = null!;

    public string Destination { get; set; } = null!;

    public string DestName { get; set; } = null!;

    public string? DestZone { get; set; }

    public string DestState { get; set; } = null!;

    public int ConsignorCode { get; set; }

    public string ConsignorName { get; set; } = null!;

    public int ConsigneeCode { get; set; }

    public string ConsigneeName { get; set; } = null!;

    public int BillCustCode { get; set; }

    public string BillCustName { get; set; } = null!;

    public string InvoiceNo { get; set; } = null!;

    public string? InvoiceDate { get; set; }

    public string? Asn { get; set; }

    public int? Value { get; set; }

    public string? ConsignorPartNo { get; set; }

    public string? ConsigneePartNo { get; set; }

    public int? ItemQty { get; set; }

    public long? TotalPkg { get; set; }

    public decimal? Actualweight { get; set; }

    public decimal? ChargableWeight { get; set; }

    public string? Ewaybillno { get; set; }

    public string? EwayBillValidupto { get; set; }

    public string? Status { get; set; }

    public string? CurrLoc { get; set; }

    public string? LiveLoc { get; set; }

    public string? CurrentVehicle { get; set; }

    public string? Remarks { get; set; }

    public int? AgrredTransitTime { get; set; }

    public string? ExpectedDateOfDelivery { get; set; }

    public string? ActulDeliveryDate { get; set; }

    public string? Ageing { get; set; }

    public string? InStockDays { get; set; }

    public string MannualRemark { get; set; } = null!;

    public DateTime? DeliveryTime { get; set; }

    public string? OrigionalStatus { get; set; }

    public string? OrigionalLocation { get; set; }

    public DateTime? CreateDate { get; set; }
}
