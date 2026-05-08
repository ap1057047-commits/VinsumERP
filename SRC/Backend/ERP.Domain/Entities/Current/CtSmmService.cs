using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtSmmService
{
    public long? ConsSuppCode { get; set; }

    public string? PanNo { get; set; }

    public int DivCode { get; set; }

    public string BranchCode { get; set; } = null!;

    public int SrNo { get; set; }

    public int ServiceCode { get; set; }

    public string SupplierCode { get; set; } = null!;

    public DateOnly? ContractFromDate { get; set; }

    public DateOnly? ContractToDate { get; set; }

    public string? Status { get; set; }

    public int? TdsRate { get; set; }

    public string? PaymentHold { get; set; }

    public string? Gstin { get; set; }

    public string? AudUser { get; set; }

    public string? AudBranch { get; set; }

    public DateOnly? AudDate { get; set; }

    public string? AuditUser { get; set; }

    public string? AuditBranch { get; set; }

    public DateOnly? AuditDate { get; set; }

    public string? TdsFlag { get; set; }
}
