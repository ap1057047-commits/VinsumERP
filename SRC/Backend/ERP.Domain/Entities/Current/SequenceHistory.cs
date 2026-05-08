using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class SequenceHistory
{
    public string? SequenceName { get; set; }

    public int? AutoId { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? ModifiedBy { get; set; }
}
