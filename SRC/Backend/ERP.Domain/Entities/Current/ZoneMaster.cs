using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ZoneMaster
{
    public int ZoneId { get; set; }

    public string? ZoneDesc { get; set; }

    public string? ZoneName { get; set; }

    public string? ZonePrefix { get; set; }

    public string? Valid { get; set; }

    public int? CompanyId { get; set; }
}
