using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ManPowerDetail
{
    public int Id { get; set; }

    public string? Code { get; set; }

    public string? Name { get; set; }

    public string? Zone { get; set; }

    public string? Branch { get; set; }

    public string? Designations { get; set; }

    public string? Contractor { get; set; }

    public string? Description { get; set; }

    public string? BranchCode { get; set; }
}
