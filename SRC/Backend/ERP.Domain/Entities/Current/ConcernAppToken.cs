using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ConcernAppToken
{
    public int? EmployeeId { get; set; }

    public string? Token { get; set; }

    public DateTime? TokenDate { get; set; }

    public string? IsValid { get; set; }
}
