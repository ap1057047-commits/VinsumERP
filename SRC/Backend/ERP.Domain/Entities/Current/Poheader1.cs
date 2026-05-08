using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Poheader1
{
    public int Ponum { get; set; }

    public string Vendor { get; set; } = null!;

    public string ApproveStatus { get; set; } = null!;

    public int? ApproveBy { get; set; }

    public DateTime? ApproveDate { get; set; }

    public string Status { get; set; } = null!;

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual ICollection<Podetail> Podetails { get; set; } = new List<Podetail>();

    public virtual ICollection<Poterm> Poterms { get; set; } = new List<Poterm>();
}
