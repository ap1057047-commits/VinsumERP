using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Cb
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public DateOnly FromDate { get; set; }

    public DateOnly ToDate { get; set; }

    public string Branch { get; set; } = null!;

    public string? Remark { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public int CompanyId { get; set; }
}
