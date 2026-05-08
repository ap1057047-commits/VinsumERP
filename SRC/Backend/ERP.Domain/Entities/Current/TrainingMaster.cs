using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TrainingMaster
{
    public int TrainingCode { get; set; }

    public string TrainingName { get; set; } = null!;
}
