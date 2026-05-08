using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmVehicleTypeMst
{
    public int Id { get; set; }

    public string BrandName { get; set; } = null!;

    public string ModelName { get; set; } = null!;

    public string VehicleCategory { get; set; } = null!;

    public string VehicleSizeType { get; set; } = null!;

    public string VehicleSizeTypeMktStd { get; set; } = null!;

    public int CarryingCapacity { get; set; }

    public int ActualCapacity { get; set; }

    public string AxleConfig { get; set; } = null!;

    public string? AxleConfigExplanation { get; set; }

    public string FuelType { get; set; } = null!;

    public string? BodyType { get; set; }

    public int? WheelbaseMm { get; set; }

    public int? EnginePowerHp { get; set; }

    public string? EmissionNorm { get; set; }

    public int? LengthMm { get; set; }

    public int? WidthMm { get; set; }

    public int? HeightMm { get; set; }

    public int? FuelTankCapacity { get; set; }

    public int? Rpm { get; set; }

    public string? Urea { get; set; }

    public string? CabinSize { get; set; }

    public string? TyreSize { get; set; }

    public string? BrakingSystem { get; set; }

    public string? DpffuelRatio { get; set; }

    public int? GroundClearance { get; set; }

    public string? Notes { get; set; }

    public string IsActive { get; set; } = null!;

    public string BatteryCapacity { get; set; } = null!;
}
