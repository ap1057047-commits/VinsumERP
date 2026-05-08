using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmPaymentSheet
{
    public int Id { get; set; }

    public string? Department { get; set; }

    public string? ExpenseType { get; set; }

    public string? VendorName { get; set; }

    public string? BillNo { get; set; }

    public DateOnly? BillDate { get; set; }

    public decimal? Amount { get; set; }

    public string? DocPath { get; set; }

    public DateOnly? DocSubmitDateInAccount { get; set; }

    public DateTime? PaymentDate { get; set; }

    public decimal? PaidAmount { get; set; }

    public string? Utr { get; set; }

    public decimal? BalanceAmt { get; set; }

    public string? Remarks { get; set; }

    public string? Approval1 { get; set; }

    public string? Approval2 { get; set; }

    public string? Approval3 { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
