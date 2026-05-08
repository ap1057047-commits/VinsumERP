using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class OprRouteLinesBak2
{
    public string RouteNo { get; set; } = null!;

    public string RouteBranch { get; set; } = null!;

    public string ActiveStatus { get; set; } = null!;

    public string? TransiStan { get; set; }

    public int? Kms { get; set; }

    public int? Transtime { get; set; }
}
