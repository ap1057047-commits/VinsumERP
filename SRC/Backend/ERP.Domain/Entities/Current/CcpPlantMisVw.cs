using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpPlantMisVw
{
    public long DwbNo { get; set; }

    public string? DwbDate { get; set; }

    public string Origin { get; set; } = null!;

    public string Destination { get; set; } = null!;

    public string ConsignorName { get; set; } = null!;

    public string ConsigneeName { get; set; } = null!;

    public string InvoiceNo { get; set; } = null!;

    public string? PartNumber { get; set; }

    public string? PartName { get; set; }

    public int? Quantity { get; set; }

    public int? Packages { get; set; }

    public decimal? Weight { get; set; }

    public decimal? Cbm { get; set; }

    public string? InvoiceDate { get; set; }

    public string? EwaybillNo { get; set; }

    public string? EwaybillValidUpto { get; set; }

    public string? HoldReason { get; set; }

    public string? CurrentLocation { get; set; }

    public string? DispatchDate { get; set; }

    public string? VehicleNo { get; set; }

    public string? Asn { get; set; }

    public string? Eta { get; set; }

    public string GrnNumber { get; set; } = null!;

    public DateTime? ActualRepotingDate { get; set; }

    public int? ReachDays { get; set; }

    public int? TransitDays { get; set; }

    public string? Status { get; set; }

    public string? LiveLocation { get; set; }

    public string? StatusUpdatedOn { get; set; }
}
