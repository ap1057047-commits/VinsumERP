using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FatInvUom
{
    public int? DivCode { get; set; }

    public int? Srno { get; set; }

    public string? UomCode { get; set; }

    public string? UomDtl { get; set; }

    public string? Valid { get; set; }
}
