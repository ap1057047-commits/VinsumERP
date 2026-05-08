using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetEdgeGpsDatum
{
    public int Id { get; set; }

    public string? VehicleNumber { get; set; }

    public string? GeoFenceSource { get; set; }

    public string? GeoFenceDestination { get; set; }

    public DateTime? LastUpdatedDateAndTime { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string? Location { get; set; }

    public double? Odometer { get; set; }

    public double? Speed { get; set; }

    public string? Vehiclestatus { get; set; }

    public double? FuelLevelPercent { get; set; }

    public bool? IgnitionOn { get; set; }

    public string? GpsstatusCheck { get; set; }
}
