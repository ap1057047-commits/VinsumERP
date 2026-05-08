using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PackagingFlowMaster
{
    public int Srno { get; set; }

    public string? FromBranch { get; set; }

    public int? FromCustomer { get; set; }

    public string? ToBranch { get; set; }

    public int? ToCustomer { get; set; }

    public string? Kit { get; set; }

    public string? Part { get; set; }

    public int? ApproxFlowDays { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifyBy { get; set; }

    public DateTime? ModifyDate { get; set; }
}
