using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VendorVehicleAttachRequestDtl
{
    public int RequestNo { get; set; }

    public int VendorCode { get; set; }

    public string VehicleNo { get; set; } = null!;

    public string FromBranch { get; set; } = null!;

    public string ToBranch { get; set; } = null!;

    public DateOnly ValidFrom { get; set; }

    public DateOnly ValidUpto { get; set; }

    public int? Advance { get; set; }

    public int? Amount { get; set; }
}
