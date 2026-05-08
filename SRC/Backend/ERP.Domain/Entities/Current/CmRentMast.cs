using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmRentMast
{
    public string? BranchCode { get; set; }

    public string? PanNo { get; set; }

    public string? Gstin { get; set; }

    public string? RentOwner { get; set; }

    public string? Address { get; set; }

    public string? ContactPerson { get; set; }

    public double? MobNo { get; set; }

    public DateTime? ValidFrom { get; set; }

    public DateTime? ValidTo { get; set; }

    public string? YrlyRentIncr { get; set; }

    public double? RentAmt { get; set; }

    public double? Cgst { get; set; }

    public double? Sgst { get; set; }

    public string? Igst { get; set; }

    public double? Tds { get; set; }

    public double? SecurityDepositAmt { get; set; }

    public string? RentFor { get; set; }

    public double? NettAmount { get; set; }

    public string? NettPayableAmount { get; set; }

    public string? ChequeNo { get; set; }

    public string? ChequeDt { get; set; }

    public string? DocPath { get; set; }

    public string? Valid { get; set; }

    public string? LedgerCode { get; set; }

    public string? AudUser { get; set; }

    public string? AudDate { get; set; }

    public string? LastUpdUser { get; set; }

    public string? LastUpdDatee { get; set; }

    public int Id { get; set; }
}
