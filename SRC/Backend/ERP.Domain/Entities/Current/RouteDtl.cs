using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RouteDtl
{
    public double? SerialNo { get; set; }

    public string? RouteId { get; set; }

    public string? ViaPoint { get; set; }

    public string? CompanyBranch { get; set; }
}
