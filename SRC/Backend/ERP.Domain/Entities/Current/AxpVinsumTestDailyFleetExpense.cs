using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AxpVinsumTestDailyFleetExpense
{
    public int Id { get; set; }

    public string? VehicleNo { get; set; }

    public string? FromBranch { get; set; }

    public string? ToBranch { get; set; }

    public int? ExtraAmnt { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? Remarks { get; set; }
}
