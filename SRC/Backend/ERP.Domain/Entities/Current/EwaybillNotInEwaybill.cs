using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EwaybillNotInEwaybill
{
    public string? EwbNo { get; set; }

    public DateTime? EwbDate { get; set; }

    public DateTime? ValidUpto { get; set; }
}
