using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BillPrintPackagingDetailAmount
{
    public int Srno { get; set; }

    public long GroupInvNumber { get; set; }

    public string? TermsOfDelivery { get; set; }

    public string? DescriptionOfService { get; set; }

    public int? Sac { get; set; }

    public int? Quantity { get; set; }

    public string? ProductType { get; set; }

    public decimal? Rate { get; set; }

    public decimal? TotalAmount { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifyBy { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? ModifyDate { get; set; }

    public string? OtherReferenceAndPo { get; set; }
}
