using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerWiseStockOutEntry
{
    public int Id { get; set; }

    public string? SerialNo { get; set; }

    public string? CustomerCode { get; set; }

    public string? BranchCode { get; set; }

    public string? ProductDescription { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedDate { get; set; }

    public string? ApprovalL1id { get; set; }

    public bool? ApprovalL1 { get; set; }

    public string? ApprovalL1date { get; set; }

    public string? ApprovalL2id { get; set; }

    public bool? ApprovalL2 { get; set; }

    public string? ApprovalL2date { get; set; }

    public string? TransactionType { get; set; }

    public string? Status { get; set; }

    public string? ItemCode { get; set; }

    public int? ItemQuantity { get; set; }

    public string? ItemName { get; set; }
}
