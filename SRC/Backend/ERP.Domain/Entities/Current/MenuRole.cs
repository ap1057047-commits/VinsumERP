using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MenuRole
{
    public int? RoleId { get; set; }

    public string RoleDept { get; set; } = null!;

    public string RoleName { get; set; } = null!;

    public string? RoleStatus { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
