using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Test123
{
    public int EmployeeId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Email { get; set; }

    public DateOnly? HireDate { get; set; }
}
