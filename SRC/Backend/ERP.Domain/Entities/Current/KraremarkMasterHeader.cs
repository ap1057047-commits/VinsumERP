using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class KraremarkMasterHeader
{
    public int? Id { get; set; }

    public string? Heading { get; set; }

    public int? NumberOfColumn { get; set; }

    public string? DivId { get; set; }
}
