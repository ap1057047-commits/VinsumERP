using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PodCoddispatchHistory
{
    public int? Sno { get; set; }

    public int? Docketno { get; set; }

    public DateOnly? Bookingdate { get; set; }

    public string? Bookingbasis { get; set; }

    public string? Referenceno { get; set; }

    public string? Type { get; set; }

    public string? ResendStatus { get; set; }

    public string? Remarks { get; set; }
}
