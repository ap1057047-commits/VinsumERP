using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EwayBillsApiErrorHistory
{
    public string? Massage { get; set; }

    public string? EwbNo { get; set; }

    public DateTime? ExecutionTime { get; set; }
}
