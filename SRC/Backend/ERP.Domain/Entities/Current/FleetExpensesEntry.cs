using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetExpensesEntry
{
    public int? RefId { get; set; }

    public DateOnly? RefDt { get; set; }

    public string? VehicleNo { get; set; }

    public string? FLeetNo { get; set; }

    public DateOnly? FLeetDate { get; set; }

    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public int? DslAmnt { get; set; }

    public int? DslQnty { get; set; }

    public string? FromBrn { get; set; }

    public string? ToBrn { get; set; }

    public string? AdvanceType { get; set; }

    public int? AdvanceAmnt { get; set; }

    public string? Remarks { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? PayStatus { get; set; }

    public string? AprvBy { get; set; }

    public DateTime? AprvOn { get; set; }

    public DateOnly? PaidDate { get; set; }

    public string? DslVendorName { get; set; }

    public string? DslRcptNo { get; set; }

    public string? ForemanName { get; set; }
}
