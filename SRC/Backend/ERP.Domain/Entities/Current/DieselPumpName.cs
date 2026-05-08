using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DieselPumpName
{
    public long Id { get; set; }

    public string? PumpCode { get; set; }

    public string? PumpName { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? Isactive { get; set; }
}
