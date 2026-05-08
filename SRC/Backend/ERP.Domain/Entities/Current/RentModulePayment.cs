using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RentModulePayment
{
    public int PaymentId { get; set; }

    public string? AgreementNo { get; set; }

    public string? BranchCode { get; set; }

    public string? OwnerCode { get; set; }

    public string? OwnerName { get; set; }

    public string? Location { get; set; }

    public DateTime? PaymentFromDate { get; set; }

    public DateTime? PaymentToDate { get; set; }

    public DateTime? PaymentDate { get; set; }

    public decimal? Area { get; set; }

    public decimal? Rate { get; set; }

    public decimal? TotalRent { get; set; }

    public decimal? GstRate { get; set; }

    public decimal? Tds { get; set; }

    public decimal? TotalPayableAmount { get; set; }

    public string? Note { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedDate { get; set; }

    public string? MofifiedBy { get; set; }

    public DateOnly? ModifiedDate { get; set; }

    public int? IsDeleted { get; set; }
}
