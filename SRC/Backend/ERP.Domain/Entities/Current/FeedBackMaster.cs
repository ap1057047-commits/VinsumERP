using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FeedBackMaster
{
    public int? TaskId { get; set; }

    public string? TaskText { get; set; }

    public string? FeedbackText { get; set; }

    public int? Srno { get; set; }
}
