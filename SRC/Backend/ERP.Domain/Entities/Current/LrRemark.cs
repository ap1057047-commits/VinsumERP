using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class LrRemark
{
    public int SrNo { get; set; }

    public int? Dwbno { get; set; }

    public string? Remarks { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
