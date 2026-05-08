using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DeliveryPlan
{
    public string? BranchCode { get; set; }

    public int? CustomerCode { get; set; }

    public long? TargetWeight { get; set; }

    public DateOnly? DeliveryDate { get; set; }

    public DateTime? CreateDate { get; set; }

    public int? CreatedBy { get; set; }

    public int? NoOfDocket { get; set; }

    public int? NoOfPkts { get; set; }
}
