using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Kra10Dd
{
    public string? NewZone { get; set; }

    public string BranchCode { get; set; } = null!;

    public int Dwbno { get; set; }

    public string Origin { get; set; } = null!;

    public string Destination { get; set; } = null!;

    public int? ShipperCode { get; set; }

    public int? ConsigneeCode { get; set; }

    public DateTime DwbDate { get; set; }

    public decimal? Actualweight { get; set; }

    public string? ProductCode { get; set; }

    public DateOnly? DeliveryTime { get; set; }
}
