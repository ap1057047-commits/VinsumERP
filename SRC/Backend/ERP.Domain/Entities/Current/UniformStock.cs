using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class UniformStock
{
    public int Id { get; set; }

    public string? PoNo { get; set; }

    public DateTime? PoDate { get; set; }

    public string? Size { get; set; }

    public int? FullSleeve { get; set; }

    public int? HalfSleeve { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
