using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Rackmaster
{
    public string? BrCode { get; set; }

    public string? Rackcode { get; set; }

    public string Valid { get; set; } = null!;
}
