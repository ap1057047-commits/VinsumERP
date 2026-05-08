using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CreditNoteHeaderAk
{
    public int Id { get; set; }

    public string BranchCode { get; set; } = null!;

    public decimal CreditNoteNo { get; set; }

    public DateTime CreditNoteDate { get; set; }

    public string InvoiceBranch { get; set; } = null!;

    public long InvoiceNumber { get; set; }

    public DateTime InvoiceDate { get; set; }

    public string InvoiceType { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string ApprovalFlag { get; set; } = null!;

    public string? ApprovedBy { get; set; }

    public DateTime? ApprovalDate { get; set; }

    public string? ApprovalRemarks { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public int? VoucherNo { get; set; }

    public int? CbsNo { get; set; }

    public DateOnly? CbsDate { get; set; }

    public string? NoteType { get; set; }

    public string? Reason { get; set; }

    public string? Remarks { get; set; }
}
