using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RentMasterAccount
{
    public int RentAgreementId { get; set; }

    public int FinancialYear { get; set; }

    public string BranchCode { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string RentOwnerName { get; set; } = null!;

    public long? MobNo { get; set; }

    public DateOnly FromDate { get; set; }

    public DateOnly ToDate { get; set; }

    public string? PanNo { get; set; }

    public string? Gstin { get; set; }

    public string Status { get; set; } = null!;

    public decimal? RentAmt { get; set; }

    public decimal? Cgst { get; set; }

    public decimal? Sgst { get; set; }

    public decimal? Igst { get; set; }

    public decimal? NettAmount { get; set; }

    public decimal? Tds { get; set; }

    public decimal? NettPayableAmount { get; set; }

    public decimal? SecurityDepositAmt { get; set; }

    public string? TenureType { get; set; }

    public string? ChequeNo { get; set; }

    public DateOnly? ChequeDt { get; set; }

    public string? DocPath { get; set; }

    public int? YrlyRentIncr { get; set; }

    public string? Area { get; set; }

    public string? AudUser { get; set; }

    public DateTime? AudDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
