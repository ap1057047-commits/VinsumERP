using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class NewRpeTypeItemMaster
{
    public long Id { get; set; }

    public string? RpeType { get; set; }

    public string? RpeCtgAbv { get; set; }

    public int? RpeTypeMasterId { get; set; }

    public string? Remarks { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public string? Isactive { get; set; }
}
