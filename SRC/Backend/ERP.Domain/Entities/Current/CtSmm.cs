using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtSmm
{
    public string PanNo { get; set; } = null!;

    public long? ConsSuppCode { get; set; }

    public string? ConsSuppName { get; set; }

    public int DivCode { get; set; }

    public string BranchCode { get; set; } = null!;

    public string SupplierCode { get; set; } = null!;

    public string SupplierNamePan { get; set; } = null!;

    public string? SupplierNameNonpan { get; set; }

    public string? TanNo { get; set; }

    public DateOnly? ContractFromDate { get; set; }

    public string? CompanyType { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? StateCode { get; set; }

    public int? PinCode { get; set; }

    public string? Country { get; set; }

    public string? StdCode { get; set; }

    public string? Landline1 { get; set; }

    public string? Landline2 { get; set; }

    public string? FaxNo { get; set; }

    public string? MobileNo { get; set; }

    public string? EmailId { get; set; }

    public string? DealingPerson { get; set; }

    public string? ApprovalInd { get; set; }

    public string? ApprovedUser { get; set; }

    public DateOnly? ApprovalDate { get; set; }

    public string? ApprovalRemark { get; set; }

    public string? ServiceCode { get; set; }

    public string? AadharNo { get; set; }

    public string? PassportNo { get; set; }

    public string? Status { get; set; }

    public string? Blacklisted { get; set; }

    public string? BlacklistReason { get; set; }

    public string? AudUser { get; set; }

    public string? AudBranch { get; set; }

    public DateOnly? AudDate { get; set; }

    public string? AuditUser { get; set; }

    public string? AuditBranch { get; set; }

    public DateOnly? AuditDate { get; set; }
}
