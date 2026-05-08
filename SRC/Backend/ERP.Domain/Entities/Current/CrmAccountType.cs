using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CrmAccountType
{
    public long Id { get; set; }

    public string? AccType { get; set; }

    public string? IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
