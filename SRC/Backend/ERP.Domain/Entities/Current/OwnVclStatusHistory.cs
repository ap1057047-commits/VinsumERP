using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class OwnVclStatusHistory
{
    public int? Id { get; set; }

    public string? VehicleNo { get; set; }

    public string? Status { get; set; }

    public string? Branch { get; set; }

    public string? Location { get; set; }

    public string? Remarks { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? IsActive { get; set; }
}
