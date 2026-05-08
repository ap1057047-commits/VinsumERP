using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VehiclePlacementOrder
{
    public int Id { get; set; }

    public DateTime? PlacementDate { get; set; }

    public string? MovementType { get; set; }

    public string? FormSource { get; set; }

    public string? FromCustomerBranch { get; set; }

    public string? FromLocation { get; set; }

    public string? ToDestination { get; set; }

    public string? ToCustomerBranch { get; set; }

    public string? ToLocation { get; set; }

    public string? RequiredVehicleType { get; set; }

    public string? Material { get; set; }

    public string? PackType { get; set; }

    public int? NoOfPkgs { get; set; }

    public decimal? WeightKg { get; set; }

    public string? AvailableVehicleNo { get; set; }

    public string VehicleQuantity { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? IsApprovalpending { get; set; }

    public string L1approval { get; set; } = null!;

    public string? L1remark { get; set; }

    public string? L1approvaluser { get; set; }

    public DateTime? L1approvalDate { get; set; }
}
