using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BusinessEstimate
{
    public string EmpId { get; set; } = null!;

    public string? CustCode { get; set; }

    public string? FromBrn { get; set; }

    public string? ToBrn { get; set; }

    public string? Service { get; set; }

    public decimal? Rate { get; set; }

    public long? BusinessPotential { get; set; }
}
