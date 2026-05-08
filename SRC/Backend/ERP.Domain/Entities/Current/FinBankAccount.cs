using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinBankAccount
{
    public string BranchCode { get; set; } = null!;

    public string BankName { get; set; } = null!;

    public string BankAccountCode { get; set; } = null!;

    public string BankAccountNo { get; set; } = null!;

    public string BankBranchName { get; set; } = null!;

    public string IfscCode { get; set; } = null!;

    public string BankAddress { get; set; } = null!;

    public string State { get; set; } = null!;

    public string City { get; set; } = null!;

    public string? Pincode { get; set; }

    public string? Country { get; set; }

    public string BankPhone1 { get; set; } = null!;

    public string? BankPhone2 { get; set; }

    public string BankEmail { get; set; } = null!;

    public string? ContactPersonName { get; set; }

    public string? ContactMobile { get; set; }

    public string? ContactEmail { get; set; }

    public string? ManagerName { get; set; }

    public string? ManagerMobile { get; set; }

    public string? ManagerEmail { get; set; }

    public DateTime OpenDate { get; set; }

    public DateTime? CloseDate { get; set; }

    public string? CreditLimit { get; set; }

    public string? GuaranteeAmount { get; set; }

    public string Signatory1 { get; set; } = null!;

    public string? Signatory2 { get; set; }

    public string? Signatory3 { get; set; }

    public string? Signatory4 { get; set; }

    public string? Signatory5 { get; set; }

    public string? JointAccount { get; set; }

    public string Status { get; set; } = null!;

    public string EntryBy { get; set; } = null!;

    public DateTime EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }
}
