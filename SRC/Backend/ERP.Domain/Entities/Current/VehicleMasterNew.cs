using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VehicleMasterNew
{
    public int? Id { get; set; }

    public int Serialno { get; set; }

    public string BranchCode { get; set; } = null!;

    public string VehicleNo { get; set; } = null!;

    public string VehicleOwnerName { get; set; } = null!;

    public string? OwnerAddress { get; set; }

    public string? PlaceOfRegis { get; set; }

    public string? ChasisNo { get; set; }

    public string? EngineNo { get; set; }

    public string? Vehiclecategory { get; set; }

    public string? VehMake { get; set; }

    public string? VehicleModel { get; set; }

    public string? VehBodyType { get; set; }

    public string? VehicleYear { get; set; }

    public int? YearOfRegis { get; set; }

    public string? ActualCapacity { get; set; }

    public int? CarringCap { get; set; }

    public string? Capacity { get; set; }

    public decimal? LadenWt { get; set; }

    public decimal? UnladenWt { get; set; }

    public string? TaxPlace { get; set; }

    public string? TaxTokenNo { get; set; }

    public DateOnly? TaxFromDate { get; set; }

    public DateOnly? TaxExpiryDate { get; set; }

    public string? InsurCompany { get; set; }

    public string? InsurType { get; set; }

    public string? InsurPolicyNo { get; set; }

    public string? InsurCertNo { get; set; }

    public decimal? InsurAmount { get; set; }

    public DateOnly? InsuranceStart { get; set; }

    public DateOnly? InsuranceExpiry { get; set; }

    public DateOnly? FitnessFromDate { get; set; }

    public DateOnly? FitnessExpiryDate { get; set; }

    public string? PermitNo { get; set; }

    public DateOnly? PermitDate { get; set; }

    public string? PermitType { get; set; }

    public DateOnly? PermitExpiryDate { get; set; }

    public string? Status { get; set; }

    public string? Isactive { get; set; }

    public string? BlackListed { get; set; }

    public string? Sold { get; set; }

    public string? VendorCode { get; set; }

    public string? Ownerpanno { get; set; }

    public string? VehicleSize { get; set; }

    public decimal? Length { get; set; }

    public decimal? Width { get; set; }

    public decimal? Height { get; set; }

    public decimal? VolumeCbm { get; set; }

    public string? VehicleType { get; set; }

    public string? MobileNo { get; set; }

    public string? Uom { get; set; }

    public decimal? UomRate { get; set; }

    public string VehicleassignedTo { get; set; } = null!;

    public string? GpsProvider { get; set; }

    public string? GpsNo { get; set; }

    public int? NoOfFittedTyre { get; set; }

    public int? NoOfStapney { get; set; }

    public string? FastagCo { get; set; }

    public string? FastagNo { get; set; }

    public string? EmissionStage { get; set; }

    public string? PucNo { get; set; }

    public DateOnly? PucExpDate { get; set; }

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

    public decimal? GroundClearenceMm { get; set; }

    public string? TyreSize { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? ModifyBy { get; set; }

    public string? PermitFilePath { get; set; }

    public string? InsauranceFilePath { get; set; }

    public string? VehicleRcfilePath { get; set; }

    public string? FitnessFilePath { get; set; }

    public string? PollutionFilePath { get; set; }
}
