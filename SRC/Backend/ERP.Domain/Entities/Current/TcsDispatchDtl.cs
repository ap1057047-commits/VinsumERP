using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TcsDispatchDtl
{
    public int Srno { get; set; }

    public int? Referenceno { get; set; }

    public int? TcsNo { get; set; }

    public string? Status { get; set; }

    public string? Remarks { get; set; }
}
