using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmMenuRole
{
    public string? EmpCode { get; set; }

    public int? MenueId { get; set; }

    public string? Valid { get; set; }

    public string? AudUser { get; set; }

    public DateTime? AudDate { get; set; }

    public string? LastUpdUser { get; set; }

    public DateTime? LastUpdDate { get; set; }
}
