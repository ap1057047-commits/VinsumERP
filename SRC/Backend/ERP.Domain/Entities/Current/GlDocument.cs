using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GlDocument
{
    public int SerialNo { get; set; }

    public string DocName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public virtual ICollection<GlDocType> GlDocTypes { get; set; } = new List<GlDocType>();
}
