using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GroupMaster
{
    public int Id { get; set; }

    public string GroupName { get; set; } = null!;

    public int ParentId { get; set; }

    public string Nature { get; set; } = null!;

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public int? CompanyId { get; set; }

    public string? IsActive { get; set; }
}
