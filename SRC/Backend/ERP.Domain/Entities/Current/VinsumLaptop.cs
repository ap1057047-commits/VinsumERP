using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VinsumLaptop
{
    public string Branch { get; set; } = null!;

    public string UserName { get; set; } = null!;

    public int? UserCode { get; set; }

    public string? Dept { get; set; }

    public string K7 { get; set; } = null!;

    public string? Make { get; set; }

    public string? Model { get; set; }

    public string? SerialNumber { get; set; }

    public string? Configration { get; set; }

    public DateOnly? IssueDate { get; set; }

    public string? AssetVerifcation { get; set; }
}
