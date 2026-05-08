using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RpeTypeMaster
{
    public int RpeTypeMasterId { get; set; }

    public string? RpeCtg { get; set; }

    public string? RpeCtgAbv { get; set; }

    public string? RpeSubCtg { get; set; }

    public string? RpeSubCtgAbv { get; set; }

    public string? RpeType { get; set; }

    public string? RpeInitial { get; set; }

    public string? Remarks { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public int? RpeSystemId { get; set; }
}
