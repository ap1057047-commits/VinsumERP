using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtWorkActivity
{
    public int Id { get; set; }

    public string? Category { get; set; }

    public string? WorkType { get; set; }

    public string? Status { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? ModifiedBy { get; set; }
}
