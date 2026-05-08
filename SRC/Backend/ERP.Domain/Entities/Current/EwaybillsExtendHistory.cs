using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EwaybillsExtendHistory
{
    public string? Gstin { get; set; }

    public string? Ewaybilluserid { get; set; }

    public string? Ewaybillpassword { get; set; }

    public string? Ewbno { get; set; }

    public string? Lorryid { get; set; }

    public string? Statename { get; set; }

    public string? Stateno { get; set; }

    public int? Mnfhdrid { get; set; }

    public DateOnly? Manifestdate { get; set; }

    public string? Frompidcode { get; set; }

    public string? Fromcity { get; set; }

    public string? ExtndMessage { get; set; }

    public DateTime? ExecutionDate { get; set; }

    public int Srno { get; set; }

    public string? ExeName { get; set; }
}
