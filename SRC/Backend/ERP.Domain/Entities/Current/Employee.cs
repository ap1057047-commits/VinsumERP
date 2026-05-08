using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Employee
{
    public int Emplid { get; set; }

    public string? Name { get; set; }

    public string? FatherName { get; set; }

    public string? Dept { get; set; }

    public DateTime? Dob { get; set; }

    public int? Ctc { get; set; }
}
