using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BranchPaymentRequest
{
    public int RequestNo { get; set; }

    public string? Branch { get; set; }

    public string? AccountDescription { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public string? Narration { get; set; }

    public string? VendorName { get; set; }

    public decimal? Amount { get; set; }

    public string? ApprovedStatus { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ApprovedBy { get; set; }

    public DateTime? ApprovedOn { get; set; }
}
