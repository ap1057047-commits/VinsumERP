using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ServiceModeHistory
{
    public int? Id { get; set; }

    public int? SerialNo { get; set; }

    public string? Code { get; set; }

    public string? ProductName { get; set; }

    public string? ServiceMode { get; set; }

    public string? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? Sac { get; set; }

    public decimal? GstRate { get; set; }
}
