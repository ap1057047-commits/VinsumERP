using MediatR;
using System.Collections.Generic;

public record GetDocketDetailQuery(string DocketNumber) : IRequest<DocketDetailsResponse>;

public class DocketDetailsResponse
{
    public List<CustomerInfoModel> CustomerInfo { get; set; } = new List<CustomerInfoModel>();

    public List<DocketDetailModel> DocketDetails { get; set; } = new List<DocketDetailModel>();

    public List<ChallanHistoryModel> ChallanHistory { get; set; } = new List<ChallanHistoryModel>();

    public List<DeliveryChallanModel> DeliveryChallan { get; set; } = new List<DeliveryChallanModel>();

    public List<ItemDetailDto> ItemDetails { get; set; } = new List<ItemDetailDto>();
    public List<ChargesDetailDto> Charges { get; set; } = new List<ChargesDetailDto>();
    public List<BillingDetailDto> BillingDetails { get; set; } = new List<BillingDetailDto>();
    public List<PodCodDispatchDto> PodCodDispatches { get; set; } = new List<PodCodDispatchDto>();
    public List<CurrentVehicleGpsDto> CurrentVehicleGps { get; set; } = new List<CurrentVehicleGpsDto>();
    public List<KitProductDetailDto> KitProductDetails { get; set; } = new List<KitProductDetailDto>();
    public List<RpeProductDetailDto> RpeProductDetails { get; set; } = new List<RpeProductDetailDto>();
}

public class CustomerInfoModel
{
    public string? Consignor { get; set; }
    public string? ConsignorAddress { get; set; }
    public string? Consignee { get; set; }
    public string? ConsigneeAddress { get; set; }
    public string? BillCustomer { get; set; }
    public string? BillCustomerAddress { get; set; }
}

public class DocketDetailModel
{
    public string? DwbNo { get; set; }

    public string? DwbDate { get; set; }

    public string? ActualBuiltyDate { get; set; }

    public string? Origin { get; set; }
    public string? Destination { get; set; }
    public string? PaymentType { get; set; }
    public string? ProductCode { get; set; }
    public string? PService { get; set; }
    public string? PServiceType { get; set; }

    public string? CustomerName { get; set; }

    public string? Material { get; set; }
    public decimal? ActualWeight { get; set; }
    public decimal? ChargableWeight { get; set; }
    public int? Cod { get; set; }
    public long? TotalPcs { get; set; }

    public string? CurrLoc { get; set; }

    public string? Status { get; set; }

    public string? Remarks { get; set; }

    public string? CreatedBy { get; set; }

    public string? Hlb { get; set; }
}

public class ChallanHistoryModel
{
    public int? MnfHdrId { get; set; }

    public string? ManifestDate { get; set; }

    public string? FromBrn { get; set; }

    public string? ToBrn { get; set; }

    public string? ManifestType { get; set; }

    public string? Mode { get; set; }

    public string? LorryId { get; set; }

    public int? RefNo { get; set; }

    public string? Status { get; set; }

    public string? ReceiveDate { get; set; }

    public long? RecPkgs { get; set; }

    public int? ShortPcs { get; set; }

    public string? Remarks { get; set; }

    public string? EntryBy { get; set; }
    public string? ReceivedBy { get; set; }
}

public class DeliveryChallanModel
{
    public int? MnfHdrId { get; set; }

    public string? ManifestDate { get; set; }

    public string? FromBrn { get; set; }

    public string? ToBrn { get; set; }

    public string? Mode { get; set; }

    public string? LorryId { get; set; }

    public int? RefNo { get; set; }

    public string? Status { get; set; }

    public string? DrsCloseDate { get; set; }

    public string? ReceiveDate { get; set; }

    public string? Remarks { get; set; }

    public string? ReceivedBy { get; set; }
    public string? EntryBy { get; set; }
}

public class ItemDetailDto
{
    public string? InvoiceNo { get; set; }
    public string? Date { get; set; }
    public string? EWayBillNo { get; set; }
    public string? EWayBillExpDate { get; set; }
    public int? Value { get; set; }
    public string? ConsignorPartNo { get; set; }
    public string? ConsigneePartNo { get; set; }
    public string? ItemSkuId { get; set; }
    public int? Quantity { get; set; }
    public string? PalletId { get; set; }
    public int? PalletQuantity { get; set; }
    public string? AsnNumber { get; set; }
    public string? GrnNumber { get; set; }
}

public class ChargesDetailDto
{
    public decimal? Freight { get; set; }
    public decimal? Dwb { get; set; }
    public decimal? Fov { get; set; }
    public decimal? Fod { get; set; }
    public decimal? Collection { get; set; }
    public decimal? Hamali { get; set; }
    public decimal? Delivery { get; set; }
    public decimal? Misc { get; set; }
    public decimal? EssChg { get; set; }
    public decimal? Other { get; set; }
}

public class BillingDetailDto
{
    public string? BillNo { get; set; }
    public string? Branch { get; set; }
    public string? BillDate { get; set; }
    public string? BillType { get; set; }
    public string? BillCode { get; set; }
    public string? CustomerName { get; set; }
    public string? SubDate { get; set; }
    public string? VchNo { get; set; }
    public string? VchDate { get; set; }
}

public class PodCodDispatchDto
{
    public int? StNo { get; set; }
    public string? Type { get; set; }
    public string? StDt { get; set; }
    public string? From { get; set; }
    public string? To { get; set; }
    public string? DispatchMode { get; set; }
    public string? DispatchBy { get; set; }
    public string? ReceivedDate { get; set; }
    public string? CourierDktNo { get; set; }
    public string? ReceivedBy { get; set; }
    public string? Status { get; set; }
    public string? Remarks { get; set; }
}

public class CurrentVehicleGpsDto
{
    public string? ClnNo { get; set; }
    public string? FromBrn { get; set; }
    public string? ToBrn { get; set; }
    public string? ClnDate { get; set; }
    public string? VehicleNo { get; set; }
    public string? LastUpdateOn { get; set; }
    public string? Address { get; set; }
}

public class KitProductDetailDto
{
    public string? KitType { get; set; }
    public string? KitSystemId { get; set; }
    public decimal? KitQty { get; set; }
    public string? FlowId { get; set; }
    public string? PartNumber { get; set; }
    public string? PartName { get; set; }
    public decimal? PartQuantity { get; set; }
    public decimal? Short { get; set; }
    public decimal? Extra { get; set; }
}

public class RpeProductDetailDto
{
    public string? ProductType { get; set; }
    public string? KitId { get; set; }
    public string? RpeSystemId { get; set; }
    public string? MasterKitId { get; set; }
    public decimal? Quantity { get; set; }
    public decimal? Short { get; set; }
    public decimal? Extra { get; set; }
    public string? Remarks { get; set; }
}