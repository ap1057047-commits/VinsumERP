using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class IndentRequest
{
    public int IndentNumber { get; set; }

    public string? PickupBranch { get; set; }

    public string? Destination { get; set; }

    public int? CustomerCode { get; set; }

    public string? VehicleType { get; set; }

    public long? Wt { get; set; }

    public DateOnly? DateOfPlacement { get; set; }

    public string? Remarks { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? VehicleNumber { get; set; }

    public string? ApprovedRemarks { get; set; }

    public int? ApprovedBy { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public string? CustomerType { get; set; }

    public string? RefNo { get; set; }

    public long? DktNo { get; set; }
}
