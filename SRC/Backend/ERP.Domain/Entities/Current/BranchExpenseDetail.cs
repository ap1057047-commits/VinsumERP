using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BranchExpenseDetail
{
    public int SrNo { get; set; }

    public string? Branch { get; set; }

    public string? BillNo { get; set; }

    public DateOnly? BillDate { get; set; }

    public string? VendorName { get; set; }

    public DateOnly? BillPeriodFrom { get; set; }

    public DateOnly? BillPeriodTo { get; set; }

    public string? Discription { get; set; }

    public int? Amount { get; set; }

    public string? FilePath { get; set; }

    public string? ImageType { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? CreatedBy { get; set; }

    public string? ApprovedBy { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public string? ApprovalStatus { get; set; }

    public string? Remarks { get; set; }
}
