using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AtAssetTransHeader
{
    public int? ReqNo { get; set; }

    public DateTime? ReqDate { get; set; }

    public string? BranchCode { get; set; }

    public int? ReqUser { get; set; }

    public int? L1Aprv { get; set; }

    public DateTime? L1Apdt { get; set; }

    public int? L2Aprv { get; set; }

    public DateTime? L2Apdt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? RejectStatus { get; set; }
}
