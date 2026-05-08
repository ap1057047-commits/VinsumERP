using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtGrnUpload
{
    public long? Dwbno { get; set; }

    public string? InvoiceNo { get; set; }

    public string? GrnNo { get; set; }

    public DateOnly? GrnDate { get; set; }

    public string? PartNo { get; set; }

    public int? Qnty { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
