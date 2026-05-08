using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RpeCategoryMaster
{
    public int RpeCtgId { get; set; }

    public string? RpeCtg { get; set; }

    public string? RpeCtgAbv { get; set; }

    public string? RpeSubCtg { get; set; }

    public string? RpeSubCtgAbv { get; set; }

    public DateTime? CreatedDate { get; set; }
}
