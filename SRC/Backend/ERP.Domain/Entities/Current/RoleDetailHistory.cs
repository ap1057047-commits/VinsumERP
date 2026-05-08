using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RoleDetailHistory
{
    public int? RoleId { get; set; }

    public string? EmpId { get; set; }

    public int? MenuId { get; set; }

    public string? AccessStatus { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
