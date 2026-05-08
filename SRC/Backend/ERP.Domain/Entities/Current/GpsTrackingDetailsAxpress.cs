using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GpsTrackingDetailsAxpress
{
    public string? VehicleNo { get; set; }

    public string? RouteId { get; set; }

    public string? DeviceNo { get; set; }

    public string? RecordNo { get; set; }

    public DateTime? RecordDateTime { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string? Location { get; set; }

    public decimal? Speed { get; set; }

    public decimal? BatteryVoltage { get; set; }

    public string? StartEta { get; set; }

    public string? CurrentEta { get; set; }

    public string? RecievedAtDestination { get; set; }

    public string? GpsValidity { get; set; }

    public int? TcsNo2 { get; set; }

    public int? TcsNo { get; set; }
}
