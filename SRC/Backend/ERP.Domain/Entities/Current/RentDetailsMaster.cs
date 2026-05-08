using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RentDetailsMaster
{
    public int FinancialYear { get; set; }

    public int RentAgreementId { get; set; }

    public string BranchCode { get; set; } = null!;

    public string BranchAddress { get; set; } = null!;

    public string OwnerCode { get; set; } = null!;

    public string OwnerName { get; set; } = null!;

    public string? MobNo { get; set; }

    public DateTime Fromdate { get; set; }

    public DateTime Todate { get; set; }

    public decimal? RentAmt { get; set; }

    public decimal? Cgst { get; set; }

    public decimal? Sgst { get; set; }

    public decimal? Igst { get; set; }

    public decimal? Tds { get; set; }

    public decimal? SecurityDepositAmt { get; set; }

    public decimal? NettAmount { get; set; }

    public decimal? NettPayableAmount { get; set; }

    public string? ChequeNo { get; set; }

    public DateOnly? ChequeDt { get; set; }

    public string? DocPath { get; set; }

    public int? YrlyRentIncr { get; set; }

    public string Status { get; set; } = null!;

    public string? TenureType { get; set; }

    public string? Area { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
