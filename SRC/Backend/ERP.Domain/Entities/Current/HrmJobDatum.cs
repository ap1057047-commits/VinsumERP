using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class HrmJobDatum
{
    public int Id { get; set; }

    public string Emplid { get; set; } = null!;

    public string? CompanyCode { get; set; }

    public string? BusinessUnitCode { get; set; }

    public string? CatCode { get; set; }

    public string? DeptCode { get; set; }

    public string? JobFunctionId { get; set; }

    public string? RoleId { get; set; }

    public string? ShiftName { get; set; }

    public string? BranchCode { get; set; }

    public DateOnly? EffectiveDate { get; set; }

    public int? EffectiveSeq { get; set; }

    public string? EffectiveStatus { get; set; }

    public string? ActionType { get; set; }

    public DateOnly? ActionDate { get; set; }

    public string? ActionReason { get; set; }

    public string? PfApplicable { get; set; }

    public string? EsiApplicable { get; set; }

    public string? UpdatedBy { get; set; }

    public DateOnly? UpdatedDate { get; set; }

    public string? UanNo { get; set; }

    public double? EsicNo { get; set; }

    public string? EsiNo { get; set; }

    public string? PfEmployerApplicable { get; set; }

    public string? BiometricInstalled { get; set; }

    public string? OfficialEmail { get; set; }
}
