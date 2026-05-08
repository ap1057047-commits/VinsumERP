using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VinsumStore
{
    public long? DwbNo { get; set; }

    public string? TypeOfStock { get; set; }

    public string? BookingDate { get; set; }

    public string? ActualBuiltyDate { get; set; }

    public DateOnly? OriginZone { get; set; }

    public string? Origin { get; set; }

    public DateOnly? DestinationZone { get; set; }

    public string? Destination { get; set; }

    public string? CNorCode { get; set; }

    public string? CNorName { get; set; }

    public string? CNeeCode { get; set; }

    public string? CNeeName { get; set; }

    public string? BillCsCode { get; set; }

    public string? BillCsName { get; set; }

    public string? BookingBasis { get; set; }

    public string? Mode { get; set; }

    public decimal? ActWt { get; set; }

    public decimal? Pkgs { get; set; }

    public decimal? Qty { get; set; }

    public DateTime? ReceivedDate { get; set; }

    public string? AtRestDays { get; set; }

    public string? CurrentLocation { get; set; }

    public DateOnly? Zone { get; set; }

    public string? Status { get; set; }

    public string? BillStatus { get; set; }

    public string? PaymentStatus { get; set; }

    public string? PodStatus { get; set; }

    public string? DeliveryTime { get; set; }
}
