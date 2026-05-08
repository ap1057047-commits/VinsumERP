using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VmTollMaster
{
    public decimal? TollNoOwn { get; set; }

    public decimal? TollNoProvider { get; set; }

    public decimal? TollNoUlip { get; set; }

    public string? TollType { get; set; }

    public string? TagCash { get; set; }

    public string? TollName { get; set; }

    public string? TollNameProvider { get; set; }

    public string? TollNameUlip { get; set; }

    public string? Latitude { get; set; }

    public string? Longitude { get; set; }

    public string? TollState { get; set; }

    public string? NhNo { get; set; }

    public decimal? TollLocKm { get; set; }

    public string? SectionStrech { get; set; }

    public decimal? LcvRateOneside { get; set; }

    public decimal? LcvRateTwoside { get; set; }

    public decimal? HcvRateOneside { get; set; }

    public decimal? HcvRateTwoside { get; set; }

    public decimal? MaRateOneside { get; set; }

    public decimal? MaRateTwoside { get; set; }

    public decimal? LcvRateMonthly { get; set; }

    public decimal? HcvRateMonthly { get; set; }

    public decimal? MaRateMonthly { get; set; }

    public DateOnly? EffectFromDate { get; set; }

    public DateOnly? EffectToDate { get; set; }

    public string? IsValid { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public string? CreatedByBranch { get; set; }

    public string? CreatedByUser { get; set; }

    public DateOnly? CreatedOnDate { get; set; }
}
