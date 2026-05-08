using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class UserDashboardMessage
{
    public int? Sno { get; set; }

    public string? Message { get; set; }

    public string? Isactive { get; set; }

    public DateOnly? ValidUpto { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? RequestBy { get; set; }
}
