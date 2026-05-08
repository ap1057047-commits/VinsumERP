using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpPlantMisReport
{
    public int Dwbno { get; set; }

    public string? BookingDate { get; set; }

    public string Origin { get; set; } = null!;

    public string Destination { get; set; } = null!;

    public string ConsignorName { get; set; } = null!;

    public string ConsigneeName { get; set; } = null!;

    public string InvoiceNo { get; set; } = null!;

    public string? ConsigneePartNo { get; set; }

    public string? PartDesc { get; set; }

    public int? ItemQty { get; set; }

    public int? ItemPkgs { get; set; }

    public decimal? ItemActWeightKg { get; set; }

    public decimal? CbmWeight { get; set; }

    public string? InvoiceDate { get; set; }

    public string? Ewaybillno { get; set; }

    public string? EwbValidupto { get; set; }

    public string? Remarks { get; set; }

    public string? Location { get; set; }

    public string? DispatchDate { get; set; }

    public string? VehicleNo { get; set; }

    public string? Asn { get; set; }

    public string? Eta { get; set; }

    public string? GrnNumber { get; set; }

    public DateTime? ActReportTime { get; set; }

    public int? ReachDays { get; set; }

    public int? TarnsitDays { get; set; }

    public string? Status { get; set; }

    public string? LiveLocation { get; set; }
}
