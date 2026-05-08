using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RfqDetail
{
    public string? RfqNo { get; set; }

    public DateOnly? RfqDate { get; set; }

    public string? CustomerName { get; set; }

    public string? TransportationMode { get; set; }

    public int? SrNo { get; set; }

    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public string? VehicleType { get; set; }

    public string? TransitTime { get; set; }

    public string? TransitType { get; set; }

    public decimal? FixRate { get; set; }

    public string? RateType { get; set; }
}
