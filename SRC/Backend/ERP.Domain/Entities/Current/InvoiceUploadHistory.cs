using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class InvoiceUploadHistory
{
    public int Dwbno { get; set; }

    public string InvoiceNo { get; set; } = null!;

    public string ImageType { get; set; } = null!;

    public string ImageName { get; set; } = null!;

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedDate { get; set; }

    public string? ModifyBy { get; set; }

    public DateTime? ModifyDate { get; set; }

    public string FilePath { get; set; } = null!;
}
