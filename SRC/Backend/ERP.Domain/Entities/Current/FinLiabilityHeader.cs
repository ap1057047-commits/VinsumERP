using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinLiabilityHeader
{
    public int FinancialYear { get; set; }

    public string BranchCode { get; set; } = null!;

    public string LiabilityId { get; set; } = null!;

    public DateOnly LiabilityDate { get; set; }

    public string LiabilityType { get; set; } = null!;

    public string SupplierId { get; set; } = null!;

    public string? LiabilityRefNo { get; set; }

    public DateOnly? LiabilityRefDate { get; set; }

    public string? InvoiceRefNo { get; set; }

    public DateOnly? InvoiceRefDate { get; set; }

    public decimal? TotalInvoiceAmount { get; set; }

    public decimal? TotalDeduction { get; set; }

    public decimal? TotalStaxAmount { get; set; }

    public decimal? TotalTdsAmount { get; set; }

    public decimal? TotalOtherAmount { get; set; }

    public string? ServiceType { get; set; }

    public string? TdsReference { get; set; }

    public decimal? TdsRate { get; set; }

    public decimal? Kkcess { get; set; }

    public decimal? Sbcess { get; set; }

    public string? PrepayAllowed { get; set; }

    public decimal? MaxPrepayAmount { get; set; }

    public string? PaymentBranch { get; set; }

    public string? PaymentFlag { get; set; }

    public DateOnly? PaymentDate { get; set; }

    public string? PaidTo { get; set; }

    public decimal? PaymentAmount { get; set; }

    public int? DocNo { get; set; }

    public DateOnly? DocDate { get; set; }

    public int? DayBookId { get; set; }

    public string? DayBookBranch { get; set; }

    public DateOnly? DayBookDate { get; set; }

    public int? CbsNo { get; set; }

    public DateOnly? CbsFromDate { get; set; }

    public DateOnly? CbsToDate { get; set; }

    public string? LiabilityApprovedBy { get; set; }

    public DateOnly? LiabilityApprovedDate { get; set; }

    public string DocStatus { get; set; } = null!;

    public string? AdminRemarks { get; set; }

    public string? EntryBy { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public decimal? Cgst { get; set; }

    public decimal? Sgst { get; set; }

    public decimal? Igst { get; set; }

    public string? ReverseGst { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? LiabilityAccount { get; set; }

    public decimal? Advadj { get; set; }

    public virtual ICollection<FinLiabilityLine> FinLiabilityLines { get; set; } = new List<FinLiabilityLine>();
}
