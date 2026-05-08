using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerControllingBranch
{
    public string? CustomerName { get; set; }

    public double? CustomerCode { get; set; }

    public string? ControllingBranch { get; set; }

    public string? Zone { get; set; }
}
