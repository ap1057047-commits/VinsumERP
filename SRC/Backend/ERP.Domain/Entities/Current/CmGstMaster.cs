using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmGstMaster
{
    public decimal? GstType { get; set; }

    public decimal? Cgst { get; set; }

    public decimal? Sgst { get; set; }

    public decimal? Igst { get; set; }

    public string? AudUser { get; set; }

    public DateTime? AudDate { get; set; }
}
