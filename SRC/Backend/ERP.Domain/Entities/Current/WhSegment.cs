using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class WhSegment
{
    public int Id { get; set; }

    public decimal? Whid { get; set; }

    public string? SegmentLable { get; set; }

    public string? Createdby { get; set; }

    public DateTime? Createddate { get; set; }

    public string? Status { get; set; }

    public string? SegmentCode { get; set; }

    public string? SegmentDescription { get; set; }
}
