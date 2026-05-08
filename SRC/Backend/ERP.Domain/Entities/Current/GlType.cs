using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GlType
{
    public string? GlType1 { get; set; }

    public string? GlTypeDesc { get; set; }

    public string? EntryBy { get; set; }

    public DateOnly? EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateOnly? UpdateDate { get; set; }
}
