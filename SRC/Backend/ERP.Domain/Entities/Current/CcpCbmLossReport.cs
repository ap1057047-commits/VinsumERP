using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpCbmLossReport
{
    public string? Lorryid { get; set; }

    public int? Refno { get; set; }

    public DateTime ManifestDate { get; set; }

    public string VehicleSize { get; set; } = null!;

    public string? ToBrnList { get; set; }

    public decimal? ActCbm { get; set; }

    public decimal? Cbmloss { get; set; }

    public decimal? KantaWt { get; set; }

    public string? Remarks { get; set; }
}
