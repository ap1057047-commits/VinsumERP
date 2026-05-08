using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GstPayment
{
    public int? FinancialYear { get; set; }

    public string? BranchCode { get; set; }

    public string? Month { get; set; }

    public int? Year { get; set; }

    public decimal? Cgst { get; set; }

    public decimal? Sgst { get; set; }

    public decimal? Igst { get; set; }

    public decimal? Cess { get; set; }

    public string? Status { get; set; }

    public string? Narration { get; set; }

    public string? FinaliazeFlag { get; set; }

    public string? EntryBy { get; set; }

    public DateTime? EntryDate { get; set; }
}
