using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinGlDebitNote23122020
{
    public string? DebitNoteNo { get; set; }

    public int? FinancialYear { get; set; }

    public string? BranchCode { get; set; }

    public string? DocType { get; set; }

    public string? DocStatus { get; set; }

    public string? DocNo { get; set; }

    public DateOnly? DebitNoteDate { get; set; }

    public string? SupplierCode { get; set; }

    public string? SupplierName { get; set; }

    public int? DebitNoteAmount { get; set; }

    public decimal? Cgst { get; set; }

    public decimal? Sgst { get; set; }

    public decimal? Igst { get; set; }

    public string? Remarks { get; set; }

    public string? InvoiceNo { get; set; }

    public DateOnly? InvoiceDate { get; set; }

    public decimal? InvoiceAmount { get; set; }

    public DateOnly? EntryDate { get; set; }

    public string? ReqId { get; set; }

    public int? DocRefNo { get; set; }

    public DateOnly? DocRefDate { get; set; }

    public decimal? Cess { get; set; }

    public string? Status { get; set; }

    public string? EntryBy { get; set; }

    public string? ApprovedBy { get; set; }

    public DateTime? ApprovedDate { get; set; }
}
