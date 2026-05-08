using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtSrm
{
    public int? GroupSuppCode { get; set; }

    public string? GroupSuppName { get; set; }

    public string? PanNo { get; set; }

    public int DivCode { get; set; }

    public string BranchCode { get; set; } = null!;

    public string SuppName { get; set; } = null!;

    public string? TanNo { get; set; }

    public DateTime? ContractFromDate { get; set; }

    public string? CompanyType { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? StateCode { get; set; }

    public int? PinCode { get; set; }

    public string? Country { get; set; }

    public int? StdCode { get; set; }

    public int? Telephone { get; set; }

    public int? MobileNo { get; set; }

    public string? EmailId { get; set; }

    public string? DealingPerson { get; set; }

    public string? Status { get; set; }

    public string? ApprovalFlag { get; set; }

    public string? ApprovedBy { get; set; }

    public DateTime? ApprovalDate { get; set; }

    public string? Blacklist { get; set; }

    public string? MsmeFlag { get; set; }

    public string? MsmeInt { get; set; }

    public string? AudUser { get; set; }

    public string? AudBranch { get; set; }

    public DateTime? AudDate { get; set; }

    public string? LastUpdUser { get; set; }

    public string? LastUpdBranch { get; set; }

    public DateTime? LastUpdDate { get; set; }
}
