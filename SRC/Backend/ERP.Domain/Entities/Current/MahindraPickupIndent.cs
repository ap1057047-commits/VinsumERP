using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MahindraPickupIndent
{
    public int IndentNumber { get; set; }

    public string? FromBranch { get; set; }

    public int? FromCustomer { get; set; }

    public string? ToBranch { get; set; }

    public int? ToCustomer { get; set; }

    public string? IndentType { get; set; }

    public decimal? IndentWeight { get; set; }

    public string? VehicleType { get; set; }

    public DateTime? PickupDateTime { get; set; }

    public string? Remarks { get; set; }

    public DateTime? EntryDate { get; set; }

    public int? EntryBy { get; set; }

    public string? ContactName { get; set; }

    public string? ContactNumber { get; set; }

    public string? ContactEmail { get; set; }
}
