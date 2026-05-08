using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class WhRack
{
    public int Id { get; set; }

    public decimal? Whid { get; set; }

    public decimal? Seid { get; set; }

    public string? RackCode { get; set; }

    public string? Status { get; set; }

    public string? Createdby { get; set; }

    public DateTime? Createddate { get; set; }

    public int? RackQuantity { get; set; }
}
