using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ItDeveloperDailyReview
{
    public int Id { get; set; }

    public int? TaskId { get; set; }

    public string? Remarks { get; set; }

    public string? Logics { get; set; }

    public string? Progress { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedOn { get; set; }
}
