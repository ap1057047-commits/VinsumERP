using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class NbcMaster
{
    public string? Divcode { get; set; }

    public int RefNo { get; set; }

    public string? ItemCode { get; set; }

    public string? ItemDesc { get; set; }

    public string? Valid { get; set; }

    public string? AudUser { get; set; }

    public DateOnly? AudDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateOnly? UpdatedOn { get; set; }
}
