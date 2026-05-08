using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GpsRouteMapgenHeader
{
    public string? RouteId { get; set; }

    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public int? Distance { get; set; }

    public decimal? Duration { get; set; }

    public string? RouteType { get; set; }
}
