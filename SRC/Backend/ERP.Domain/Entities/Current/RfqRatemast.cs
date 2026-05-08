using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RfqRatemast
{
    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public string? TransportationMode { get; set; }

    public string? VehicleType { get; set; }

    public double? TransitTime { get; set; }

    public string? TransitType { get; set; }

    public string? SpaceRequired { get; set; }

    public double? FixRate { get; set; }

    public string? RateType { get; set; }
}
