using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EmpDailyWorkEntry
{
    public int Id { get; set; }

    public DateOnly? WorkDate { get; set; }

    public int? ActualWork { get; set; }

    public string? Remarks { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? CreatedBy { get; set; }
}
