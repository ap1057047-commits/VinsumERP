using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class JcbMisVw
{
    public int Dwbno { get; set; }

    public string? DwbDate { get; set; }

    public string? ActBuiltyDate { get; set; }

    public string? DktEntryDate { get; set; }

    public int? LateEntry { get; set; }

    public string? OrgZone { get; set; }

    public string Origin { get; set; } = null!;

    public string? DestZone { get; set; }

    public string Destination { get; set; } = null!;

    public string? Basis { get; set; }

    public string? Mode { get; set; }

    public string? Service { get; set; }

    public string? ServiceType { get; set; }

    public long? GroupInvNumber { get; set; }

    public long? Pkgs { get; set; }

    public decimal? ActWt { get; set; }

    public double? CorpCode { get; set; }

    public string? CorpCustName { get; set; }

    public int CNorCode { get; set; }

    public string CNorName { get; set; } = null!;

    public int CNeeCode { get; set; }

    public string CNeeName { get; set; } = null!;

    public string? Location { get; set; }

    public string BW { get; set; } = null!;

    public string? Status { get; set; }

    public string? ArrivalDateTime { get; set; }

    public string? DelTime { get; set; }

    public string RateBasis { get; set; } = null!;

    public string? Remarks { get; set; }

    public string Trial { get; set; } = null!;

    public string? SubmissionDate { get; set; }

    public decimal? MrNo { get; set; }

    public string PodUpload { get; set; } = null!;

    public int? PrsNo { get; set; }

    public string? PrsDate { get; set; }

    public string? Lorryid { get; set; }

    public int? TcsNo { get; set; }

    public string? TcsDate { get; set; }

    public int? TcsAmt { get; set; }
}
