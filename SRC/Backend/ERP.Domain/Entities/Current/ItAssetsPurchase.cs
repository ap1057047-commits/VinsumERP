using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ItAssetsPurchase
{
    public string? Type { get; set; }

    public string? Description { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public string? Vendor { get; set; }

    public string? ToMailId { get; set; }

    public string? FromMailId { get; set; }

    public string? FromPass { get; set; }

    public int? Assetid { get; set; }

    public string? RenewalReq { get; set; }

    public string? BillingCycle { get; set; }

    public string? VendorCode { get; set; }

    public string? Remarks { get; set; }

    public string? Branch { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
