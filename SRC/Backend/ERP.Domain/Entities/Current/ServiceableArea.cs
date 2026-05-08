using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ServiceableArea
{
    public string? AreaName { get; set; }

    public string? OfficeName { get; set; }

    public double? Pincode { get; set; }

    public string? BranchCode { get; set; }
}
