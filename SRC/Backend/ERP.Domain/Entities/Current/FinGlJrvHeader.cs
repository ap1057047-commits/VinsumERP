using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinGlJrvHeader
{
    public int FinancialYear { get; set; }

    public string BranchCode { get; set; } = null!;

    public string DocType { get; set; } = null!;

    public DateOnly DocDate { get; set; }

    public int DocNo { get; set; }

    public int? DocMonth { get; set; }

    public string? DocRef { get; set; }

    public string? PayMode { get; set; }

    public string? PaidReceivedFrom { get; set; }

    public string? ApprovedBy { get; set; }

    public string? ApprovalFlag { get; set; }

    public DateOnly? ApprovalDate { get; set; }

    public string? CertifiedBy { get; set; }

    public string? CertifiedFlag { get; set; }

    public DateOnly? CertifiedDate { get; set; }

    public string EntryBy { get; set; } = null!;

    public DateTime EntryDate { get; set; }

    public string? AdminRemarks { get; set; }

    public string DocStatus { get; set; } = null!;

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? ReversEntry { get; set; }

    public decimal? TotalDebit { get; set; }

    public decimal? TotalCredit { get; set; }

    public string? DocPath { get; set; }

    public virtual ICollection<FinGlJrvLine> FinGlJrvLines { get; set; } = new List<FinGlJrvLine>();
}
