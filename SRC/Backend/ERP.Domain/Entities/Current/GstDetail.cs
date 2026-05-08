using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GstDetail
{
    public int GstId { get; set; }

    public decimal GstRate { get; set; }

    public string? Description { get; set; }

    public DateTime? CreatedAt { get; set; }
}
