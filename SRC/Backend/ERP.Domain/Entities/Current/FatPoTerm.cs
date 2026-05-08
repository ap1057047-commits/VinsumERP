using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FatPoTerm
{
    public int? DivCode { get; set; }

    public string? BranchCode { get; set; }

    public int? Pono { get; set; }

    public DateTime? Podt { get; set; }

    public int? VndrCode { get; set; }

    public int? Srno { get; set; }

    public string? Terms { get; set; }

    public string? AudUser { get; set; }

    public DateTime? AudDate { get; set; }

    public string? LastUpdUser { get; set; }

    public DateTime? LastUpdDate { get; set; }
}
