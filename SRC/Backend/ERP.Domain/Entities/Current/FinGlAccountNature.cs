using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinGlAccountNature
{
    public int SerialNo { get; set; }

    public int AccountNature { get; set; }

    public string AccountNatureDesc { get; set; } = null!;

    public string Isactive { get; set; } = null!;

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public virtual ICollection<FinGlAccountSchedule> FinGlAccountSchedules { get; set; } = new List<FinGlAccountSchedule>();
}
