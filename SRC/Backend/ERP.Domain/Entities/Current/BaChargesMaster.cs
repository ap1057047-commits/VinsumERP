using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BaChargesMaster
{
    public string? ServiceType { get; set; }

    public double? FromWt { get; set; }

    public double? ToWt { get; set; }

    public decimal? Rate { get; set; }

    public string? ChargesType { get; set; }

    public int Id { get; set; }
}
