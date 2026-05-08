using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PaymentAllocationBkp
{
    public int Id { get; set; }

    public string BranchCode { get; set; } = null!;

    public decimal MrNo { get; set; }

    public DateTime MrDate { get; set; }

    public string CustomerBranch { get; set; } = null!;

    public decimal CustomerCode { get; set; }

    public decimal AllocatedAmount { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
