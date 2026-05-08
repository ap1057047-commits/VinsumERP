using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CofLine
{
    public int? DocketNo { get; set; }

    public int? InvoiceNo { get; set; }

    public string? BookingWeight { get; set; }

    public string? DeliveryWeight { get; set; }

    public string? Consignor { get; set; }

    public string? Consignee { get; set; }

    public string? CofNo { get; set; }

    public DateOnly? DocketDate { get; set; }

    public DateOnly? InvoiceDate { get; set; }

    public string? Branch { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifyBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? Status { get; set; }

    public string? ApprovedBy { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public DateTime? FinalApprovedDate { get; set; }

    public string? FinalApprovedBy { get; set; }
}
