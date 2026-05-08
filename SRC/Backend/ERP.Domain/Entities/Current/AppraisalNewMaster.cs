using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AppraisalNewMaster
{
    public int SrNo { get; set; }

    public int? SequenceNumber { get; set; }

    public string? SequenceText { get; set; }
}
