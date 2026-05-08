using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmState
{
    public int? DivCode { get; set; }

    public string? CountryCode { get; set; }

    public string StateCode { get; set; } = null!;

    public string? StateName { get; set; }

    public string? GstStateNo { get; set; }

    public string? AudUser { get; set; }

    public DateOnly? AudDate { get; set; }

    public string? AudBranch { get; set; }

    public string? Valid { get; set; }

    public string? LastUpdUser { get; set; }

    public DateOnly? LastUpdDate { get; set; }
}
