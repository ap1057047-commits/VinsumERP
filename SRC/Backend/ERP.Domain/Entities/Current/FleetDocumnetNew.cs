using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetDocumnetNew
{
    public string? VehNo { get; set; }

    public string? DocType { get; set; }

    public string? NewDocNo { get; set; }

    public DateOnly? NpFrom { get; set; }

    public DateOnly? NpTo { get; set; }
}
