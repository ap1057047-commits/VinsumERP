using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerCft
{
    public string? Branch { get; set; }

    public double? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public double? Cft { get; set; }

    public double? CftNew { get; set; }

    public double? CftNew2 { get; set; }
}
