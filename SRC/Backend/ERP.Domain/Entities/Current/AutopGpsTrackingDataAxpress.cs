using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AutopGpsTrackingDataAxpress
{
    public string? VehicleNo { get; set; }

    public string? RouteId { get; set; }

    public string? DeviceNo { get; set; }

    public int? RecordNo { get; set; }

    public DateTime? RecordDateTime { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string? Location { get; set; }

    public string? Speed { get; set; }

    public string? BatteryVoltage { get; set; }

    public DateTime? StartEta { get; set; }

    public DateTime? CurrentEta { get; set; }

    public string? RecievedAtDestination { get; set; }

    public string? GpsValidity { get; set; }

    public int? TcsNo2 { get; set; }

    public int? TcsNo { get; set; }
}
