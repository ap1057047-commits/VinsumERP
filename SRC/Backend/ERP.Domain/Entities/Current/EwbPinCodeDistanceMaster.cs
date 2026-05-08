using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EwbPinCodeDistanceMaster
{
    public int? FromPinCode { get; set; }

    public int? ToPinCode { get; set; }

    public int? DistanceValue { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? ApiType { get; set; }
}
