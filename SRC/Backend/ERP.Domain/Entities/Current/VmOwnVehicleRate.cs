using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VmOwnVehicleRate
{
    public string? VehMake { get; set; }

    public string? VehModel { get; set; }

    public string? VehBodyType { get; set; }

    public decimal? Rate { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public string? CreatedByBranch { get; set; }

    public string? CreatedByUser { get; set; }

    public DateOnly? CreatedOnDate { get; set; }
}
