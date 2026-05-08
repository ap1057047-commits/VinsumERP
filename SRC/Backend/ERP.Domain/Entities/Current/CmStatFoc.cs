using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmStatFoc
{
    public long Dwbid { get; set; }

    public string? LastUpdUser { get; set; }

    public DateOnly? LastUpdDate { get; set; }
}
