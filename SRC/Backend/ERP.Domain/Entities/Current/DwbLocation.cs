using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DwbLocation
{
    public string? Location { get; set; }

    public int Dwbno { get; set; }

    public DateTime? InDate { get; set; }

    public string Status { get; set; } = null!;

    public int? OutManifest { get; set; }
}
