using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Poterm
{
    public int Ponum { get; set; }

    public int TermId { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual Poheader1 PonumNavigation { get; set; } = null!;

    public virtual TermConditionMaster Term { get; set; } = null!;
}
