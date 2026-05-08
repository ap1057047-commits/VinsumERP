using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EwaybillsHistory
{
    public string EwbNo { get; set; } = null!;

    public DateTime EwbDate { get; set; }

    public string Status { get; set; } = null!;

    public string GenGstin { get; set; } = null!;

    public string DocNo { get; set; } = null!;

    public DateTime DocDate { get; set; }

    public int DelPinCode { get; set; }

    public string DelStateCode { get; set; } = null!;

    public string DelPlace { get; set; } = null!;

    public DateTime? ValidUpto { get; set; }

    public int ExtendedTimes { get; set; }

    public string RejeectStatus { get; set; } = null!;

    public string AssignGstin { get; set; } = null!;

    public string? LatestConEway { get; set; }

    public int? ExtExe { get; set; }

    public DateTime? Firstvalidupto { get; set; }

    public DateTime? LastValiduptoUpdatedOn { get; set; }
}
