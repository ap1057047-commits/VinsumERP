using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GpsRouteAxpressDetail
{
    public int? SerialNo { get; set; }

    public string? RouteId { get; set; }

    public string? ViaPoint { get; set; }

    public string? CompanyBranch { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string? BranchCode { get; set; }
}
