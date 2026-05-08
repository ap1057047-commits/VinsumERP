using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmBranchActivity
{
    public int? ActivityCode { get; set; }

    public string ActivityDescription { get; set; } = null!;

    public string ActivityStatus { get; set; } = null!;

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
