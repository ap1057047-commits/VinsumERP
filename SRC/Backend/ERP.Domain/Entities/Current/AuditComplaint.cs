using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AuditComplaint
{
    public int Id { get; set; }

    public string? ComplaintName { get; set; }

    public string? Isactive { get; set; }
}
