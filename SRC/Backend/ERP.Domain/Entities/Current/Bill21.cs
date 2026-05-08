using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Bill21
{
    public long GroupInvNumber { get; set; }

    public string Branch { get; set; } = null!;

    public DateOnly InvoiceDate { get; set; }

    public int CustomerCode { get; set; }

    public string CustomerName { get; set; } = null!;

    public double BillAmount { get; set; }

    public short Tax1 { get; set; }

    public byte? Column8 { get; set; }

    public short Tax2 { get; set; }

    public byte? _2 { get; set; }

    public double Tax3 { get; set; }

    public byte? _3 { get; set; }

    public double TotalAmount { get; set; }

    public string SubmissionDate { get; set; } = null!;

    public string BranchGstin { get; set; } = null!;

    public string CustomerGstin { get; set; } = null!;

    public int Sac { get; set; }

    public string BillVerify { get; set; } = null!;

    public double? OriginBillAmount { get; set; }

    public byte? DiscountAmount { get; set; }

    public string Description { get; set; } = null!;

    public string Rate { get; set; } = null!;

    public string Quantity { get; set; } = null!;

    public string CustInvNo { get; set; } = null!;
}
