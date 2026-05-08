using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EmpInfo
{
    public int? EmpId { get; set; }

    public string? Name { get; set; }

    public int? Salary { get; set; }

    public string? City { get; set; }
}
