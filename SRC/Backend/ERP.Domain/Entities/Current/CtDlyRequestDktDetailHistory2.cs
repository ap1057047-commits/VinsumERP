using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtDlyRequestDktDetailHistory2
{
    public string RefNo { get; set; } = null!;

    public DateOnly? RefDate { get; set; }

    public string? Dwbno { get; set; }

    public DateOnly? DwbDate { get; set; }

    public int? TotalPkg { get; set; }

    public decimal? Weight { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? RefType { get; set; }

    public string? IndentStatus { get; set; }
}
