using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CnhDataTracking
{
    public string? ShipmentidentyfierType { get; set; }

    public string? ShipmentidentyfierValue { get; set; }

    public string? Latitude { get; set; }

    public string? Longitude { get; set; }

    public DateTime? Timestamp { get; set; }

    public string? SendBy { get; set; }

    public string? SendStatus { get; set; }

    public string? Address { get; set; }
}
