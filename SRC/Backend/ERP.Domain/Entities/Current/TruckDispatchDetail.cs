using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TruckDispatchDetail
{
    public int DispatchNo { get; set; }

    public string? FromBranch { get; set; }

    public string? ToBranch { get; set; }

    public DateTime? TripStartDate { get; set; }

    public string? VehicleNo { get; set; }

    public string? LoadBy { get; set; }

    public string? UnloadBy { get; set; }

    public DateTime? TripEndDate { get; set; }

    public string? ReceivedStatus { get; set; }

    public DateTime? ReceivedDate { get; set; }

    public string? ReceivedBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? CreatedBy { get; set; }

    public int? TotalPkt { get; set; }

    public int? RecievedPkt { get; set; }

    public string? DepsType { get; set; }

    public string? Remarks { get; set; }

    public string? Via1 { get; set; }

    public string? Via2 { get; set; }

    public string? Via3 { get; set; }

    public string? Via4 { get; set; }

    public string? Via5 { get; set; }

    public string? Via6 { get; set; }

    public string? Via7 { get; set; }

    public string? Via8 { get; set; }

    public string? Via9 { get; set; }

    public string? Via10 { get; set; }

    public string? ViaPoint { get; set; }
}
