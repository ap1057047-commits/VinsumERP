using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PkgAutoMailErrorHistory
{
    public string? Error { get; set; }

    public DateTime? ErrDatetime { get; set; }
}
