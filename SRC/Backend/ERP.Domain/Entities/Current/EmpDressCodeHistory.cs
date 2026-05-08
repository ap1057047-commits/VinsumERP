using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EmpDressCodeHistory
{
    public string? Branch { get; set; }

    public int? Empid { get; set; }

    public string? EmpName { get; set; }

    public string? ShirtSize { get; set; }

    public string? ModifiedBY { get; set; }

    public string? ModifiedDate { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? Type { get; set; }

    public DateOnly? IssueDate { get; set; }

    public int? HalfNosIssue { get; set; }

    public int? FullNosIssu { get; set; }

    public decimal AutoId { get; set; }
}
