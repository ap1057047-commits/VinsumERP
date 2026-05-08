using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VmDriverPayRate
{
    public string? VehMake { get; set; }

    public string? VehModel { get; set; }

    public string? VehBodyType { get; set; }

    public string? RateUom { get; set; }

    public decimal? Rate { get; set; }

    public decimal? DriverRateUnladen { get; set; }

    public decimal? DriverRateLaden { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public string? CreatedByBranch { get; set; }

    public string? CreatedByUser { get; set; }

    public DateTime? CreatedOnDate { get; set; }
}
