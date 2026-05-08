using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Part10
{
    public string Part { get; set; } = null!;

    public string Rec { get; set; } = null!;

    public string? Supl { get; set; }
}
