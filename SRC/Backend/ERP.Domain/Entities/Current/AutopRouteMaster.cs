using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AutopRouteMaster
{
    public string? RouteNo { get; set; }

    public string? RouteDesc { get; set; }

    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public string? PassingLocation { get; set; }

    public double? Kms { get; set; }

    public int? TransitHrs { get; set; }

    public int? SeqNo { get; set; }

    public string? CompanyBranch { get; set; }

    public string? Longitude { get; set; }

    public string? Lattitude { get; set; }

    public string? BranchCode { get; set; }
}
