using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PmsRpeTypeItemMasterOld
{
    public decimal Id11 { get; set; }

    public string? RpeType { get; set; }

    public string? RpeTypeAbbrv { get; set; }

    public string? Remarks { get; set; }

    public int? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
