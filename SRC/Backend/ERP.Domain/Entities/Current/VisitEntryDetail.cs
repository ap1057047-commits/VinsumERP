using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VisitEntryDetail
{
    public int HeaderId { get; set; }

    public DateTime VisitDate { get; set; }

    public string? Remark { get; set; }

    public DateTime NextVisitDate { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? ModifyBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
