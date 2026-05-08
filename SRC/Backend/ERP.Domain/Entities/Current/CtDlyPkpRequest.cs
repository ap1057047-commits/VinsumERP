using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtDlyPkpRequest
{
    public string? RequestBranch { get; set; }

    public string RefNo { get; set; } = null!;

    public string? RefType { get; set; }

    public DateTime? RefDate { get; set; }

    public string? BkgBranchCode { get; set; }

    public int? CnorCode { get; set; }

    public string? DlyBranchCode { get; set; }

    public int? CneeCode { get; set; }

    public DateOnly? ReqRecieveDate { get; set; }

    public DateOnly? PlanDate { get; set; }

    public TimeOnly? PlanTime { get; set; }

    public decimal? Weight { get; set; }

    public string? VehType { get; set; }

    public string? Address { get; set; }

    public string? RequestFromPerson { get; set; }

    public string? CommunicationType { get; set; }

    public string? ContactNo { get; set; }

    public string? Remarks { get; set; }

    public int? Length { get; set; }

    public int? Width { get; set; }

    public int? Height { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? PaymentBasis { get; set; }

    public string? Mode { get; set; }

    public string? ServiceMode { get; set; }

    public string? IndentStatus { get; set; }

    public string? PlantLocation { get; set; }

    public string? DlyPriority { get; set; }

    public string? DlyShift { get; set; }
}
