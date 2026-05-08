using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CreditMaster
{
    public string? Branch { get; set; }

    public string? CustomerName { get; set; }

    public double? CustomerCode { get; set; }

    public double? CreditPeriod { get; set; }
}
