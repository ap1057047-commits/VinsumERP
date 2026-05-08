using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BookingPlan
{
    public string? BranchCode { get; set; }

    public int? CustomerCode { get; set; }

    public string? ToBranch { get; set; }

    public long? TargetWeight { get; set; }

    public DateOnly? PickupDate { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? CreatedBy { get; set; }
}
