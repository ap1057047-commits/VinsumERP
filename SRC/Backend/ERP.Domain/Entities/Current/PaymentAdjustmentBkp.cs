using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PaymentAdjustmentBkp
{
    public int Id { get; set; }

    public string BranchCode { get; set; } = null!;

    public decimal MrNo { get; set; }

    public DateTime MrDate { get; set; }

    public string CustomerBranch { get; set; } = null!;

    public decimal CustomerCode { get; set; }

    public DateTime AdjustmentDate { get; set; }

    public decimal GroupInvNumber { get; set; }

    public string InvoiceBranch { get; set; } = null!;

    public DateOnly InvoiceDate { get; set; }

    public string InvoiceType { get; set; } = null!;

    public decimal InvoiceAmount { get; set; }

    public decimal AdjustedAmount { get; set; }

    public decimal TotalDeduction { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
