using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MilkrunBillWiseVehicleNoHistory
{
    public long? BillNo { get; set; }

    public string? VehicleNo { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
