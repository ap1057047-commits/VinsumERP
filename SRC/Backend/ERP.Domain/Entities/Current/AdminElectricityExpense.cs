using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AdminElectricityExpense
{
    public decimal Id { get; set; }

    public string? BranchCode { get; set; }

    public string? Zone { get; set; }

    public string? BillNo { get; set; }

    public string? PropertyType { get; set; }

    public string? VendorName { get; set; }

    public DateTime? BillingMonth { get; set; }

    public DateTime? BillDate { get; set; }

    public DateTime? BillReceiveDate { get; set; }

    public DateTime? BillDueDate { get; set; }

    public string? BranchDutyHour { get; set; }

    public string? ItemDescription { get; set; }

    public string? Capacity { get; set; }

    public long? LastReading { get; set; }

    public long? CurrentReading { get; set; }

    public long? Consumtion { get; set; }

    public decimal? RatePerUnit { get; set; }

    public decimal? LastMonthAmount { get; set; }

    public decimal? CurrentMonthAmount { get; set; }

    public decimal? AmountDifference { get; set; }

    public string? Area { get; set; }

    public DateTime? BillCheckDate { get; set; }

    public DateTime? BillSubmitDateAccount { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string? UtrDetails { get; set; }

    public string? Remark { get; set; }

    public string? BillUploadFileName { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
