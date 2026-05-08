using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CardRateMasterHistory
{
    public int CardMasterId { get; set; }

    public string FromBranch { get; set; } = null!;

    public string ToBranch { get; set; } = null!;

    public string Type { get; set; } = null!;

    public decimal Rate { get; set; }

    public decimal LoadUnloadRate { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedDate { get; set; }

    public string? ModifyBy { get; set; }

    public DateTime? ModifyDate { get; set; }
}
