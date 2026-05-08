using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class OprRouteHeaderBak
{
    public string RouteNo { get; set; } = null!;

    public string RouteName { get; set; } = null!;

    public string RouteType { get; set; } = null!;

    public string OriginHub { get; set; } = null!;

    public string DestHub { get; set; } = null!;

    public string ActiveStatus { get; set; } = null!;

    public string? PositionVehicle { get; set; }

    public decimal? TotalKm { get; set; }

    public int? TotalTt { get; set; }

    public string? ViaLoc { get; set; }

    public int? Srno { get; set; }
}
