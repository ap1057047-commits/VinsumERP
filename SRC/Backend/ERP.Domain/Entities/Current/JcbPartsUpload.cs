using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class JcbPartsUpload
{
    public string? PartNo { get; set; }

    public string? PartDesc { get; set; }

    public string? Vendor { get; set; }

    public int? CustomerCode { get; set; }

    public string? AudUser { get; set; }

    public DateTime? AudDate { get; set; }

    public string? LastUpdUser { get; set; }

    public DateTime? LastUpdDate { get; set; }
}
