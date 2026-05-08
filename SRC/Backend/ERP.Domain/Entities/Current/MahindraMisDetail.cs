using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MahindraMisDetail
{
    public int? SrNo { get; set; }

    public int? Dwbno { get; set; }

    public string? Tmode { get; set; }

    public string? BillingMode { get; set; }

    public DateOnly? BookingDate { get; set; }

    public string? Origin { get; set; }

    public string? OriginName { get; set; }

    public string? OriginZone { get; set; }

    public string? OrgState { get; set; }

    public string? Destination { get; set; }

    public string? DestName { get; set; }

    public string? DestZone { get; set; }

    public string? DestState { get; set; }

    public int? ConsignorCode { get; set; }

    public string? ConsignorName { get; set; }

    public int? ConsigneeCode { get; set; }

    public string? ConsigneeName { get; set; }

    public int? BillCustCode { get; set; }

    public string? BillCustName { get; set; }

    public string? InvoiceNo { get; set; }

    public DateOnly? InvoiceDate { get; set; }

    public string? Asn { get; set; }

    public int? Value { get; set; }

    public string? ConsignorPartNo { get; set; }

    public string? ConsigneePartNo { get; set; }

    public int? ItemQty { get; set; }

    public int? TotalPkg { get; set; }

    public int? Actualweight { get; set; }

    public int? ChargableWeight { get; set; }

    public string? Ewaybillno { get; set; }

    public DateOnly? EwayBillValidupto { get; set; }

    public string? Status { get; set; }

    public string? CurrLoc { get; set; }

    public string? LiveLoc { get; set; }

    public string? CurrentVehicle { get; set; }

    public string? Remarks { get; set; }

    public int? AgrredTransitTime { get; set; }

    public DateOnly? ExpectedDateDelivery { get; set; }

    public DateOnly? ActulDeliveryDate { get; set; }

    public int? Ageing { get; set; }

    public int? InStockDays { get; set; }

    public string? MannualRemark { get; set; }
}
