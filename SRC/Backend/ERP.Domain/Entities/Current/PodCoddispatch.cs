using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PodCoddispatch
{
    public int Sno { get; set; }

    public long? Docketno { get; set; }

    public DateOnly Bookingdate { get; set; }

    public string? Bookingbasis { get; set; }

    public int Referenceno { get; set; }

    public string Type { get; set; } = null!;

    public string? ResendStatus { get; set; }

    public string? Remarks { get; set; }
}
