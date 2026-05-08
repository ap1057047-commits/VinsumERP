using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AtAssetTransDtl
{
    public int? ReqNo { get; set; }

    public DateTime? ReqDate { get; set; }

    public int? ItemCode { get; set; }

    public int ItemQnty { get; set; }

    public int ItemRate { get; set; }

    public int ItemTotal { get; set; }

    public int L1ItemQnty { get; set; }

    public int L1ItemRate { get; set; }

    public int L1ItemTotal { get; set; }

    public int L2ItemQnty { get; set; }

    public int L2ItemRate { get; set; }

    public int L2ItemTotal { get; set; }

    public string ItemProcerement { get; set; } = null!;

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? BranchCode { get; set; }
}
