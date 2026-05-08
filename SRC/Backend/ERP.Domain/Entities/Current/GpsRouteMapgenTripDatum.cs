using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GpsRouteMapgenTripDatum
{
    public string RouteId { get; set; } = null!;

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }
}
