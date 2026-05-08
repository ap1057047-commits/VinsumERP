using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ErrorLog
{
    public decimal Id { get; set; }

    public string? ErrorMessage { get; set; }

    public int? ErrorSeverity { get; set; }

    public int? ErrorState { get; set; }

    public DateTime? CreatedDate { get; set; }
}
