using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DistanceMaster
{
    public int Id { get; set; }

    public string? FromStation { get; set; }

    public string? ToStation { get; set; }

    public double? Distance { get; set; }
}
