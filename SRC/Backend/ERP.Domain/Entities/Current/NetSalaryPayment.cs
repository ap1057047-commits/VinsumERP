using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class NetSalaryPayment
{
    public string Emplid { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string BranchCode { get; set; } = null!;

    public int? GrossSalary { get; set; }

    public int? TotalDeduction { get; set; }

    public int? NetSalary { get; set; }

    public int? OtherAdvance { get; set; }

    public int? TotalSalary { get; set; }

    public int? Month { get; set; }

    public int? Year { get; set; }

    public string? PayMode { get; set; }

    public string? BankDetail { get; set; }

    public string? PayType { get; set; }

    public string? ChequeNo { get; set; }

    public DateOnly? ChequeDate { get; set; }

    public string EntryBy { get; set; } = null!;

    public DateTime EntryDate { get; set; }

    public string? Status { get; set; }

    public string? DocRef { get; set; }
}
