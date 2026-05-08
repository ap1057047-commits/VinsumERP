using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerInvalidGstin
{
    public int? CustomerCode { get; set; }

    public string? Gstin { get; set; }
}
