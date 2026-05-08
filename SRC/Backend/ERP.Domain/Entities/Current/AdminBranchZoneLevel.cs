using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AdminBranchZoneLevel
{
    public decimal Id { get; set; }

    public string? BranchCode { get; set; }

    public string? BranchName { get; set; }

    public string? NewZone { get; set; }

    public string? NewZoneName { get; set; }

    public string? Level1 { get; set; }

    public string? Level2 { get; set; }

    public string? Level3 { get; set; }

    public string? Level4 { get; set; }

    public string? Status { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
