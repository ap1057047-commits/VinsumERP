using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class HrmSalaryNetPayment
{
    public string? Emplid { get; set; }

    public string? EmpName { get; set; }

    public string? BranchCode { get; set; }

    public int? CompanyCode { get; set; }

    public int? BusinessUnitCode { get; set; }

    public decimal? GrossSalary { get; set; }

    public decimal? TotalDeduction { get; set; }

    public decimal? NetSalary { get; set; }

    public decimal? OtherAdvance { get; set; }

    public decimal? TotalSalary { get; set; }

    public string? PaidFlag { get; set; }

    public string? PayMode { get; set; }

    public string? BankAccountNo { get; set; }

    public string? BankBranch { get; set; }

    public string? BankIfscCode { get; set; }

    public int? ChequeNo { get; set; }

    public DateOnly? ChequeDate { get; set; }

    public DateOnly? PayDate { get; set; }

    public string? EmpStatus { get; set; }

    public int? LoaNo { get; set; }

    public DateOnly? LoaDate { get; set; }

    public int? CbsSummaryNo { get; set; }

    public DateOnly? CbsSummaryDate { get; set; }

    public int? Month { get; set; }

    public int? Year { get; set; }

    public DateOnly? TransferDate { get; set; }

    public string? AudUser { get; set; }

    public string? CalId { get; set; }
}
