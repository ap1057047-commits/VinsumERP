using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmSmmService
{
    public string? ServiceCode { get; set; }

    public string? ServiceDesc { get; set; }

    public int? SrNo { get; set; }

    public string? CostType { get; set; }

    public string? Status { get; set; }

    public string? PurchaseOrderReq { get; set; }

    public string? AdvanceAllowed { get; set; }

    public string? DepositReq { get; set; }

    public string? AudUser { get; set; }

    public string? AudBranch { get; set; }

    public DateOnly? AudDate { get; set; }
}
