using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerSalesTarget
{
    public string? Branch { get; set; }

    public int? ShipperCode { get; set; }

    public decimal? MonthlyWeightTaget { get; set; }
}
