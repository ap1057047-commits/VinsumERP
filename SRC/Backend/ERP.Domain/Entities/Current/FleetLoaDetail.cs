using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetLoaDetail
{
    public int LoaNo { get; set; }

    public string? FleetType { get; set; }

    public int? FleetNo { get; set; }

    public string? VehicleNo { get; set; }

    public int? Amount { get; set; }

    public string? ExpenseName { get; set; }

    public string? Remarks { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int OpeningAmount { get; set; }

    public DateOnly? ExpenseDate { get; set; }
}
