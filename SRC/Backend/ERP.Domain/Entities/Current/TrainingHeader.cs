using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TrainingHeader
{
    public int TrainingId { get; set; }

    public int TrainingCode { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
