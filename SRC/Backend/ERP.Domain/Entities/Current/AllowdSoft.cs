using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AllowdSoft
{
    public string? SoftName { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
