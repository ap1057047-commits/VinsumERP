using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtSrmServiceType
{
    public int? GroupSuppCode { get; set; }

    public string? PanNo { get; set; }

    public int DivCode { get; set; }

    public string? BranchCode { get; set; }

    public int SrNo { get; set; }

    public int ServiceCode { get; set; }

    public string? SupplierCode { get; set; }

    public DateOnly? ContractFromDate { get; set; }

    public DateOnly? ContractToDate { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? StateCode { get; set; }

    public int? PinCode { get; set; }

    public string? Country { get; set; }

    public int? StdCode { get; set; }

    public int? Telephone { get; set; }

    public int? MobileNo { get; set; }

    public string? EmailId { get; set; }

    public string? Gstin { get; set; }

    public string? PaymentHold { get; set; }

    public string? Status { get; set; }

    public string? TdsFlag { get; set; }

    public decimal? TdsRate { get; set; }

    public string? GstFlag { get; set; }

    public decimal? GstRate { get; set; }

    public string? GstinNo { get; set; }

    public int? CreditDays { get; set; }

    public string? AudUser { get; set; }

    public string? AudBranch { get; set; }

    public DateOnly? AudDate { get; set; }

    public string? LastUpdUser { get; set; }

    public string? LastUpdBranch { get; set; }

    public DateOnly? LastUpdDate { get; set; }
}
