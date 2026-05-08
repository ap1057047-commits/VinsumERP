using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VwCnhautoMail7Day
{
    public long? SrNo { get; set; }

    public string? ShipmentId { get; set; }

    public int Dwbno { get; set; }

    public string? BookingDate { get; set; }

    public string Origin { get; set; } = null!;

    public string Destination { get; set; } = null!;

    public string ConsignorName { get; set; } = null!;

    public string ConsigneeName { get; set; } = null!;

    public decimal? Actualweight { get; set; }

    public decimal? ChargableWeight { get; set; }

    public long? TotalPcs { get; set; }

    public string? ClnDestination { get; set; }

    public int? TransitDays { get; set; }

    public string InvoiceNo { get; set; } = null!;

    public int? Value { get; set; }

    public string? ConsigneePartNo { get; set; }

    public int? ItemQty { get; set; }

    public string? DeliveryDate { get; set; }

    public string? CurrLoc { get; set; }

    public string? LiveLoc { get; set; }

    public string? Status { get; set; }

    public string? VehlNo { get; set; }

    public string? Eta { get; set; }

    public string PodUpload { get; set; } = null!;

    public int? DrsNo { get; set; }

    public string? DrsDate { get; set; }
}
