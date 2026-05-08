using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetxGpsTrackingDataBkp
{
    public int Srno { get; set; }

    public DateTime? Dt { get; set; }

    public int? AccountId { get; set; }

    public int? VehicleId { get; set; }

    public string? VehicleNo { get; set; }

    public string? VehicleName { get; set; }

    public string? VehicleMake { get; set; }

    public string? VehicleModel { get; set; }

    public string? DriverName { get; set; }

    public int? VehicleYear { get; set; }

    public int? GroupId { get; set; }

    public int? DriverId { get; set; }

    public string? FuelType { get; set; }

    public decimal? Speed { get; set; }

    public decimal? TotalFuelConsumption { get; set; }

    public decimal? TotalOdMeter { get; set; }

    public string? Status { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public DateTime? LastUpdateAt { get; set; }

    public DateTime? LastStatusTime { get; set; }

    public decimal? Mileage { get; set; }

    public DateTime? LastAccOn { get; set; }

    public decimal? EngineOnDuration { get; set; }

    public string? CurrentStatus { get; set; }

    public string? Address { get; set; }

    public string? VehicleType { get; set; }
}
