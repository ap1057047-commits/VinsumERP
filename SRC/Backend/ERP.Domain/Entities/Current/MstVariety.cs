using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MstVariety
{
    public int VarietyId { get; set; }

    public string? VarietyName { get; set; }

    public bool? Isactive { get; set; }
}
