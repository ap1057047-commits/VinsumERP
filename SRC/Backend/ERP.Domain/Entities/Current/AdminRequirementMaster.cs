using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AdminRequirementMaster
{
    public decimal RequirementId { get; set; }

    public string? RequirementName { get; set; }

    public string? RequirementType { get; set; }

    public int? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
