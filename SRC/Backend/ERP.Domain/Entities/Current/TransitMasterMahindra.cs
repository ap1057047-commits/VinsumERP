using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TransitMasterMahindra
{
    public string? FromZone { get; set; }

    public string? ToZone { get; set; }

    public int? Days { get; set; }
}
