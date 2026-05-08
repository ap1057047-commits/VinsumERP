using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EmpLoginAccessHistory
{
    public string? EmpCode { get; set; }

    public int? RoleId { get; set; }

    public string? BranchCode { get; set; }

    public int? DefaultRole { get; set; }

    public string? Access { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? FormUrl { get; set; }

    public double? MainMenu { get; set; }

    public double? SubMenu { get; set; }

    public double? SubMenuChild { get; set; }
}
