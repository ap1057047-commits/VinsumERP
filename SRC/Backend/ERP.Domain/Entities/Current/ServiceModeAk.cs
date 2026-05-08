using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ServiceModeAk
{
    public int Id { get; set; }

    public int SerialNo { get; set; }

    public string Code { get; set; } = null!;

    public string ProductName { get; set; } = null!;

    public string ServiceMode { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? Sac { get; set; }

    public decimal? GstRate { get; set; }

    public string? DescriptionOfServices { get; set; }
}
