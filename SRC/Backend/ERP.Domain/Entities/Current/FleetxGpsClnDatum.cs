using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetxGpsClnDatum
{
    public long Mnfhdrid { get; set; }

    public DateTime ManifestDate { get; set; }

    public string VehicleNo { get; set; } = null!;

    public string Origin { get; set; } = null!;

    public string? Destination { get; set; }

    public string? Status { get; set; }
}
