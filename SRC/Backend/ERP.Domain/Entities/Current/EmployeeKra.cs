using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EmployeeKra
{
    public int? EmpCode { get; set; }

    public string? EmpName { get; set; }

    public string? Designation { get; set; }

    public string? Kra { get; set; }
}
