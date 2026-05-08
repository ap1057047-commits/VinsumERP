using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class SalesTargetAssign
{
    public int SalesTargetId { get; set; }

    public string EmplId { get; set; } = null!;

    public string? Name { get; set; }

    public string? Branch { get; set; }

    public string? AssignType { get; set; }

    public string? TargetType { get; set; }

    public int? AssignTarget { get; set; }

    public int? Month { get; set; }

    public int? Year { get; set; }

    public int? SerialNo { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
