using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DepsEntry
{
    public int Id { get; set; }

    public int Dwbno { get; set; }

    public DateOnly? DwbDate { get; set; }

    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public int? TotalPcs { get; set; }

    public int? ReceivedPcs { get; set; }

    public int? ChallanNo { get; set; }

    public DateOnly? ClnDate { get; set; }

    public string? ClnFrm { get; set; }

    public string? ClnTo { get; set; }

    public string? VehicleNo { get; set; }

    public string? ClnType { get; set; }

    public decimal? ClnWeight { get; set; }

    public string? ShortExtra { get; set; }

    public string? UnloadBy { get; set; }

    public string? VerifySenior { get; set; }

    public string? Remarks { get; set; }

    public string? Status { get; set; }

    public string? CloseBy { get; set; }

    public DateTime? CloseDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public int? OthbranchRecPkt { get; set; }

    public string? RecivedBy { get; set; }

    public string? RecivedBranch { get; set; }
}
