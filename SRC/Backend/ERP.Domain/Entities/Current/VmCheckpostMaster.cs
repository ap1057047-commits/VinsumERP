using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VmCheckpostMaster
{
    public decimal? CpNo { get; set; }

    public string? CpState { get; set; }

    public string? CpName { get; set; }

    public string? CpLocation { get; set; }

    public string? CpType { get; set; }

    public decimal? RateTeLcv { get; set; }

    public decimal? RateTeHcv { get; set; }

    public decimal? RateTeMa { get; set; }

    public decimal? RateTcLcv { get; set; }

    public decimal? RateTcHcv { get; set; }

    public decimal? RateTcMa { get; set; }

    public decimal? RateMcLcv { get; set; }

    public decimal? RateMcHcv { get; set; }

    public decimal? RateMcMa { get; set; }

    public string? IsValid { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public string? CreatedByBranch { get; set; }

    public string? CreatedByUser { get; set; }

    public DateOnly? CreatedOnDate { get; set; }
}
