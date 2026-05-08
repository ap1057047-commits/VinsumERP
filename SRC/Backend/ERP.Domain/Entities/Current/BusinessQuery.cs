using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BusinessQuery
{
    public int Id { get; set; }

    public string? Subject { get; set; }

    public string? Message { get; set; }
}
