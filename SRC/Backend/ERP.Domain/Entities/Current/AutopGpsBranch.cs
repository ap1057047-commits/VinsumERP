using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AutopGpsBranch
{
    public string? BranchCode { get; set; }

    public string? BranchName { get; set; }

    public string? BranchAddress { get; set; }

    public string? BranchCity { get; set; }

    public string? BranchState { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string? BranchEmail { get; set; }

    public string? CcEmail { get; set; }
}
