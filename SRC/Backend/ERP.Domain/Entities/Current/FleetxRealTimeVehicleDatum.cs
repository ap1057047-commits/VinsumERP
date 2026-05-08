using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetxRealTimeVehicleDatum
{
    public int Id { get; set; }

    public string? DeviceId { get; set; }

    public int? AccountId { get; set; }

    public int? VehicleId { get; set; }

    public string? VehicleNumber { get; set; }

    public string? VehicleName { get; set; }

    public string? VehicleMake { get; set; }

    public string? VehicleModel { get; set; }

    public string? DriverName { get; set; }

    public int? VehicleYear { get; set; }

    public int? GroupId { get; set; }

    public int? DriverId { get; set; }

    public string? FuelType { get; set; }

    public string? Type { get; set; }

    public string? SubType { get; set; }

    public double? CurrentValue { get; set; }

    public double? ThresholdValue { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    public double? CurrentFuelConsumption { get; set; }

    public double? TotalFuelConsumption { get; set; }

    public double? CurrentOdometer { get; set; }

    public double? TotalOdometer { get; set; }

    public double? Speed { get; set; }

    public DateTime? TimeStamp { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? Rpm { get; set; }

    public string? Status { get; set; }

    public double? Mileage { get; set; }

    public long? LastAccOn { get; set; }

    public int? DurationEngineOn { get; set; }

    public string? GeoFenceNames { get; set; }

    public int? Year { get; set; }

    public int? Month { get; set; }

    public int? Week { get; set; }

    public int? Day { get; set; }

    public int? Hour { get; set; }

    public string? DistrictName { get; set; }

    public double? Distance { get; set; }

    public int? Duration { get; set; }

    public double? MaxSpeed { get; set; }

    public string? Key { get; set; }
}
