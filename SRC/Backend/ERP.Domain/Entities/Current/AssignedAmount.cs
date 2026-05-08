using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AssignedAmount
{
    public long Id { get; set; }

    public long? TotalAssignedAmnt { get; set; }

    public DateOnly? AssignedOn { get; set; }

    public string? AssignedBy { get; set; }

    public string? Remarks { get; set; }
}
