using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Student
{
    public int SId { get; set; }

    public string? SName { get; set; }

    public int? SAge { get; set; }

    public string? SEmail { get; set; }
}
