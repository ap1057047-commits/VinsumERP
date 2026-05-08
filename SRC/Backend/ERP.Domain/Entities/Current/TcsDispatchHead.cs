using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TcsDispatchHead
{
    public int Referenceno { get; set; }

    public string? DispatchMode { get; set; }

    public string? DispatchNo { get; set; }

    public DateOnly? DispatchDate { get; set; }

    public string? DispatchFrom { get; set; }

    public string? DispatchTo { get; set; }

    public string? Status { get; set; }

    public int? TotalTcsSend { get; set; }

    public int? TotalTcsReceived { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ReceivedBy { get; set; }

    public DateOnly? ReceivedDate { get; set; }

    public DateTime? ReceivedEntryDate { get; set; }

    public string? ModifyBy { get; set; }

    public DateTime? ModifyDate { get; set; }
}
