using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EmployeeHistory
{
    public int Id { get; set; }

    public string? FirstName { get; set; }

    public string? Mname { get; set; }

    public string? Isactive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
