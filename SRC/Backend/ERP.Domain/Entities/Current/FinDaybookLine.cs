using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinDaybookLine
{
    public int FinacialYear { get; set; }

    public string BranchCode { get; set; } = null!;

    public int DaybookId { get; set; }

    public DateOnly DaybookFromDate { get; set; }

    public DateOnly DaybooksTodate { get; set; }

    public string DocType { get; set; } = null!;

    public DateOnly DocDate { get; set; }

    public int DocNo { get; set; }

    public int DocMonth { get; set; }

    public string? DocRef { get; set; }

    public int DocSerialNo { get; set; }

    public string PayMode { get; set; } = null!;

    public string AccountCode { get; set; } = null!;

    public string? AccountingRef { get; set; }

    public decimal DebitAmount { get; set; }

    public decimal CreditAmount { get; set; }

    public string Narration { get; set; } = null!;

    public int? CbsNo { get; set; }

    public DateOnly? CbsFromDate { get; set; }

    public DateOnly? CbsToDate { get; set; }

    public int? CbsSerialNo { get; set; }

    public DateOnly? PayDate { get; set; }

    public string? ApprovedBy { get; set; }

    public string? ApprovalFlag { get; set; }

    public DateOnly? ApprovalDate { get; set; }

    public string? CertifiedBy { get; set; }

    public string? CertifiedFlag { get; set; }

    public DateOnly? CertifiedDate { get; set; }

    public string EntryBy { get; set; } = null!;

    public DateOnly EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateOnly? UpdateDate { get; set; }
}
