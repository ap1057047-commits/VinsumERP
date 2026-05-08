using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TcsLatePenalty
{
    public int Id { get; set; }

    public string TcsNo { get; set; } = null!;

    public decimal? Amount { get; set; }

    public string? Remarks { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
