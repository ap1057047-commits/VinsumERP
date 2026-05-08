using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GrnUploadTemp
{
    public string? Dwbno { get; set; }

    public string? InvoiceNo { get; set; }

    public string? ConsigneePartNo { get; set; }

    public string? GrnNumber { get; set; }

    public string? NewDwbno { get; set; }
}
