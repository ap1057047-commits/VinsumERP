using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RoleMaster
{
    public string? RoleId { get; set; }

    public string? RoleDesc { get; set; }

    public string? Status { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? EntryBy { get; set; }
}
