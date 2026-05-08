using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VehicleAttachHistory
{
    public string? VendorName { get; set; }

    public string? VehicleNo { get; set; }

    public string? CreatedBy { get; set; }

    public string? CreatedOn { get; set; }

    public string? ModifiedData { get; set; }

    public string? ModifyBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
