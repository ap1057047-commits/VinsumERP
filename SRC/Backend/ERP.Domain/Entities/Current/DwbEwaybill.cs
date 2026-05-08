using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DwbEwaybill
{
    public int? Dwbno { get; set; }

    public long? Ewbno { get; set; }

    public DateTime? EwbDate { get; set; }

    public DateTime? ValidUpto { get; set; }

    public string? EwbUrl { get; set; }

    public string? RequestId { get; set; }

    public string? CancelStatus { get; set; }

    public DateTime? CancelDate { get; set; }

    public string? CancelMessage { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? CanceledBy { get; set; }

    public DateTime? CanceledOn { get; set; }
}
