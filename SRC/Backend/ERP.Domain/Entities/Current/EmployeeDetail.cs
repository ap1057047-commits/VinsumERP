using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EmployeeDetail
{
    public int? Emplid { get; set; }

    public string? SalaryHead { get; set; }

    public int? Amount { get; set; }

    public DateOnly? EffectiveDate { get; set; }
}
