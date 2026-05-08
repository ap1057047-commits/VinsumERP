using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AtAssetItem
{
    public int GroupId { get; set; }

    public int SubGroupId { get; set; }

    public int ItemCode { get; set; }

    public string ItemDesc { get; set; } = null!;

    public string Valid { get; set; } = null!;

    public string BranchFlag { get; set; } = null!;

    public int CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? Remark { get; set; }

    public string? HsnCode { get; set; }

    public double? Cgst { get; set; }

    public double? Sgst { get; set; }

    public double? Igst { get; set; }
}
