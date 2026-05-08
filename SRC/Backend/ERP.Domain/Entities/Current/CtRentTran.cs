using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtRentTran
{
    public int OwnerId { get; set; }

    public string? BranchCode { get; set; }

    public string? RentOwner { get; set; }

    public string? InvoiceNo { get; set; }

    public DateOnly? InvoiceDate { get; set; }

    public string? InvoiceUpload { get; set; }

    public DateOnly? FromDt { get; set; }

    public DateOnly? ToDt { get; set; }

    public decimal? RentAmt { get; set; }

    public decimal? Tds { get; set; }

    public decimal? Cgst { get; set; }

    public decimal? Sgst { get; set; }

    public decimal? Igst { get; set; }

    public decimal? TotalRentAmt { get; set; }

    public string? AudUser { get; set; }

    public DateTime? AudDate { get; set; }

    public string? LastUpdUser { get; set; }

    public DateTime? LastUpdDate { get; set; }
}
