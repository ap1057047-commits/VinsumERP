using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VmVehKmplMaster
{
    public string? VehMake { get; set; }

    public string? VehModel { get; set; }

    public string? VehBodyType { get; set; }

    public decimal? KmplUnladenU5yrs { get; set; }

    public decimal? KmplLadenU5yrs { get; set; }

    public decimal? KmplUnladenG5yrs { get; set; }

    public decimal? KmplLadenG5yrs { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public string? CreatedByBranch { get; set; }

    public string? CreatedByUser { get; set; }

    public DateOnly? CreatedOnDate { get; set; }
}
