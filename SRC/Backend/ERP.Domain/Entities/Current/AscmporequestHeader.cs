using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AscmporequestHeader
{
    public int AscmporequestHeaderId { get; set; }

    public string CustomerName { get; set; } = null!;

    public string DeliveryLocation { get; set; } = null!;

    public int MonthlyVolume { get; set; }

    public DateTime DeliveryDate { get; set; }

    public string RequestedTo { get; set; } = null!;

    public int TotWeight { get; set; }

    public int TotQty { get; set; }

    public int TotRequiredQty { get; set; }

    public bool IsCancel { get; set; }

    public bool IsApproved { get; set; }

    public bool? IsPogenerated { get; set; }

    public string? ApprovedBy { get; set; }

    public DateTime? ApprovedOn { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
