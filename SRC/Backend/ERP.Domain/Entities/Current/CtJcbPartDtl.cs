using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtJcbPartDtl
{
    public long DwbId { get; set; }

    public long Dwbno { get; set; }

    public string InvoiceNo { get; set; } = null!;

    public DateOnly? InvoiceDate { get; set; }

    public string? ConsignorPartNo { get; set; }

    public string? ConsignorPartDesc { get; set; }

    public int? Quantity { get; set; }

    public long? PoNo { get; set; }

    public long? LineNo { get; set; }

    public string? AudUser { get; set; }

    public DateTime? AudDate { get; set; }

    public string? LastUpdUser { get; set; }

    public DateTime? LastUpdDate { get; set; }
}
