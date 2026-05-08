using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class StTransHdr
{
    public int DivCode { get; set; }

    public int ApplId { get; set; }

    public string ApplNumber { get; set; } = null!;

    public DateOnly ApplDate { get; set; }

    public string? ApplSubject { get; set; }

    public string? ApplImplmentFlag { get; set; }

    public string? SuggestId { get; set; }

    public string? SuggestName { get; set; }

    public string? SuggestDept { get; set; }

    public string? SuggestBranch { get; set; }

    public string? SuggestRemarks { get; set; }

    public string? RejectRemarks { get; set; }

    public string? CostSaveMerit { get; set; }

    public int? CostSaveMarks { get; set; }

    public string? IngtSaveMerit { get; set; }

    public int? IngtSaveMarks { get; set; }

    public string? ApplSaveMerit { get; set; }

    public int? ApplSaveMarks { get; set; }

    public DateOnly? EffectFmDate { get; set; }

    public int? CostSaveAmnt { get; set; }

    public string? RingiNumber { get; set; }

    public string? EcnNumber { get; set; }

    public string? KaizenNumber { get; set; }

    public string? CostSaveMode { get; set; }

    public string? LineSupId { get; set; }

    public string? DivSupId { get; set; }

    public string? BmzmSupId { get; set; }

    public string? HodSupId { get; set; }

    public string? AfterImpRemarks { get; set; }

    public string? BenfitImpRemarks { get; set; }

    public string? AudUser { get; set; }

    public DateTime? AudDate { get; set; }

    public string? LastUpdUser { get; set; }

    public DateTime? LastUpdDate { get; set; }
}
