using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Abc123
{
    public int Dwbid { get; set; }

    public int Dwbno { get; set; }

    public string Refno { get; set; } = null!;

    public string DwbDate { get; set; } = null!;

    public string Origin { get; set; } = null!;

    public string Destination { get; set; } = null!;

    public int? Deliveryarea { get; set; }

    public string OdaLocation { get; set; } = null!;

    public int BillCustomerCode { get; set; }

    public int ShipperCode { get; set; }

    public int ConsigneeCode { get; set; }

    public string ProductCode { get; set; } = null!;

    public string ServiceType { get; set; } = null!;

    public short TotalPcs { get; set; }

    public double Actualweight { get; set; }

    public byte CftWeight { get; set; }

    public double ChargableWeight { get; set; }

    public string PaymentType { get; set; } = null!;

    public int PinCode { get; set; }

    public string DelieveryType { get; set; } = null!;

    public string TotalCharge { get; set; } = null!;

    public short TotalDeclaredValue { get; set; }

    public string? Remarks { get; set; }

    public TimeOnly? PurmitNo { get; set; }

    public byte Cod { get; set; }

    public string? Packing { get; set; }

    public string? Material { get; set; }

    public string? Content { get; set; }

    public string CreateDate { get; set; } = null!;

    public int CreatedBy { get; set; }

    public string ModifiedDate { get; set; } = null!;

    public string ModifiedBy { get; set; } = null!;

    public TimeOnly PickupTime { get; set; }

    public string DeliveryTime { get; set; } = null!;

    public string Deleted { get; set; } = null!;

    public string ServiceMode { get; set; } = null!;

    public string Rate { get; set; } = null!;

    public string BillBrn { get; set; } = null!;

    public string DeliveryBrn { get; set; } = null!;

    public DateOnly PickupDate { get; set; }

    public string RateBasis { get; set; } = null!;

    public string? FreightNcode { get; set; }

    public string? CollectionNcode { get; set; }

    public string? DeliveryNcode { get; set; }

    public string? StatChargesNcode { get; set; }

    public string PodScan { get; set; } = null!;

    public string PreparedBy { get; set; } = null!;

    public string MarkingBy { get; set; } = null!;

    public string PackagingReference { get; set; } = null!;

    public string PService { get; set; } = null!;

    public string? PServiceType { get; set; }

    public short KitQty { get; set; }

    public int ReturnCustomerCode { get; set; }

    public string? OtherTransport { get; set; }

    public short? OtherLrno { get; set; }

    public string? SpecialInstruction { get; set; }

    public DateOnly ActualBuiltyDate { get; set; }

    public string? ExpressNcode { get; set; }

    public short? IndentNo { get; set; }

    public string? CollectionIndentNo { get; set; }

    public string? DeliveryIndentNo { get; set; }

    public string RefDwbno { get; set; } = null!;

    public string OriginId { get; set; } = null!;

    public string DestinationId { get; set; } = null!;

    public string BillingBrnId { get; set; } = null!;

    public string DeliveryBrnId { get; set; } = null!;

    public string ActualDlyDate { get; set; } = null!;

    public string Document541 { get; set; } = null!;

    public string CompanyId { get; set; } = null!;
}
