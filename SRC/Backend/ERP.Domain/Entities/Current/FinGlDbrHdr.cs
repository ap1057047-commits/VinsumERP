using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinGlDbrHdr
{
    public string? DbrId { get; set; }

    public string? DbrDesc { get; set; }

    public string? PositionFlag { get; set; }

    public string? DrCrFlg { get; set; }
}
