using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AdminWaterBillExpense
{
    public int Id { get; set; }

    public string? Branch { get; set; }

    public string? Zone { get; set; }

    public string? PropertyType { get; set; }

    public string? BillNo { get; set; }

    public string? VendorName { get; set; }

    public DateOnly? BillDate { get; set; }

    public DateOnly? BillingMonth { get; set; }

    public DateOnly? ReceivingDate { get; set; }

    public string? Description { get; set; }

    public int? StaffQty { get; set; }

    public int? LabourQty { get; set; }

    public int? AllQty { get; set; }

    public decimal? AvrgLtr { get; set; }

    public decimal? AvrgLtrPerMonth { get; set; }

    public string? ItemName { get; set; }

    public int? ItemSize { get; set; }

    public decimal? UsedQty { get; set; }

    public decimal? TotalUsedLtr { get; set; }

    public decimal? Rate { get; set; }

    public decimal? LastMonthAmnt { get; set; }

    public decimal? Amount { get; set; }

    public decimal? PerLitreCost { get; set; }

    public long? ExtraWaterUsed { get; set; }

    public DateOnly? CheckDate { get; set; }

    public string? Remarks { get; set; }

    public DateOnly? SubmissionInAccount { get; set; }

    public string? UtrDetails { get; set; }

    public DateOnly? PaymentDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedOn { get; set; }
}
