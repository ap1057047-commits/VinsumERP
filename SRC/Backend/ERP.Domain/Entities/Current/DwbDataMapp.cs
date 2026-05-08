using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DwbDataMapp
{
    public int Id { get; set; }

    public int Dwbno { get; set; }

    public DateOnly? DocketDate { get; set; }

    public string? BookingMode { get; set; }

    public string? DeliveryBranch { get; set; }

    public string? BookingBasis { get; set; }

    public int? TotalPkg { get; set; }

    public DateTime? CreateOn { get; set; }

    public string? Branch { get; set; }

    public string? CreatedBy { get; set; }
}
