using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PodCoddispatchHead
{
    public int Referenceno { get; set; }

    public string DispatchBranch { get; set; } = null!;

    public string Dispatchto { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string? Dispatchmode { get; set; }

    public string? Name { get; set; }

    public string? VehicleCourierno { get; set; }

    public string Status { get; set; } = null!;

    public string? Createdby { get; set; }

    public DateOnly? Createddate { get; set; }

    public string? Modifyby { get; set; }

    public DateOnly? Modifydate { get; set; }

    public int? ReceivedDockets { get; set; }
}
