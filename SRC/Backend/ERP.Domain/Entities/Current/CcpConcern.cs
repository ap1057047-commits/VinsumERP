using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpConcern
{
    public int Id { get; set; }

    public string Dwbno { get; set; } = null!;

    public DateTime? DwbDate { get; set; }

    public string Plant { get; set; } = null!;

    public string? Remark { get; set; }

    public string Status { get; set; } = null!;

    public string CloseRemark { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public int? CreatedBy { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
