using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class LoaSummary
{
    public string BranchCode { get; set; } = null!;

    public DateOnly LoaFromDate { get; set; }

    public DateOnly LoaToDate { get; set; }

    public int LoaNo { get; set; }

    public double LoaBankOpening { get; set; }

    public double? LoaBankClosing { get; set; }

    public decimal LoaCashReceipt { get; set; }

    public decimal LoaCashPayment { get; set; }

    public decimal LoaBankReceipt { get; set; }

    public decimal LoaBankPayment { get; set; }

    public double LoaCashClosing { get; set; }

    public double? LoaCashOpening { get; set; }

    public string ApprovalFlag { get; set; } = null!;

    public DateOnly? ApprovalDate { get; set; }

    public string? ApprovalEmpCode { get; set; }

    public string? Flag { get; set; }
}
