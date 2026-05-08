using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Feedback
{
    public string CrpoCustCode { get; set; } = null!;

    public string FeedbackMsg { get; set; } = null!;

    public int Rating { get; set; }

    public DateTime CreatedDate { get; set; }
}
