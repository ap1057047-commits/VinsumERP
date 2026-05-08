using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmSrmServiceType
{
    public int DivCode { get; set; }

    public string? CostType { get; set; }

    public int? SrNo { get; set; }

    public int? ServiceCode { get; set; }

    public string? ServiceDesc { get; set; }

    public string? BranchFlag { get; set; }

    public string? Status { get; set; }

    public string? AudUser { get; set; }

    public string? AudBranch { get; set; }

    public DateTime? AudDate { get; set; }
}
