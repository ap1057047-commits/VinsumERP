using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RentModule
{
    public int RentId { get; set; }

    public string? AgreementNo { get; set; }

    public string? BranchCode { get; set; }

    public int? OwnerCode { get; set; }

    public string? OwnerName { get; set; }

    public string? Location { get; set; }

    public DateOnly? AgreementFrom { get; set; }

    public DateOnly? AgreementTo { get; set; }

    public string? AgreementDocument { get; set; }

    public decimal? Area { get; set; }

    public decimal? Rate { get; set; }

    public decimal? TotalRent { get; set; }

    public decimal? GstRate { get; set; }

    public decimal? Tds { get; set; }

    public decimal? TotalPayableAmount { get; set; }

    public decimal? SecurityDepositAmount { get; set; }

    public string? ChequeRefNo { get; set; }

    public DateOnly? SecurityPaymentDate { get; set; }

    public int? YrlyRentInc { get; set; }

    public int? IncrementPeriod { get; set; }

    public string? Note { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateOnly? ModifiedOn { get; set; }

    public int? IsDeleted { get; set; }
}
