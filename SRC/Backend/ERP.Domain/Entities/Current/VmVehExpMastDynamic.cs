using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VmVehExpMastDynamic
{
    public decimal? RouteNo { get; set; }

    public string? FromCity { get; set; }

    public string? ToCity { get; set; }

    public string? FromTown { get; set; }

    public string? ToTown { get; set; }

    public string? FromPin { get; set; }

    public string? ToPin { get; set; }

    public decimal? Distance { get; set; }

    public string? CpNos { get; set; }

    public string? Tolls { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public string? PumpsNos { get; set; }

    public decimal? LcvHrs { get; set; }

    public decimal? HcvHrs { get; set; }

    public decimal? MaHrs { get; set; }

    public string? CreatedByBranch { get; set; }

    public string? CreatedByUser { get; set; }

    public DateOnly? CreatedOnDate { get; set; }
}
