using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ItDeptBilling
{
    public int Id { get; set; }

    public string? VendorName { get; set; }

    public string? Location { get; set; }

    public string? VendorDesc { get; set; }

    public string? AccountNo { get; set; }

    public DateOnly? BillingPeriodFrom { get; set; }

    public DateOnly? BillingPeriodTo { get; set; }

    public string? InvoiceNo { get; set; }

    public DateTime? InvoiceDate { get; set; }

    public decimal? InvoiceAmt { get; set; }

    public DateTime? DueDate { get; set; }

    public decimal? PaymentAmt { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string? Remarks { get; set; }

    public string? VendorCode { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? Ponum { get; set; }

    public int? PaidAmt { get; set; }

    public int? BalanceAmt { get; set; }

    public int? DocNo { get; set; }

    public string? Branch { get; set; }
}
