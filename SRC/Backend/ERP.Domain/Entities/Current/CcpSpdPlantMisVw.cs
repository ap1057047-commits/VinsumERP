using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpSpdPlantMisVw
{
    public long DwbNo { get; set; }

    public string? DwbDate { get; set; }

    public string? Month { get; set; }

    public string Origin { get; set; } = null!;

    public string DocketType { get; set; } = null!;

    public string? Destination { get; set; }

    public string? SupplierCode { get; set; }

    public string SupplierName { get; set; } = null!;

    public string? Adress { get; set; }

    public string? City { get; set; }

    public string ConsigneeName { get; set; } = null!;

    public string? PartNumber { get; set; }

    public string? PartName { get; set; }

    public int? PartQuantity { get; set; }

    public long? Packages { get; set; }

    public decimal? Weight { get; set; }

    public string InvoiceNo { get; set; } = null!;

    public string? InvoiceDate { get; set; }

    public decimal? BaseValue { get; set; }

    public decimal? GstValue { get; set; }

    public decimal? TotalValue { get; set; }

    public string? EwaybillNo { get; set; }

    public string? EwaybillValidUpto { get; set; }

    public string? HoldReason { get; set; }

    public string? CurrentLocation { get; set; }

    public string? DispatchDate { get; set; }

    public string? VehicleNo { get; set; }

    public string? VehicleType { get; set; }

    public string? AsnNumber { get; set; }

    public string? Eta { get; set; }

    public string GrnNumber { get; set; } = null!;

    public DateTime? ActualRepotingDate { get; set; }

    public int? ActualTat { get; set; }

    public int? TransitDays { get; set; }

    public string? Status { get; set; }

    public int? Tat { get; set; }

    public string? Ageing { get; set; }

    public string? LiveLocation { get; set; }

    public string? StatusUpdatedOn { get; set; }

    public string PodStatus { get; set; } = null!;
}
