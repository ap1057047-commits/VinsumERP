using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TestEmp
{
    public int Id { get; set; }

    public string EmplId { get; set; } = null!;

    public string EmployeeName { get; set; } = null!;

    public byte[]? ImagePath { get; set; }
}
