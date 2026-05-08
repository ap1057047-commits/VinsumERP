using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MstTermAndCondition
{
    public long Id { get; set; }

    public long CustomerCode { get; set; }

    public string? Termandconditions { get; set; }

    public string? Isactive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? Remarks { get; set; }
}
