using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtCnsSticker
{
    public int DivCode { get; set; }

    public string CnsNo { get; set; } = null!;

    public string FromBranch { get; set; } = null!;

    public string ToBranch { get; set; } = null!;

    public int? TotPkgs { get; set; }

    public int? Srno { get; set; }

    public DateTime? AudDate { get; set; }

    public DateTime? CnsDate { get; set; }

    public string? VehicleNo { get; set; }

    public string? InScan { get; set; }

    public string? StickerId { get; set; }

    public string? OutScan { get; set; }

    public DateTime? InTime { get; set; }

    public string? InAudUser { get; set; }

    public DateTime? OutTime { get; set; }

    public string? OutAudUser { get; set; }

    public int? MnfId { get; set; }

    public string? ManualScan { get; set; }

    public string? DrsFlag { get; set; }

    public DateTime? LoadDate { get; set; }

    public string? LoadUser { get; set; }

    public DateTime? UnloadDate { get; set; }

    public string? UnloadUser { get; set; }

    public int Id { get; set; }

    public string? DrsNo { get; set; }
}
