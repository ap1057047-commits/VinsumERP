using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DwbDataMr
{
    public long? Dwbid { get; set; }

    public decimal Dwbno { get; set; }

    public string? Mgpno { get; set; }

    public string? Refno { get; set; }

    public DateTime DwbDate { get; set; }

    public string? Grnno { get; set; }

    public string? Vehicleno { get; set; }

    public string? Vehiclesize { get; set; }

    public string? Fueltype { get; set; }

    public string? DriverName { get; set; }

    public string? DriverNo { get; set; }

    public string Origin { get; set; } = null!;

    public string Destination { get; set; } = null!;

    public string? Deliveryarea { get; set; }

    public string? OdaLocation { get; set; }

    public int? BillCustomerCode { get; set; }

    public int? ShipperCode { get; set; }

    public int? ConsigneeCode { get; set; }

    public string? ProductCode { get; set; }

    public string? ServiceType { get; set; }

    public long? TotalPcs { get; set; }

    public decimal? Actualweight { get; set; }

    public decimal? CftWeight { get; set; }

    public decimal? ChargableWeight { get; set; }

    public string? PaymentType { get; set; }

    public int? PinCode { get; set; }

    public string? DelieveryType { get; set; }

    public decimal? TotalCharge { get; set; }

    public int? TotalDeclaredValue { get; set; }

    public string? Remarks { get; set; }

    public string? PurmitNo { get; set; }

    public int? Cod { get; set; }

    public string? Packing { get; set; }

    public string? Material { get; set; }

    public string? Content { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public TimeOnly? PickupTime { get; set; }

    public DateTime? DeliveryTime { get; set; }

    public string Deleted { get; set; } = null!;

    public string? ServiceMode { get; set; }

    public decimal? Rate { get; set; }

    public string? BillBrn { get; set; }

    public string? DeliveryBrn { get; set; }

    public DateOnly? PickupDate { get; set; }

    public string? RateBasis { get; set; }

    public string? FreightNcode { get; set; }

    public string? CollectionNcode { get; set; }

    public string? DeliveryNcode { get; set; }

    public string? StatChargesNcode { get; set; }

    public string? PodScan { get; set; }

    public string? PreparedBy { get; set; }

    public string? MarkingBy { get; set; }

    public string? PackagingReference { get; set; }

    public string? PService { get; set; }

    public string? PServiceType { get; set; }

    public int? KitQty { get; set; }

    public int? ReturnCustomerCode { get; set; }

    public string? OtherTransport { get; set; }

    public string? OtherLrno { get; set; }

    public string? SpecialInstruction { get; set; }

    public DateOnly? ActualBuiltyDate { get; set; }

    public string? ExpressNcode { get; set; }

    public string? IndentNo { get; set; }

    public string? CollectionIndentNo { get; set; }

    public string? DeliveryIndentNo { get; set; }

    public int? RefDwbno { get; set; }

    public int? OriginId { get; set; }

    public int? DestinationId { get; set; }

    public int? BillingBrnId { get; set; }

    public int? DeliveryBrnId { get; set; }

    public DateOnly? ActualDlyDate { get; set; }

    public string? Document541 { get; set; }

    public int? CompanyId { get; set; }

    public string? ServiceModeLocation { get; set; }
}
