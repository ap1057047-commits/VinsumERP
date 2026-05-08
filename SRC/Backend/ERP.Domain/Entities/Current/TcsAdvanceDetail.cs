using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TcsAdvanceDetail
{
    public int Tcsno { get; set; }

    public int? AdvanceAmount { get; set; }

    public DateOnly? AdvanceDate { get; set; }

    public DateOnly? CreatedOn { get; set; }

    public int? CreatedBy { get; set; }
}
