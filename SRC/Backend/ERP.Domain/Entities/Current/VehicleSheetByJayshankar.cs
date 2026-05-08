using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VehicleSheetByJayshankar
{
    public string BranchCode { get; set; } = null!;

    public string VehicleNo { get; set; } = null!;

    public string VehicleOwnerName { get; set; } = null!;

    public string ChasisNo { get; set; } = null!;

    public string EngineNo { get; set; } = null!;

    public string? Vehiclecategory { get; set; }

    public string VehMake { get; set; } = null!;

    public string VehicleModel { get; set; } = null!;

    public string VehBodyType { get; set; } = null!;

    public short VehicleYear { get; set; }

    public string? YearOfRegis { get; set; }

    public short ActualCapacity { get; set; }

    public short? CarringCap { get; set; }

    public short? Capacity { get; set; }

    public string? TaxPlace { get; set; }

    public string? TaxTokenNo { get; set; }

    public string? TaxFromDate { get; set; }

    public string? TaxExpiryDate { get; set; }

    public string? InsurCompany { get; set; }

    public string? InsurType { get; set; }

    public string? InsurPolicyNo { get; set; }

    public string? InsurCertNo { get; set; }

    public string? InsurAmount { get; set; }

    public DateOnly InsuranceStart { get; set; }

    public DateOnly InsuranceExpiry { get; set; }

    public string? FitnessFromDate { get; set; }

    public string? FitnessExpiryDate { get; set; }

    public string? PermitNo { get; set; }

    public string? PermitDate { get; set; }

    public string? PermitType { get; set; }

    public string? PermitExpiryDate { get; set; }

    public string Status { get; set; } = null!;

    public string Isactive { get; set; } = null!;

    public string? BlackListed { get; set; }

    public string? Sold { get; set; }

    public DateOnly? VendorCode { get; set; }

    public string? Ownerpanno { get; set; }

    public string VehicleSize { get; set; } = null!;

    public string? Length { get; set; }

    public string? Width { get; set; }

    public string? Height { get; set; }

    public string? VolumeCbm { get; set; }

    public string VehicleType { get; set; } = null!;

    public long? MobileNo { get; set; }

    public string? Uom { get; set; }

    public byte? UomRate { get; set; }

    public string VehicleassignedTo { get; set; } = null!;

    public string? GpsProvider { get; set; }

    public string? GpsNo { get; set; }

    public string? NoOfFittedTyre { get; set; }

    public string? NoOfStapney { get; set; }

    public string? FastagCo { get; set; }

    public string? FastagNo { get; set; }

    public string? EmissionStage { get; set; }

    public string? PucNo { get; set; }

    public string? PucExpDate { get; set; }

    public string? CabinType { get; set; }

    public string? BatteryCapacity { get; set; }

    public string? FuelType { get; set; }

    public string? FuelTankCapacity { get; set; }

    public string? DefTankCapacity { get; set; }

    public string? Financer { get; set; }

    public string? LoanNo { get; set; }

    public string? HpStatus { get; set; }

    public string? FirstAidYn { get; set; }

    public string? FireExtngYn { get; set; }

    public string? SpeedGnorYn { get; set; }

    public string? AbsYn { get; set; }

    public string? CameraRareViewYn { get; set; }

    public string? JackNRodYn { get; set; }

    public string? ToolKitYn { get; set; }

    public string? CabinAcYn { get; set; }

    public string? EnginePower { get; set; }

    public string? DefToFuelRatio { get; set; }

    public string? GroundClearenceMm { get; set; }

    public string? TyreSize { get; set; }
}
