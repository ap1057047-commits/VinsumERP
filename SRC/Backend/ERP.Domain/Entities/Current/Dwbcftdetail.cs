using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Dwbcftdetail
{
    public int Srno { get; set; }

    public int? Dwbid { get; set; }

    public long? Dwbno { get; set; }

    public int Height { get; set; }

    public int Length { get; set; }

    public int Breath { get; set; }

    public decimal Cft { get; set; }

    public int Pcs { get; set; }

    public int Cftwt { get; set; }

    public string IsActive { get; set; } = null!;

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedDate { get; set; }

    public string? ModifyBy { get; set; }

    public DateTime? ModifyDate { get; set; }
}
