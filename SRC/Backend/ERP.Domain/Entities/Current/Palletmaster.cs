using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Palletmaster
{
    public string? BrCode { get; set; }

    public string? Palletcode { get; set; }

    public string Valid { get; set; } = null!;
}
