using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtLorry
{
    public int? DivCode { get; set; }

    public string BranchBranchCode { get; set; } = null!;

    public string RegisNo { get; set; } = null!;

    public string ChasisNo { get; set; } = null!;

    public string? EngineNo { get; set; }

    public string? MnfYear { get; set; }

    public string? TruckModel { get; set; }

    public string? Make { get; set; }

    public string? Sold { get; set; }

    public DateOnly? TaxExpiryDate { get; set; }

    public string? TaxTokenNo { get; set; }

    public string? TaxPlace { get; set; }

    public DateOnly? FitnessExpiryDate { get; set; }

    public string? OwnershipCat { get; set; }

    public string? BodyType { get; set; }

    public string? FleetNo { get; set; }

    public decimal? LadenWeight { get; set; }

    public decimal? UnladenWeight { get; set; }

    public decimal? FleetLength { get; set; }

    public decimal? FleetBreadth { get; set; }

    public decimal? FleetHeight { get; set; }

    public string? Tarpaulin { get; set; }

    public string? BlackListed { get; set; }

    public decimal? GarantyWeight { get; set; }

    public string? InsurHolder { get; set; }

    public string? InsurPolicyNo { get; set; }

    public string? InsurType { get; set; }

    public decimal? InsurAmount { get; set; }

    public DateOnly? InsurFromDate { get; set; }

    public DateOnly? InsurToDate { get; set; }

    public DateOnly? TaxFromDate { get; set; }

    public DateOnly? FitnessFromDate { get; set; }

    public string? LorryType { get; set; }

    public decimal? NoOfFittedTyre { get; set; }

    public decimal? NoOfStapney { get; set; }

    public int? OpeningKm { get; set; }

    public DateOnly? PurchaseOrHiredate { get; set; }

    public string? Manufacture { get; set; }

    public string? PlaceOfRegdn { get; set; }

    public string? VehicleType { get; set; }

    public string? VehicleSubType { get; set; }

    public DateOnly? PucExpire { get; set; }

    public string? Fabricator { get; set; }

    public decimal? InnerHeight { get; set; }

    public decimal? InnerBreadth { get; set; }

    public decimal? InnerLength { get; set; }

    public string? TaxIssuePlace { get; set; }

    public decimal? InsurPremiAmt { get; set; }

    public string? RegAt { get; set; }

    public string MonthlyTrip { get; set; } = null!;

    public string? DocAlert { get; set; }

    public string? DocLock { get; set; }

    public string? AudUser { get; set; }

    public DateOnly? AudDate { get; set; }

    public string? LastUpdUser { get; set; }

    public DateOnly? LastUpdDate { get; set; }
}
