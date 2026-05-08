using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class JcbMisVwEmail
{
    public string InbondOutbond { get; set; } = null!;

    public string? MapLocation { get; set; }

    public string BUnit { get; set; } = null!;

    public string Origin { get; set; } = null!;

    public string Destination { get; set; } = null!;

    public string Priority { get; set; } = null!;

    public string? Mode { get; set; }

    public string? RequestDate { get; set; }

    public string? TruckPlacementDate { get; set; }

    public string MaterialReadinessDate { get; set; } = null!;

    public int LrNo { get; set; }

    public string? LrDate { get; set; }

    public string? VehicleNo { get; set; }

    public string Lsp { get; set; } = null!;

    public string? ConsignorName { get; set; }

    public string ConsigneeName { get; set; } = null!;

    public string InvoiceNumber { get; set; } = null!;

    public string? InvoiceDate { get; set; }

    public string? ConsigneePartNo { get; set; }

    public int? Quantity { get; set; }

    public decimal? ActualWeightKg { get; set; }

    public decimal? VolumetricWeightKg { get; set; }

    public string? TypeOfVehicle { get; set; }

    public string? ActualDispatchDate { get; set; }

    public string? ActualArrivalOn { get; set; }

    public string? ActualDelivery { get; set; }

    public string? EwayBillExpiryStatus { get; set; }

    public double? Tat { get; set; }

    public string? Status { get; set; }
}
