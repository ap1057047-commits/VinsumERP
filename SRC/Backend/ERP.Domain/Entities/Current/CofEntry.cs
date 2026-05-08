using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CofEntry
{
    public string? CofNo { get; set; }

    public string? BookingBranch { get; set; }

    public int? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public string? DispatchedFrom { get; set; }

    public string? DispatchedTo { get; set; }

    public string? TptMode { get; set; }

    public int? NoOfArticle { get; set; }

    public string? DeliveryStatus { get; set; }

    public int? ActualBookingWt { get; set; }

    public int? ActualDeliveryWt { get; set; }

    public string? PkgMode { get; set; }

    public string? Remarks { get; set; }

    public int? TotalInvAmt { get; set; }

    public string? Branch { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifyBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? Status { get; set; }

    public string? ApprovedBy { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public string? FinalApprovedBy { get; set; }

    public DateTime? FinalApprovedDate { get; set; }
}
