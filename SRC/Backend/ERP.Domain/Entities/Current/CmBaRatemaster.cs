using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmBaRatemaster
{
    public string Id { get; set; } = null!;

    public decimal? A1 { get; set; }

    public decimal? A2 { get; set; }

    public decimal? B { get; set; }

    public decimal? C1 { get; set; }

    public decimal? C2 { get; set; }

    public decimal? D { get; set; }

    public decimal? E { get; set; }

    public string? Isactive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
