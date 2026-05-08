using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class NationalEngTrackingApilog
{
    public long SrNo { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public DateTime? CreateOn { get; set; }
}
