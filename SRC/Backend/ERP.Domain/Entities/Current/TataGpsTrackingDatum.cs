using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TataGpsTrackingDatum
{
    public int Srno { get; set; }

    public string? VehicleId { get; set; }

    public string? VehicleNo { get; set; }

    public string? MessageType { get; set; }

    public DateTime? EventDateTime { get; set; }

    public decimal? GpsLatitude { get; set; }

    public decimal? GpsLongitude { get; set; }

    public long? GpsAltitude { get; set; }

    public long? GpsCourseInDegrees { get; set; }

    public string? AccelX { get; set; }

    public string? AccelY { get; set; }

    public string? AccelZ { get; set; }

    public string? IgnitionOn { get; set; }

    public string? CrankOn { get; set; }

    public decimal? Speed { get; set; }

    public long? Odometer { get; set; }

    public decimal? Fuel { get; set; }

    public string? GyroX { get; set; }

    public string? GyroY { get; set; }

    public string? GyroZ { get; set; }

    public DateTime? OnDate { get; set; }
}
